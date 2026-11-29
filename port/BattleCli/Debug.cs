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
}
