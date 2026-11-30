// Decompile functions at the given RVAs in parallel and write them as JSON lines.
// args: <rvas.txt (one decimal rva per line)> <out.jsonl>
//
// Besides the C text, every function gets "fp": the exact association of its chained float
// additions / multiplications. Ghidra's C printer treats + and * as associative and drops the
// parentheses of a right operand, so `a + b + c` in the C text may really be `a + (b + c)`, which
// rounds differently. "fp" is printed from the P-code tree with every operation parenthesised.
// @category il2cpp
import java.io.PrintWriter;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

import com.google.gson.JsonObject;

import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileOptions;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.decompiler.parallel.DecompilerCallback;
import ghidra.app.decompiler.parallel.ParallelDecompiler;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.pcode.HighFunction;
import ghidra.program.model.pcode.HighVariable;
import ghidra.program.model.pcode.PcodeOp;
import ghidra.program.model.pcode.PcodeOpAST;
import ghidra.program.model.pcode.Varnode;
import ghidra.util.task.TaskMonitor;

public class DecompileList extends GhidraScript {

    static boolean isFloatArith(PcodeOp op) {
        if (op == null) return false;
        int c = op.getOpcode();
        return c == PcodeOp.FLOAT_ADD || c == PcodeOp.FLOAT_SUB || c == PcodeOp.FLOAT_MULT || c == PcodeOp.FLOAT_DIV;
    }

    static String sym(int c) {
        switch (c) {
            case PcodeOp.FLOAT_ADD: return "+";
            case PcodeOp.FLOAT_SUB: return "-";
            case PcodeOp.FLOAT_MULT: return "*";
            case PcodeOp.FLOAT_DIV: return "/";
            default: return "?";
        }
    }

    static int uses(Varnode vn) {
        int k = 0;
        Iterator<PcodeOp> it = vn.getDescendants();
        while (it.hasNext()) { it.next(); k++; }
        return k;
    }

    static String name(Varnode vn) {
        HighVariable h = vn.getHigh();
        if (h != null && h.getName() != null && !h.getName().equals("UNNAMED")) return h.getName();
        return null;
    }

    // Leaf / sub-expression text. Named variables print by name; unnamed temporaries are expanded.
    static String expr(Varnode vn, int depth, boolean top) {
        if (vn.isConstant()) {
            long v = vn.getOffset();
            if (vn.getSize() == 4) return Float.intBitsToFloat((int) v) + "f";
            if (vn.getSize() == 8) return Double.longBitsToDouble(v) + "d";
            return Long.toString(v);
        }
        String n = name(vn);
        PcodeOp d = vn.getDef();
        if (!top && n != null) {
            boolean temp = (n.startsWith("fVar") || n.startsWith("dVar")) && isFloatArith(d) && uses(vn) == 1;
            if (!temp) return n;
        }
        if (d == null || depth > 24) return n != null ? n : "?";
        int c = d.getOpcode();
        if (isFloatArith(d)) {
            return "(" + expr(d.getInput(0), depth + 1, false) + " " + sym(c) + " " + expr(d.getInput(1), depth + 1, false) + ")";
        }
        switch (c) {
            case PcodeOp.COPY:
            case PcodeOp.INDIRECT:
            case PcodeOp.CAST:
                return expr(d.getInput(0), depth + 1, false);
            case PcodeOp.FLOAT_NEG: return "-" + expr(d.getInput(0), depth + 1, false);
            case PcodeOp.FLOAT_ABS: return "abs(" + expr(d.getInput(0), depth + 1, false) + ")";
            case PcodeOp.FLOAT_SQRT: return "sqrt(" + expr(d.getInput(0), depth + 1, false) + ")";
            case PcodeOp.FLOAT_FLOAT2FLOAT: return "(" + (vn.getSize() == 4 ? "float" : "double") + ")" + expr(d.getInput(0), depth + 1, false);
            case PcodeOp.FLOAT_INT2FLOAT: return "(" + (vn.getSize() == 4 ? "float" : "double") + ")" + expr(d.getInput(0), depth + 1, false);
            case PcodeOp.LOAD: return "*[" + expr(d.getInput(1), depth + 1, false) + "]";
            case PcodeOp.PTRSUB: return expr(d.getInput(0), depth + 1, false) + "+" + d.getInput(1).getOffset();
            case PcodeOp.PTRADD: return expr(d.getInput(0), depth + 1, false) + "[" + expr(d.getInput(1), depth + 1, false) + "]";
            case PcodeOp.SUBPIECE: return expr(d.getInput(0), depth + 1, false) + "@" + d.getInput(1).getOffset();
            case PcodeOp.CALL: return "call(...)";
            default:
                return n != null ? n : d.getMnemonic() + "(...)";
        }
    }

