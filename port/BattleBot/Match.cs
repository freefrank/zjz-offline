// Headless match on the C# core: Offline/Sim.lua Sim.Match + Offline/BattleBoot.lua BuildUserList, on PC.
// Input is one match of an Offline/Train.lua job:
//   { "cfg": 40007, "seed": 123, "maxFrames": 12000, "bots": { "0": {"level": 3, "params": {...}}, "1": {...} },
//     "controller": "native", "aiGold": 3, "aiStrategy": 1, "aiKing": 101, "aiRunes": "", "tag": ..., "trace": false }
// Output has the fields of Sim.Match's result (seed, frames, ended, winner, loserGroup, round, god, sec, bots, tag).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using BattleManager;
using MsgDef;

namespace BattleBot
{
    public static class Match
    {
        public const float INTERVAL = 0.1f;     // BattleField._serverUpdateInterval
        public const long DEFAULT_UID = 10001;  // UserData.basic_data.uid of the offline save

        static bool _configured;

        public static void UseRepoConfig()
        {
            if (_configured) return;
            _configured = true;
            if (ConfigSource.Directory == null) ConfigSource.Directory = Paths.ConfigDir;
        }

        static int Int(JsonElement o, string k, int def)
        {
            if (o.ValueKind == JsonValueKind.Object && o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number)
                return v.TryGetInt32(out var i) ? i : (int)v.GetDouble();
            return def;
        }

        static string Str(JsonElement o, string k, string def) =>
            o.ValueKind == JsonValueKind.Object && o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : def;

        static JsonElement Bot(JsonElement m, int pid)
        {
            if (m.TryGetProperty("bots", out var b) && b.ValueKind == JsonValueKind.Object && b.TryGetProperty(pid.ToString(), out var x)
                && x.ValueKind == JsonValueKind.Object) return x;
            return default;
        }

        static UserData User(long uid, int order, int king, string runes)
        {
            var u = new UserData();
            u.uid = uid;
            u.order = order;
            u.king_id = king;
            u.rune_list = runes;
            u.free_card_data = "";
            return u;
        }

        /// Boot.BuildUserList as Sim.Match calls it (ruleSide: a bot on side 0 gets every building and skill).
        public static List<UserData> Users(JsonElement m)
        {
            var me = User(DEFAULT_UID, 0, 101, "");
            me.is_ai_mode = 0;
            me.ai_gold_level = 3;
            me.building_list.AddRange(BotData.AllBuildings());
            me.skill_list.AddRange(BotData.AllSkills());

            var ai = User(2, 1, Int(m, "aiKing", 101), Str(m, "aiRunes", ""));
            bool rule = Bot(m, 1).ValueKind == JsonValueKind.Object || Str(m, "controller", "native") == "rule";
            if (rule)
            {
                ai.is_ai_mode = 0;
                ai.ai_gold_level = 3;
                ai.building_list.AddRange(BotData.AllBuildings());
                ai.skill_list.AddRange(BotData.AllSkills());
            }
            else
            {
                ai.is_ai_mode = 1;
                ai.ai_gold_level = Int(m, "aiGold", 3);
                ai.ai_strategy = Int(m, "aiStrategy", 1);
            }
            return new List<UserData> { me, ai };
        }

        sealed class God { public AttriComponent A; public bool Looked; }

