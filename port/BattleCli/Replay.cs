// Whole-battle check against the phone: data/oracle/<id>.json from Offline/Oracle.lua.
// Runs the recorded inputs through the port and compares, frame by frame:
//   1. the RNG state (inext, inextp, hash of SeedArray), 2. every actor's id/position/HP in update order,
//   3. every logic event. Prints the first divergence of each kind.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BattleManager;
using MsgDef;

static class Replay
{
    const BindingFlags ANY = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    static string F(float f) => f.ToString("G9", CultureInfo.InvariantCulture);

    public static string ConfigDir = Path.Combine(FindRoot(), "data", "re", "config");

    static string FindRoot()
    {
        var d = AppContext.BaseDirectory;
        while (d != null && !File.Exists(Path.Combine(d, "port", "PORTING.md"))) d = Path.GetDirectoryName(d);
        return d ?? ".";
    }

    public static List<UserData> Users(JsonElement users)
    {
        var list = new List<UserData>();
        foreach (var u in users.EnumerateArray())
        {
            var d = new UserData();
            d.uid = long.Parse(u.GetProperty("uid").ToString());
            d.order = u.GetProperty("order").GetInt32();
            d.king_id = u.GetProperty("king_id").GetInt32();
            foreach (var (name, target) in new[] { ("talent_list", d.talent_list), ("skill_list", d.skill_list), ("building_list", d.building_list) })
                if (u.TryGetProperty(name, out var arr) && arr.ValueKind == JsonValueKind.Array)
                    foreach (var x in arr.EnumerateArray()) target.Add(x.GetInt32());
            d.is_ai_mode = u.GetProperty("is_ai_mode").GetInt32();
            d.ai_strategy = u.GetProperty("ai_strategy").GetInt32();
            d.ai_gold_level = u.GetProperty("ai_gold_level").GetInt32();
            d.diamond_num = u.GetProperty("diamond_num").GetInt32();
            d.war_coin_num = u.GetProperty("war_coin_num").GetInt32();
            d.rune_list = u.GetProperty("rune_list").GetString();
            d.free_card_data = u.GetProperty("free_card_data").GetString();
            list.Add(d);
        }
        return list;
    }

    static float Num(JsonElement o, string k) =>
        o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetSingle() : 0f;
    static int Int(JsonElement o, string k, int def = 0) =>
        o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : def;

    // same mapping as Offline/Replay.lua apply()
    public static void Apply(Battle bt, JsonElement inp)
    {
        string t = inp.GetProperty("t").GetString();
        int p = inp.GetProperty("p").GetInt32();
        var a = inp.TryGetProperty("a", out var aa) && aa.ValueKind == JsonValueKind.Object ? aa : default;
        BattleManager.Vector3 V(JsonElement pos) => pos.ValueKind == JsonValueKind.Object
            ? new BattleManager.Vector3 { X = Num(pos, "x"), Y = Num(pos, "y"), Z = Num(pos, "z") } : default;
        switch (t)
        {
            case "build": case "bot_build": case "bot_hero":
                bt.AddStructureWithID(Int(a, "slot"), p, Int(a, "id")); break;
            case "upgrade": case "bot_upgrade":
                bt.UpgradeStructure(Int(a, "slot"), Int(a, "branch"), p); break;
            case "bot_skill":
                bt.UseSkill(Int(a, "id"), p, default, 0); break;
            case "bot_gold":
                bt.GetPlayer(p).ChangeMyGold(Int(a, "v"), (eGoldChange)2); break;
            case "msg":
                int e = Int(a, "e");
                var pos = a.ValueKind == JsonValueKind.Object && a.TryGetProperty("pos", out var pp) ? pp : default;
                switch (e)
                {
                    case 17: bt.GetUnitCard(p); break;
                    case 5: bt.Prediction(p); break;
                    case 14: bt.UseSkill(Int(a, "id"), p, V(pos), Int(a, "flag")); break;
                    case 12: bt.BuySkill(Int(a, "id"), p, pos.ValueKind == JsonValueKind.Object ? Num(pos, "x") : 0f,
                        pos.ValueKind == JsonValueKind.Object ? Num(pos, "y") : 0f); break;
                    case 13: bt.UpgradeSkill(Int(a, "id"), p); break;
                    case 3: bt.SellBuilding(Int(a, "id"), p, false); break;
                    default: Console.WriteLine($"  unhandled msg {e}"); break;
                }
                break;
            default: Console.WriteLine($"  unhandled input {t}"); break;
        }
    }

    static string RngState(Battle bt)
    {
        var br = typeof(Battle).GetField("random", ANY).GetValue(bt);
        if (br == null) return "nil";
        var sr = typeof(BattleManager.Random).GetField("random", ANY).GetValue(br);
        if (sr == null) return "nil";
        // .NET: System.Random._impl (Net5CompatSeedImpl)._prng (CompatPrng) { _seedArray, _inext, _inextp }
        var impl = typeof(System.Random).GetField("_impl", ANY).GetValue(sr);
        var prngF = impl.GetType().GetField("_prng", ANY);
        var prng = prngF.GetValue(impl);
        var seed = (int[])prng.GetType().GetField("_seedArray", ANY).GetValue(prng);
        int inext = (int)prng.GetType().GetField("_inext", ANY).GetValue(prng);
        int inextp = (int)prng.GetType().GetField("_inextp", ANY).GetValue(prng);
        double sum = 0;
        foreach (var v in seed) { double x = sum * 31 + v; sum = x - Math.Floor(x / 4294967296.0) * 4294967296.0; }   // Lua's %
        return inext + "," + inextp + "," + sum.ToString("F0", CultureInfo.InvariantCulture);
    }