    // count same-op nesting (the only case where the C text is ambiguous)
    static boolean ambiguous(PcodeOp op, int depth) {
        if (depth > 24) return false;
        int c = op.getOpcode();
        for (int i = 0; i < 2; i++) {
            Varnode in = op.getInput(i);
            PcodeOp d = in.getDef();
            if (!isFloatArith(d)) continue;
            if ((c == PcodeOp.FLOAT_ADD || c == PcodeOp.FLOAT_SUB) && (d.getOpcode() == PcodeOp.FLOAT_ADD || d.getOpcode() == PcodeOp.FLOAT_SUB)
                    && (i == 1 || c == PcodeOp.FLOAT_SUB)) return true;
            if ((c == PcodeOp.FLOAT_MULT || c == PcodeOp.FLOAT_DIV) && (d.getOpcode() == PcodeOp.FLOAT_MULT || d.getOpcode() == PcodeOp.FLOAT_DIV)
                    && i == 1) return true;
            if (ambiguous(d, depth + 1)) return true;
        }
        return false;
    }

    static String fpOrder(HighFunction hf) {
        if (hf == null) return null;
        StringBuilder sb = new StringBuilder();
        Iterator<PcodeOpAST> it = hf.getPcodeOps();
        while (it.hasNext()) {
            PcodeOpAST op = it.next();
            if (!isFloatArith(op)) continue;
            Varnode out = op.getOutput();
            boolean root = true;
            Iterator<PcodeOp> ds = out.getDescendants();
            while (ds.hasNext()) {
                PcodeOp u = ds.next();
                if (isFloatArith(u) && name(out) == null) { root = false; break; }
            }
            if (!root) continue;
            // expand through unnamed temporaries and single-use fVar temporaries
            if (!ambiguous(op, 0)) continue;
            String n = name(out);
            sb.append("  ").append(n != null ? n + " = " : "").append(expr(out, 0, true)).append("\n");
        }
        return sb.length() == 0 ? null : sb.toString();
    }

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        Address base = currentProgram.getImageBase();
        List<Function> funcs = new ArrayList<>();
        for (String line : Files.readAllLines(Path.of(args[0]))) {
            line = line.trim();
            if (line.isEmpty()) continue;
            Address a = base.add(Long.parseLong(line));
            Function f = getFunctionAt(a);
            if (f == null) {                 // not set up by Il2cppSetup (non-battle code): create it in memory
                disassemble(a);
                f = createFunction(a, null);
            }
            if (f != null) funcs.add(f);
        }
        println("decompiling " + funcs.size());
        long t0 = System.currentTimeMillis();
        DecompilerCallback<String> cb = new DecompilerCallback<>(currentProgram, (DecompInterface d) -> {
            DecompileOptions o = new DecompileOptions();
            o.grabFromProgram(currentProgram);
            d.setOptions(o);
            d.toggleCCode(true);
            d.toggleSyntaxTree(true);
            d.setSimplificationStyle("decompile");
        }) {
            @Override
            public String process(DecompileResults r, TaskMonitor m) {
                Function f = r.getFunction();
                JsonObject o = new JsonObject();
                o.addProperty("a", f.getEntryPoint().subtract(base));
                o.addProperty("n", f.getName());
                if (r.decompileCompleted()) {
                    o.addProperty("c", r.getDecompiledFunction().getC());
                    try {
                        String fp = fpOrder(r.getHighFunction());
                        if (fp != null) o.addProperty("fp", fp);
                    } catch (Exception ex) {
                        o.addProperty("fp", "  (fp order failed: " + ex + ")\n");
                    }
                } else {
                    o.addProperty("err", r.getErrorMessage());
                }
                return o.toString();
            }
        };
        cb.setTimeout(120);
        List<String> out = ParallelDecompiler.decompileFunctions(cb, funcs, monitor);
        cb.dispose();
        try (PrintWriter w = new PrintWriter(Files.newBufferedWriter(Path.of(args[1]), StandardCharsets.UTF_8))) {
            for (String s : out) w.println(s);
        }
        println("decompiled " + out.size() + " in " + (System.currentTimeMillis() - t0) / 1000 + "s");
    }
}