        /// Run one match and write its result object to w.
        public static void Run(JsonElement m, Utf8JsonWriter w)
        {
            UseRepoConfig();
            var sw = Stopwatch.StartNew();
            int cfg = Int(m, "cfg", 40007);
            int seed = m.TryGetProperty("seed", out var se) && se.ValueKind == JsonValueKind.Number
                ? (int)se.GetDouble() : new System.Random().Next(1, 2000000000);
            int maxFrames = Int(m, "maxFrames", 12000);
            bool trace = m.TryGetProperty("trace", out var tr) && tr.ValueKind == JsonValueKind.True;

            var bt = new Battle();
            bt.Init(Users(m), seed, 0, cfg, 1);
            int frame = 0;
            var bots = new RuleBot[2];
            for (int pid = 0; pid < 2; pid++)
            {
                var bo = Bot(m, pid);
                if (bo.ValueKind != JsonValueKind.Object) continue;
                int level = Int(bo, "level", 3);
                var lv = BotLevel.Make(level, bo.TryGetProperty("params", out var p) ? p : default);
                bots[pid] = new RuleBot(bt, pid, level, lv, (long)seed + pid * 7919, () => frame);
                if (trace) bots[pid].Trace = new List<BotAction>();
            }

            bool ended = false;
            int loserGroup = 0;
            var sync = bt.SyncSystem;
            while (!ended && frame < maxFrames)
            {
                for (int pid = 0; pid < 2; pid++) bots[pid]?.Tick();
                bt.Update(INTERVAL);
                var fe = sync.GetBattleEvents();
                if (fe != null && fe.events != null)
                    foreach (var e in fe.events) if (e.eventType == 28) loserGroup = e.id;
                sync.ClearBattleEvent();
                frame++;
                if (bt.BattleEnd) ended = true;
            }

            var g0 = new God(); var g1 = new God();
            w.WriteStartObject();
            w.WriteNumber("seed", seed);
            w.WriteNumber("frames", frame);
            w.WriteBoolean("ended", ended);
            w.WriteNumber("winner", ended ? bt.Winner : -1);
            if (loserGroup != 0) w.WriteNumber("loserGroup", loserGroup); else w.WriteNull("loserGroup");
            w.WriteNumber("round", bt.GetCurrentRound());
            w.WriteStartArray("god");
            w.WriteNumberValue(RuleBot.GodRate(bt, 0, ref g0.A, ref g0.Looked));
            w.WriteNumberValue(RuleBot.GodRate(bt, 1, ref g1.A, ref g1.Looked));
            w.WriteEndArray();
            w.WriteNumber("sec", sw.Elapsed.TotalSeconds);
            w.WriteStartArray("bots");
            foreach (var b in bots)
            {
                if (b == null) continue;
                w.WriteStartObject();
                w.WriteNumber("pid", b.Pid);
                w.WriteNumber("level", b.LevelNo);
                w.WriteNumber("built", b.Built);
                w.WriteNumber("upgraded", b.Upgraded);
                w.WriteNumber("heroes", b.Heroes);
                w.WriteNumber("errors", b.Errors);
                if (b.LastError != null) w.WriteString("lastError", b.LastError);
                if (b.Trace != null)
                {
                    w.WriteStartArray("trace");
                    foreach (var a in b.Trace)
                    {
                        w.WriteStartArray();
                        w.WriteNumberValue(a.Frame); w.WriteStringValue(a.Kind); w.WriteNumberValue(a.Slot);
                        w.WriteNumberValue(a.Id); w.WriteNumberValue(a.Branch);
                        w.WriteEndArray();
                    }
                    w.WriteEndArray();
                }
                w.WriteEndObject();
            }
            w.WriteEndArray();
            if (m.TryGetProperty("tag", out var tag)) { w.WritePropertyName("tag"); tag.WriteTo(w); }
            w.WriteEndObject();
        }

        /// One match → one JSON line. Exceptions become {"error": ..., "tag": ...} like Train.lua's pcall.
        public static string RunLine(JsonElement m)
        {
            var ms = new MemoryStream();
            try
            {
                using (var w = new Utf8JsonWriter(ms)) Run(m, w);
            }
            catch (Exception e)
            {
                ms = new MemoryStream();
                using var w = new Utf8JsonWriter(ms);
                w.WriteStartObject();
                w.WriteString("error", e.GetType().Name + ": " + e.Message);
                if (m.ValueKind == JsonValueKind.Object && m.TryGetProperty("tag", out var tag)) { w.WritePropertyName("tag"); tag.WriteTo(w); }
                w.WriteEndObject();
            }
            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}