    static string ActorState(Actor a)
    {
        string s = a.ActorID.ToString();
        try
        {
            var tr = a.Transform;
            if (tr != null) { var p = tr.Position; s += ":" + F(p.X) + ":" + F(p.Y) + ":" + F(p.Z); }
        }
        catch (Exception) { }
        var comps = (ActorComponent[])typeof(Actor).GetField("_components", ANY).GetValue(a);
        var at = comps?.OfType<AttriComponent>().FirstOrDefault();
        if (at != null) s += ":" + F(at.Get((AttriType)1));
        return s;
    }

    static string Frame(Battle bt)
    {
        var parts = new List<string> { RngState(bt) };
        var upd = (List<Actor>)typeof(Battle).GetField("_updateActorList", ANY).GetValue(bt);
        foreach (var a in upd) parts.Add(ActorState(a));
        return string.Join(" ", parts);
    }

    // Lua's %.9g and .NET's G9 round exact decimal ties differently (6.416015625 -> ...562 vs ...563) and spell
    // exponents differently; compare floats by value: every token with '.', 'e' or 'E' is re-printed from its float.
    static string NormTok(string t) =>
        t.IndexOfAny(new[] { '.', 'e', 'E' }) >= 0 && !t.Contains("inf") && float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? F(v) : t;
    static string Norm(string s)
    {
        var sb = new System.Text.StringBuilder();
        int st = 0;
        for (int i = 0; i <= s.Length; i++)
            if (i == s.Length || s[i] == ' ' || s[i] == ':' || s[i] == ',' || s[i] == '|' || s[i] == ';')
            {
                sb.Append(NormTok(s.Substring(st, i - st)));
                if (i < s.Length) sb.Append(s[i]);
                st = i + 1;
            }
        return sb.ToString();
    }

    static string Ev(JsonElement e)
    {
        string S(int i) => e[i].ValueKind == JsonValueKind.Null ? "" : NormTok(e[i].ToString());
        return string.Join("|", Enumerable.Range(1, 8).Select(S));
    }

    static string Ev(SyncEvent e)
    {
        string x = "", y = "", z = "";
        if (e.pos != null) { x = F(e.pos.vX); y = F(e.pos.vY); z = F(e.pos.vZ); }
        return string.Join("|", e.eventType, e.id, e.iArg1, F(e.fArg2), x, y, z, e.sArg3 ?? "");
    }

    public static int Run(string path, int maxReport = 3)
    {
        ConfigSource.Directory = ConfigDir;
        var o = JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        var inputs = o.GetProperty("inputs").EnumerateArray().ToList();
        var oevents = o.GetProperty("events").EnumerateArray().ToList();
        var trace = o.GetProperty("trace").EnumerateArray().Select(x => x.GetString()).ToList();
        int frames = o.GetProperty("frames").GetInt32();
        float interval = o.GetProperty("interval").GetSingle();
        var bt = new Battle();
        bt.Init(Users(o.GetProperty("users")), o.GetProperty("seed").GetInt32(), o.GetProperty("ai").GetInt32(),
            o.GetProperty("cfg").GetInt32(), o.GetProperty("gameMode").GetInt32());
        int next = 0, ei = 0, traceBad = -1, evBad = -1;
        var t0 = DateTime.UtcNow;
        int f;
        for (f = 0; f < frames; f++)
        {
            while (next < inputs.Count && inputs[next].GetProperty("f").GetInt32() <= f) Apply(bt, inputs[next++]);
            bt.Update(interval);
            var fe = bt.SyncSystem.GetBattleEvents();
            foreach (var e in fe.events)
            {
                string mine = Ev(e);
                if (ei >= oevents.Count) { if (evBad < 0) { evBad = f; Console.WriteLine($"event #{ei} f{f}: extra in port: {mine}"); } ei++; continue; }
                var oe = oevents[ei];
                string want = Ev(oe);
                if (evBad < 0 && (oe[0].GetInt32() != f || want != mine))
                {
                    evBad = f;
                    Console.WriteLine($"event #{ei}: phone f{oe[0].GetInt32()} {want}\n            port  f{f} {mine}");
                }
                ei++;
            }
            bt.SyncSystem.ClearBattleEvent();
            if (f < trace.Count && traceBad < 0)
            {
                string mine = Norm(Frame(bt));
                if (mine != Norm(trace[f]))
                {
                    traceBad = f;
                    var a = Norm(trace[f]).Split(' '); var b = mine.Split(' ');
                    int k = 0; while (k < Math.Min(a.Length, b.Length) && a[k] == b[k]) k++;
                    Console.WriteLine($"state f{f}: first difference at item {k} (0 = rng)\n  phone {(k < a.Length ? a[k] : "<end>")}\n  port  {(k < b.Length ? b[k] : "<end>")}  ({a.Length} vs {b.Length} items)");
                }
            }
            if (bt.BattleEnd) { f++; break; }
            if (traceBad >= 0 && evBad >= 0) { f++; break; }
        }
        double sec = (DateTime.UtcNow - t0).TotalSeconds;
        bool same = traceBad < 0 && evBad < 0 && ei == oevents.Count && f == frames;
        Console.WriteLine($"{Path.GetFileNameWithoutExtension(path)}: {(same ? "IDENTICAL" : "DIVERGED")} frames {f}/{frames}, events {ei}/{oevents.Count}, " +
            $"winner port {bt.Winner} phone {o.GetProperty("winner")}, {f / Math.Max(sec, 1e-6):F0} steps/s");
        return same ? 0 : 1;
    }
}
