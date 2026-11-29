// Ad-hoc probes while bringing the port to bit-exactness.
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BattleManager;

static class Debug
{
    const BindingFlags ANY = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static object Get(object o, string f) => o.GetType().GetField(f, ANY)?.GetValue(o)
        ?? o.GetType().BaseType?.GetField(f, ANY)?.GetValue(o);

    // timers <oracle> <from> <to>: run the battle, dump timer list each frame in [from, to]
    public static int Timers(string path, int from, int to)
    {
        ConfigSource.Directory = Replay.ConfigDir;
        var o = JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        var inputs = o.GetProperty("inputs").EnumerateArray().ToList();
        var bt = new Battle();
        bt.Init(Replay.Users(o.GetProperty("users")), o.GetProperty("seed").GetInt32(), 0, o.GetProperty("cfg").GetInt32(), 1);
        int next = 0;
        for (int f = 0; f <= to; f++)
        {
            while (next < inputs.Count && inputs[next].GetProperty("f").GetInt32() <= f) Replay.Apply(bt, inputs[next++]);
            bt.Update(0.1f);
            var ev = bt.SyncSystem.GetBattleEvents().events.Select(e => e.eventType).ToList();
            bt.SyncSystem.ClearBattleEvent();
            if (f < from) continue;
            var ts = typeof(Battle).GetField("_timerSystem", ANY).GetValue(bt);
            float t = (float)Get(ts, "_timeSinceStart");
            var list = (IList)Get(ts, "_timerList");
            Console.WriteLine($"f{f} t={t:R} events[{string.Join(",", ev)}] round={bt.GetCurrentRound()}");
            foreach (var tm in list)
                Console.WriteLine($"   next={(float)Get(tm, "_nextTime"):R} int={(float)Get(tm, "_interval"):R} n={Get(tm, "_count")}/{Get(tm, "_totalCount")} task={((Delegate)Get(tm, "_task"))?.Method.Name}");
        }
        return 0;
    }

    static string V(object v) { var x = (BattleManager.Vector3)v; return $"({x.X:R},{x.Z:R})"; }

    // mv <oracle> <actorId> <from> <to>: dump the actor's movement fields each frame in [from, to]
    public static int Mv(string path, int id, int from, int to)
    {
        ConfigSource.Directory = Replay.ConfigDir;
        var o = JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        var inputs = o.GetProperty("inputs").EnumerateArray().ToList();
        var bt = new Battle();
        bt.Init(Replay.Users(o.GetProperty("users")), o.GetProperty("seed").GetInt32(), o.GetProperty("ai").GetInt32(),
            o.GetProperty("cfg").GetInt32(), o.GetProperty("gameMode").GetInt32());
        float interval = o.GetProperty("interval").GetSingle();
        int next = 0;
        for (int f = 0; f <= to; f++)
        {
            while (next < inputs.Count && inputs[next].GetProperty("f").GetInt32() <= f) Replay.Apply(bt, inputs[next++]);
            bt.Update(interval);
            var evs = bt.SyncSystem.GetBattleEvents().events.Where(e => e.id == id).Select(e => e.eventType + (e.pos != null ? $"@({e.pos.vX:R},{e.pos.vZ:R})" : "") + ":" + e.iArg1).ToList();
            bt.SyncSystem.ClearBattleEvent();
            if (f < from) continue;
            var upd = (System.Collections.Generic.List<Actor>)typeof(Battle).GetField("_updateActorList", ANY).GetValue(bt);
            var a = upd.FirstOrDefault(x => x.ActorID == id);
            if (a == null) { Console.WriteLine($"f{f} (no actor) ev[{string.Join(",", evs)}]"); continue; }
            var mc = a.GetComponent<MovementComponent>(ComponentType.MovementComponent);
            var wps = (System.Collections.Generic.List<BattleManager.Vector3>)Get(mc, "_waypoints");
            Console.WriteLine($"f{f} pos={V(a.Transform.Position)} st={Get(mc, "_currentMovingState")} need={Get(mc, "_needMove")} idx={Get(mc, "_currentWaypointIndex")} wp={V(Get(mc, "_currentWaypoint"))} tgt={Get(mc,"_targetGridPos")} ev[{string.Join(",", evs)}]");
            Console.WriteLine("    wps " + string.Join(" ", wps.Select(w => V(w))));
        }
        return 0;
    }
}

static class Bench
{
    // bench <oracle> [repeat]: replay inputs only (no per-frame comparison), report steps/s
    public static int Run(string path, int repeat)
    {
        ConfigSource.Directory = Replay.ConfigDir;
        var o = JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        var inputs = o.GetProperty("inputs").EnumerateArray().ToList();
        int frames = o.GetProperty("frames").GetInt32();
        long total = 0;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        int winner = 0;
        for (int r = 0; r < repeat; r++)
        {
            var bt = new Battle();
            bt.Init(Replay.Users(o.GetProperty("users")), o.GetProperty("seed").GetInt32(), 0, o.GetProperty("cfg").GetInt32(), 1);
            int next = 0;
            for (int f = 0; f < frames && !bt.BattleEnd; f++)
            {
                while (next < inputs.Count && inputs[next].GetProperty("f").GetInt32() <= f) Replay.Apply(bt, inputs[next++]);
                bt.Update(0.1f);
                bt.SyncSystem.ClearBattleEvent();
                total++;
            }
            winner = bt.Winner;
        }
        double s = sw.Elapsed.TotalSeconds;
        Console.WriteLine($"{Path.GetFileNameWithoutExtension(path)}: {repeat} runs, {total} steps in {s:F1}s = {total / s:F0} steps/s, {repeat / s:F1} battles/s (winner {winner})");
        return 0;
    }
}
