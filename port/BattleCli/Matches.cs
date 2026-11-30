// Rule-bot matches on PC (port/BattleBot).
//   match  [--cfg N] [--seed N] [--p0 LEVEL] [--p1 LEVEL|native] [--params0 JSON|file] [--params1 ...]
//          [--ai-gold N] [--max-frames N] [--trace]                       → one result JSON
//   batch  <job.json|-> [-j N] [--out file]                               → one JSON line per match (stdout or --out)
//          job = { "matches": [ ... ] } (Offline/Train.lua format) or a bare array of matches
//   worker                                                               (internal) match JSON lines in, result lines out
// Battle has static fields (map size, ...), so a process runs one battle at a time; batch runs N worker processes.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

static class Matches
{
    static JsonNode ParamsArg(string s)
    {
        if (s == null) return null;
        if (File.Exists(s)) s = File.ReadAllText(s);
        return JsonNode.Parse(s);
    }

    public static int Single(string[] args)
    {
        var m = new JsonObject { ["cfg"] = 40007, ["maxFrames"] = 12000 };
        string p0 = "3", p1 = "native", params0 = null, params1 = null;
        for (int i = 1; i < args.Length; i++)
        {
            string a = args[i];
            string Next() => args[++i];
            switch (a)
            {
                case "--cfg": m["cfg"] = int.Parse(Next()); break;
                case "--seed": m["seed"] = long.Parse(Next()); break;
                case "--p0": p0 = Next(); break;
                case "--p1": p1 = Next(); break;
                case "--params0": params0 = Next(); break;
                case "--params1": params1 = Next(); break;
                case "--ai-gold": m["aiGold"] = int.Parse(Next()); break;
                case "--ai-strategy": m["aiStrategy"] = int.Parse(Next()); break;
                case "--max-frames": m["maxFrames"] = int.Parse(Next()); break;
                case "--trace": m["trace"] = true; break;
                default: Console.Error.WriteLine("unknown option " + a); return 2;
            }
        }
        var bots = new JsonObject();
        bots["0"] = new JsonObject { ["level"] = int.Parse(p0), ["params"] = ParamsArg(params0) ?? new JsonObject() };
        if (p1 != "native") bots["1"] = new JsonObject { ["level"] = int.Parse(p1), ["params"] = ParamsArg(params1) ?? new JsonObject() };
        m["bots"] = bots;
        using var doc = JsonDocument.Parse(m.ToJsonString());
        Console.WriteLine(BattleBot.Match.RunLine(doc.RootElement));
        return 0;
    }

    /// The building and skill lists a bot side gets (compare with an oracle's users[0]).
    public static int Data()
    {
        BattleBot.Match.UseRepoConfig();
        Console.WriteLine(JsonSerializer.Serialize(BattleBot.BotData.AllBuildings()));
        Console.WriteLine(JsonSerializer.Serialize(BattleBot.BotData.AllSkills()));
        return 0;
    }

    public static int Worker()
    {
        var stdout = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true };
        var stdin = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
        string line;
        while ((line = stdin.ReadLine()) != null)
        {
            if (line.Length == 0) continue;
            using var doc = JsonDocument.Parse(line);
            stdout.WriteLine(BattleBot.Match.RunLine(doc.RootElement));
        }
        return 0;
    }

    static ProcessStartInfo Self()
    {
        // the apphost next to this dll, or "dotnet BattleCli.dll"
        string exe = Environment.ProcessPath;
        var psi = new ProcessStartInfo { UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true,
            StandardOutputEncoding = Encoding.UTF8 };
        if (exe != null && Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
        {
            psi.FileName = exe;
            psi.ArgumentList.Add(typeof(Matches).Assembly.Location);
        }
        else psi.FileName = exe;
        psi.ArgumentList.Add("worker");
        return psi;
    }

    public static int Batch(string[] args)
    {
        string src = null, outPath = null;
        int jobs = Environment.ProcessorCount;
        for (int i = 1; i < args.Length; i++)
        {
            if (args[i] == "-j") jobs = int.Parse(args[++i]);
            else if (args[i] == "--out") outPath = args[++i];
            else src = args[i];
        }
        string text = src == null || src == "-" ? Console.In.ReadToEnd() : File.ReadAllText(src);
        var root = JsonNode.Parse(text);
        var list = (root is JsonObject o ? o["matches"] : root) as JsonArray ?? throw new ArgumentException("no matches");
        var lines = new List<string>();
        foreach (var x in list) lines.Add(x.ToJsonString());
        jobs = Math.Max(1, Math.Min(jobs, lines.Count));

        var output = outPath == null
            ? new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false))
            : new StreamWriter(outPath, false, new UTF8Encoding(false));
        output.AutoFlush = true;
        var gate = new object();
        int next = -1, done = 0;
        var sw = Stopwatch.StartNew();
        var workers = new Task[jobs];
        for (int k = 0; k < jobs; k++)
        {
            workers[k] = Task.Run(() =>
            {
                using var p = Process.Start(Self());
                p.StandardInput.AutoFlush = true;
                int i;
                while ((i = Interlocked.Increment(ref next)) < lines.Count)
                {
                    p.StandardInput.WriteLine(lines[i]);
                    string res = p.StandardOutput.ReadLine() ?? "{\"error\":\"worker exited\"}";
                    // prepend the index so the reader can restore the job order
                    string line = "{\"i\":" + i + "," + res.Substring(1);
                    lock (gate)
                    {
                        output.WriteLine(line);
                        done++;
                        Console.Error.Write($"\r  {done}/{lines.Count} matches, {sw.Elapsed.TotalSeconds:F0}s   ");
                    }
                }
                p.StandardInput.Close();
                p.WaitForExit();
            });
        }
        Task.WaitAll(workers);
        Console.Error.WriteLine($"\r  {lines.Count} matches in {sw.Elapsed.TotalSeconds:F1}s on {jobs} processes");
        output.Flush();
        if (outPath != null) output.Dispose();
        return 0;
    }
}
