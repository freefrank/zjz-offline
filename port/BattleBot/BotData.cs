// Unit data the rule bot reads (Offline/Bot.lua unitOfBuilding, Offline/BattleBoot.lua AllBuildings/AllSkills).
// Read through ConfigSource, the same source the battle core uses, so mods change both together.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using BattleManager;

namespace BattleBot
{
    public sealed class UnitInfo
    {
        public string Bid, Unit;
        public double Cost, Range, Dps, Ehp, Power;
        public double Atk, Def;
        public bool Hero;
        public List<string> Upgrade;      // null when the Upgrade field is not an array (Lua: type(...) ~= "table")
    }

    public static class BotData
    {
        static Dictionary<string, JsonElement> _buildings, _units, _magic;
        static readonly Dictionary<string, UnitInfo> _cache = new Dictionary<string, UnitInfo>();
        static List<int> _allBuildings, _allSkills;

        static Dictionary<string, JsonElement> Load(string name)
        {
            string text = ConfigSource.Read(name) ?? throw new InvalidOperationException("config not found: " + name);
            var d = new Dictionary<string, JsonElement>();
            foreach (var p in JsonDocument.Parse(text).RootElement.EnumerateObject()) d[p.Name] = p.Value.Clone();
            return d;
        }

        static Dictionary<string, JsonElement> Buildings => _buildings ??= Load("Building.json");
        static Dictionary<string, JsonElement> Units => _units ??= Load("Unit.json");
        static Dictionary<string, JsonElement> Magic => _magic ??= Load("MagicCfg.json");

        /// Forget cached configs (after ConfigSource changes).
        public static void Reset()
        {
            _buildings = _units = _magic = null;
            _cache.Clear();
            _allBuildings = _allSkills = null;
        }

        // Lua tonumber(v): numbers and numeric strings, otherwise nil
        internal static double? Num(JsonElement o, string k)
        {
            if (o.ValueKind != JsonValueKind.Object || !o.TryGetProperty(k, out var v)) return null;
            if (v.ValueKind == JsonValueKind.Number) return v.GetDouble();
            if (v.ValueKind == JsonValueKind.String &&
                double.TryParse(v.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
            return null;
        }

        // Lua tostring(v) for the scalar values used as ids
        internal static string Str(JsonElement v)
        {
            switch (v.ValueKind)
            {
                case JsonValueKind.Number:
                    double d = v.GetDouble();
                    if (d == Math.Floor(d) && Math.Abs(d) < 1e15) return ((long)d).ToString(CultureInfo.InvariantCulture);
                    return d.ToString("R", CultureInfo.InvariantCulture);
                case JsonValueKind.String: return v.GetString();
                case JsonValueKind.True: return "true";
                case JsonValueKind.False: return "false";
                default: return "nil";
            }
        }

        static string Field(JsonElement o, string k) =>
            o.ValueKind == JsonValueKind.Object && o.TryGetProperty(k, out var v) ? Str(v) : "nil";

        /// Offline/Bot.lua unitOfBuilding(bid); null where Lua has false.
        public static UnitInfo OfBuilding(string bid)
        {
            if (_cache.TryGetValue(bid, out var c)) return c;
            UnitInfo info = null;
            if (Buildings.TryGetValue(bid, out var b) && Units.TryGetValue(Field(b, "UnitGo"), out var u))
            {
                double dmg = ((Num(u, "DmgMin") ?? 0) + (Num(u, "DmgMax") ?? 0)) / 2;
                double dps = dmg / Math.Max(0.3, Num(u, "AtkCool") ?? 1);
                if ((Num(u, "Harea") ?? 0) > 0 || (Num(u, "Qarea") ?? 0) > 0) dps = dps * 1.4;
                double ehp = (Num(u, "HP") ?? 0) * (1 + (Num(u, "DefNum") ?? 0) * 0.06);
                double count = Math.Max(1, Num(b, "PoBulid") ?? 1);
                List<string> up = null;
                if (b.TryGetProperty("Upgrade", out var ue) && (ue.ValueKind == JsonValueKind.Array || ue.ValueKind == JsonValueKind.Object))
                {
                    up = new List<string>();
                    if (ue.ValueKind == JsonValueKind.Array)
                        foreach (var x in ue.EnumerateArray()) { if (x.ValueKind == JsonValueKind.Null) break; up.Add(Str(x)); }
                }
                info = new UnitInfo
                {
                    Bid = bid, Unit = Field(b, "UnitGo"), Cost = Num(b, "GoldCost") ?? 999,
                    Atk = Num(u, "AtkType") ?? 1, Def = Num(u, "DefType") ?? 1,
                    Range = Num(u, "RangeN") ?? 100, Dps = dps, Ehp = ehp,
                    Hero = b.TryGetProperty("IfHero", out var h) && h.ValueKind == JsonValueKind.Number && h.GetDouble() == 1,
                    Power = Math.Sqrt(Math.Max(1, dps * ehp)) * Math.Sqrt(count),
                    Upgrade = up,
                };
            }
            _cache[bid] = info;
            return info;
        }

        /// unitInfoByUnitID: building actors carry the unit id; the base building is "6" .. uid .. "0".
        public static UnitInfo OfUnitID(int uid) => OfBuilding("6" + uid.ToString(CultureInfo.InvariantCulture) + "0");

        /// Offline/BattleBoot.lua Boot.AllBuildings(): every unlocked base building, sorted as strings.
        public static List<int> AllBuildings()
        {
            if (_allBuildings != null) return _allBuildings;
            var ids = new List<string>();
            foreach (var kv in Buildings)
            {
                var b = kv.Value;
                if (Num(b, "IfUnlock") == 1 && Num(b, "IfBaseBuild") == 1 && Field(b, "BaseSkin") == kv.Key
                    && Num(b, "CostLv") < 100 && Num(b, "UnitRace") != 9) ids.Add(kv.Key);
            }
            ids.Sort(string.CompareOrdinal);
            return _allBuildings = ids.ConvertAll(s => int.Parse(s, CultureInfo.InvariantCulture));
        }

        /// Boot.AllSkills(): every MagicCfg id, sorted as strings.
        public static List<int> AllSkills()
        {
            if (_allSkills != null) return _allSkills;
            var ids = new List<string>(Magic.Keys);
            ids.Sort(string.CompareOrdinal);
            return _allSkills = ids.ConvertAll(s => int.Parse(s, CultureInfo.InvariantCulture));
        }
    }
}
