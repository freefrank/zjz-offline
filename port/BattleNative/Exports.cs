// C ABI of the battle core, for the game's LuaJIT ffi (Offline/Port.lua). One battle at a time per process
// (the battle code keeps static state), all calls from the game's main thread.
//
// Strings in: (const char* utf8, int len). Results that are text land in a buffer owned by the library:
// zjz_result() / zjz_last_error() return a pointer valid until the next call that writes it.
// Every export catches everything: an exception that leaves an UnmanagedCallersOnly method kills the game.
// Error returns are negative; zjz_last_error() says why.
//
//   zjz_version()                       ABI version
//   zjz_set_config(name, text)          config text by file name ("Unit.json"), as the game's GameConfig cache has it
//   zjz_reset_configs()                 forget parsed configs (call after changing texts)
//   zjz_begin(json)                     {users:[UserData...], seed, ai, cfg, gameMode} -> new Battle + Init
//   zjz_input(json)                     {t, p, a}  (Recorder input) -> 1 applied, 0 refused, <0 error
//   zjz_step(dt)                        Battle.Update(dt), collects this step's events -> event count
//   zjz_events()                        EventRec[count] of the last step (struct below)
//   zjz_strings()                       UTF-8 pool the EventRec sOff/sLen point into
//   zjz_query(json)                     {q:"battle"} | {q:"player", p} -> JSON text in zjz_result(), returns its length
//   zjz_selftest(kind)                  1 null dereference caught, 2 exception caught, 3 GC
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using BattleManager;
using MsgDef;

namespace BattleNative
{
    [StructLayout(LayoutKind.Sequential)]
    public struct EventRec
    {
        public int type, id, iArg1;
        public float fArg2;
        public int hasPos;          // 0: SyncEvent.pos was null
        public float x, y, z;
        public int sOff, sLen;      // sLen -1: sArg3 was null
    }

    public static unsafe class Exports
    {
        const int ABI = 1;

        static Battle _bt;
        static int _frame;
        static EventRec* _ev;
        static int _evCap;
        static byte* _str;
        static int _strCap, _strLen;
        static byte* _res;
        static int _resCap;
        static byte* _err;
        static int _errCap;

        static string S(byte* p, int n) => p == null || n <= 0 ? "" : Encoding.UTF8.GetString(p, n);

        static byte* Put(string s, ref byte* buf, ref int cap, out int len)
        {
            int n = Encoding.UTF8.GetByteCount(s);
            if (n + 1 > cap)
            {
                cap = Math.Max(n + 1, Math.Max(256, cap * 2));
                buf = (byte*)NativeMemory.Realloc(buf, (nuint)cap);
            }
            fixed (char* c = s) Encoding.UTF8.GetBytes(c, s.Length, buf, n);
            buf[n] = 0;
            len = n;
            return buf;
        }

        static int Fail(Exception e, int code = -1)
        {
            try
            {
                var sb = new StringBuilder();
                for (var x = e; x != null; x = x.InnerException)
                    sb.Append(x.GetType().Name).Append(": ").Append(x.Message).Append('\n').Append(x.StackTrace).Append('\n');
                Put(sb.ToString(), ref _err, ref _errCap, out _);
            }
            catch { }
            return code;
        }

