// Prepare an imported libil2cpp.so for decompiling selected methods (headless, no auto-analysis).
// args: <il2cpp_ghidra.h> <targets.json>
//   targets.json: {"functions":[{"a":rva,"n":name,"s":signature}], "labels":[{"a":rva,"n":name,"t":type|null}]}
// Parses the Il2CppDumper header into the program's data types, creates functions with names and
// signatures, and labels (optionally typed) metadata / string-literal globals.
// @category il2cpp
import java.nio.file.Files;
import java.nio.file.Path;

import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;
import com.google.gson.JsonParser;

import ghidra.app.cmd.function.ApplyFunctionSignatureCmd;
import ghidra.app.script.GhidraScript;
import ghidra.app.util.cparser.C.CParser;
import ghidra.app.util.cparser.C.CParserUtils;
import ghidra.program.model.address.Address;
import ghidra.program.model.data.DataType;
import ghidra.program.model.data.DataTypeManager;
import ghidra.program.model.data.FunctionDefinitionDataType;
import ghidra.program.model.data.PointerDataType;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.SourceType;

public class Il2cppSetup extends GhidraScript {

    private DataType findType(DataTypeManager dtm, String name) {
        java.util.List<DataType> out = new java.util.ArrayList<>();
        dtm.findDataTypes(name, out);
        return out.isEmpty() ? null : out.get(0);
    }

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        DataTypeManager dtm = currentProgram.getDataTypeManager();
        Address base = currentProgram.getImageBase();

        long t0 = System.currentTimeMillis();
        if (findType(dtm, "Il2CppObject") == null) {
            String header = Files.readString(Path.of(args[0]));
            CParser parser = new CParser(dtm, true, null);
            parser.parse(header);
            println("header parsed in " + (System.currentTimeMillis() - t0) / 1000 + "s, ok=" + parser.didParseSucceed());
        }

        JsonObject targets = JsonParser.parseString(Files.readString(Path.of(args[1]))).getAsJsonObject();

        int lab = 0, typed = 0;
        for (JsonElement e : targets.getAsJsonArray("labels")) {
            JsonObject o = e.getAsJsonObject();
            Address a = base.add(o.get("a").getAsLong());
            try {
                createLabel(a, o.get("n").getAsString(), true, SourceType.USER_DEFINED);
                lab++;
                if (o.has("t") && !o.get("t").isJsonNull()) {
                    String t = o.get("t").getAsString().replace("*", "").trim();
                    DataType dt = findType(dtm, t);
                    if (dt != null) {
                        clearListing(a, a.add(7));
                        createData(a, new PointerDataType(dt, dtm));
                        typed++;
                    }
                }
            } catch (Exception ex) {
                // overlapping data etc.: label is enough
            }
        }
        println("labels " + lab + " typed " + typed);

        JsonArray funcs = targets.getAsJsonArray("functions");
        int made = 0, sigOk = 0, sigBad = 0;
        for (JsonElement e : funcs) {
            JsonObject o = e.getAsJsonObject();
            Address a = base.add(o.get("a").getAsLong());
            String name = o.get("n").getAsString();
            Function f = getFunctionAt(a);
            if (f == null) {
                disassemble(a);
                f = createFunction(a, name);
                if (f == null) continue;
                made++;
            } else {
                f.setName(name, SourceType.USER_DEFINED);
            }
            if (o.has("s") && !o.get("s").isJsonNull()) {
                try {
                    FunctionDefinitionDataType sig = CParserUtils.parseSignature(
                        (ghidra.app.services.DataTypeManagerService) null, currentProgram, o.get("s").getAsString(), false);
                    if (sig != null) {
                        ApplyFunctionSignatureCmd cmd = new ApplyFunctionSignatureCmd(a, sig, SourceType.USER_DEFINED);
                        cmd.applyTo(currentProgram, monitor);
                        f.setName(name, SourceType.USER_DEFINED);
                        sigOk++;
                    }
                } catch (Exception ex) {
                    sigBad++;
                }
            }
            if ((made + sigOk) % 500 == 0) monitor.checkCancelled();
        }
        println("functions created " + made + " of " + funcs.size() + ", signatures ok " + sigOk + " bad " + sigBad
            + ", total " + (System.currentTimeMillis() - t0) / 1000 + "s");
    }
}