        static int Fail(string msg, int code)
        {
            try { Put(msg, ref _err, ref _errCap, out _); } catch { }
            return code;
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_version")]
        public static int Version()
        {
            Roots.Keep();
            return ABI;
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_last_error")]
        public static byte* LastError() => _err;

        [UnmanagedCallersOnly(EntryPoint = "zjz_result")]
        public static byte* Result() => _res;

        [UnmanagedCallersOnly(EntryPoint = "zjz_set_config")]
        public static int SetConfig(byte* name, int nlen, byte* text, int tlen)
        {
            try
            {
                ConfigSource.Directory = null;
                ConfigSource.Texts[S(name, nlen)] = S(text, tlen);
                return 0;
            }
            catch (Exception e) { return Fail(e); }
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_reset_configs")]
        public static int ResetConfigs()
        {
            try { return ResetConfigSingletons(); }
            catch (Exception e) { return Fail(e); }
        }

        // DataBaseConfig<T>._instance for every config class -> null (parsed again on next use)
        static int ResetConfigSingletons()
        {
            int n = 0;
            foreach (var t in typeof(Battle).Assembly.GetTypes())
            {
                var b = t.BaseType;
                if (b == null || !b.IsGenericType || b.GetGenericTypeDefinition() != typeof(DataBaseConfig<>)) continue;
                var f = b.GetField("_instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                if (f == null) continue;
                f.SetValue(null, null);
                n++;
            }
            return n;
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_begin")]
        public static int Begin(byte* json, int len)
        {
            try
            {
                _bt = null;
                using var doc = JsonDocument.Parse(S(json, len));
                var o = doc.RootElement;
                var users = o.TryGetProperty("users", out var u) && u.ValueKind == JsonValueKind.Array ? Inputs.Users(u) : null;
                int I(string k, int d) => o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : d;
                var bt = new HostBattle();
                bt.Init(users, I("seed", 0), I("ai", 0), I("cfg", 1), I("gameMode", 1));
                _bt = bt;
                _frame = 0;
                return 0;
            }
            catch (Exception e) { _bt = null; return Fail(e); }
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_input")]
        public static int Input(byte* json, int len)
        {
            try
            {
                if (_bt == null) return Fail("no battle", -3);
                using var doc = JsonDocument.Parse(S(json, len));
                int r = Inputs.Apply(_bt, doc.RootElement);
                if (r == -2) return Fail("unknown input " + doc.RootElement.ToString(), -2);
                return r;
            }
            catch (Exception e) { return Fail(e); }
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_step")]
        public static int Step(float dt)
        {
            try
            {
                if (_bt == null) return Fail("no battle", -3);
                _bt.Update(dt);
                _frame++;
                var sync = _bt.SyncSystem;
                var list = sync.GetBattleEvents()?.events;
                int n = list?.Count ?? 0;
                if (n > _evCap)
                {
                    _evCap = Math.Max(n, Math.Max(64, _evCap * 2));
                    _ev = (EventRec*)NativeMemory.Realloc(_ev, (nuint)(_evCap * sizeof(EventRec)));
                }
                _strLen = 0;
                for (int i = 0; i < n; i++)
                {
                    var e = list[i];
                    EventRec r;
                    r.type = e.eventType; r.id = e.id; r.iArg1 = e.iArg1; r.fArg2 = e.fArg2;
                    var p = e.pos;
                    if (p != null) { r.hasPos = 1; r.x = p.vX; r.y = p.vY; r.z = p.vZ; }
                    else { r.hasPos = 0; r.x = r.y = r.z = 0; }
                    if (e.sArg3 == null) { r.sOff = 0; r.sLen = -1; }
                    else
                    {
                        int bl = Encoding.UTF8.GetByteCount(e.sArg3);
                        if (_strLen + bl + 1 > _strCap)
                        {
                            _strCap = Math.Max(_strLen + bl + 1, Math.Max(1024, _strCap * 2));
                            _str = (byte*)NativeMemory.Realloc(_str, (nuint)_strCap);
                        }
                        fixed (char* c = e.sArg3) Encoding.UTF8.GetBytes(c, e.sArg3.Length, _str + _strLen, bl);
                        r.sOff = _strLen; r.sLen = bl;
                        _strLen += bl;
                        _str[_strLen++] = 0;
                    }
                    _ev[i] = r;
                }
                sync.ClearBattleEvent();
                return n;
            }
            catch (Exception e) { return Fail(e); }
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_events")]
        public static EventRec* Events() => _ev;

        [UnmanagedCallersOnly(EntryPoint = "zjz_strings")]
        public static byte* Strings() => _str;

        static string F(float f) => f.ToString("R", CultureInfo.InvariantCulture);

        static float Hp(Actor a, AttriType t)
        {
            var at = a?.GetComponent<AttriComponent>(ComponentType.AttriComponent);
            return at == null ? -1f : at.Get(t);
        }

        [UnmanagedCallersOnly(EntryPoint = "zjz_query")]
        public static int Query(byte* json, int len)
        {
            try
            {
                if (_bt == null) return Fail("no battle", -3);
                using var doc = JsonDocument.Parse(S(json, len));
                var o = doc.RootElement;
                string q = o.GetProperty("q").GetString();
                var sb = new StringBuilder();
                if (q == "battle")
                {
                    sb.Append("{\"frame\":").Append(_frame)
                      .Append(",\"ended\":").Append(_bt.BattleEnd ? "true" : "false")
                      .Append(",\"winner\":").Append(_bt.Winner)
                      .Append(",\"round\":").Append(_bt.GetCurrentRound())
                      .Append(",\"godHp\":[").Append(F(Hp(_bt.LeftGOW, AttriType.curHp))).Append(',')
                      .Append(F(Hp(_bt.LeftGOW, AttriType.maxHp))).Append(',')
                      .Append(F(Hp(_bt.RightGOW, AttriType.curHp))).Append(',')
                      .Append(F(Hp(_bt.RightGOW, AttriType.maxHp))).Append("]}");
                }
                else if (q == "player")
                {
                    int pid = o.GetProperty("p").GetInt32();
                    var pl = _bt.GetPlayer(pid);
                    if (pl == null) return Fail("no player " + pid, -4);
                    sb.Append("{\"gold\":").Append(pl.MyGold)
                      .Append(",\"productivity\":").Append(pl.MyProductivity)
                      .Append(",\"killGetGold\":").Append(pl.KillGetGold)
                      .Append(",\"breakoutGetGold\":").Append(pl.BreakoutGetGold)
                      .Append(",\"skillUseGold\":").Append(pl.SkillUseGold)
                      .Append(",\"IsFirstBlood\":").Append(pl.IsFirstBlood)
                      .Append(",\"rtn\":").Append(JsonSerializerString(pl.CurrentRtnString))
                      .Append(",\"buildings\":{");
                    bool first = true;
                    var bs = pl.Buildings;
                    if (bs != null)
                        foreach (var kv in bs)
                        {
                            if (kv.Value == null) continue;
                            if (!first) sb.Append(',');
                            first = false;
                            sb.Append('"').Append(kv.Key).Append("\":").Append(kv.Value.DataID);
                        }
                    sb.Append("}}");
                }
                else return Fail("unknown query " + q, -2);
                Put(sb.ToString(), ref _res, ref _resCap, out int n);
                return n;
            }
            catch (Exception e) { return Fail(e); }
        }

        static string JsonSerializerString(string s)
        {
            if (s == null) return "null";
            var sb = new StringBuilder("\"");
            foreach (char c in s)
            {
                if (c == '"' || c == '\\') sb.Append('\\').Append(c);
                else if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                else sb.Append(c);
            }
            return sb.Append('"').ToString();
        }

        class Box { public int V = 5; }

        [UnmanagedCallersOnly(EntryPoint = "zjz_selftest")]
        public static int SelfTest(int kind)
        {
            try
            {
                switch (kind)
                {
                    case 1:
                        try { Box b = Environment.TickCount == int.MinValue + 7 ? new Box() : null; return b.V; }
                        catch (NullReferenceException) { return 1; }
                    case 2:
                        try { throw new InvalidOperationException("x"); }
                        catch (InvalidOperationException) { return 2; }
                    case 3:
                        var l = new List<int[]>();
                        for (int i = 0; i < 2000; i++) l.Add(new int[1000]);
                        GC.Collect();
                        return 3;
                    default: return 0;
                }
            }
            catch (Exception e) { return Fail(e); }
        }
    }
}
