// Difficulty levels and tunable params (Offline/Bot.lua Bot.LEVELS, Bot.PARAMS, makeLevel, Offline/BotParams.lua).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BattleBot
{
    public sealed class BotLevel
    {
        public string Name;
        public double Think, Reserve, Noise, Counter, ExtraGold;
        public bool Upgrade, Heroes, Tactics;
        // Bot.PARAMS
        public double HeroMul = 2.2, HeroProd = 1000, HeroSaveRatio = 1.5, CounterGain = 2.0;
        public double UpgradeMinCount = 4, UpgradeCrowd = 0.15, LateRound = 12, LateMagic = 1.12, LateTank = 1.1;
        public double EarlyRound = 3, EarlyCheap = 1.15, TacticCycle = 560, HoldTime = 60, TacticMinCount = 4, ZhushouAt = 0.6;

        public BotLevel Clone() => (BotLevel)MemberwiseClone();

        static BotLevel L(string name, double think, double reserve, double noise, double counter, bool upgrade, bool heroes,
            double extraGold, bool tactics) => new BotLevel
            {
                Name = name, Think = think, Reserve = reserve, Noise = noise, Counter = counter, Upgrade = upgrade,
                Heroes = heroes, ExtraGold = extraGold, Tactics = tactics,
            };

        public static readonly Dictionary<int, BotLevel> Levels = new Dictionary<int, BotLevel>
        {
            [1] = L("入门", 4.0, 200, 0.8, 0.0, false, false, 0, false),
            [2] = L("普通", 2.5, 100, 0.45, 0.4, true, false, 0, true),
            [3] = L("困难", 1.5, 40, 0.2, 0.8, true, true, 0, true),
            [4] = L("大师", 0.8, 0, 0.08, 1.0, true, true, 15, true),
            [5] = L("王者", 0.5, 0, 0.03, 1.0, true, true, 35, true),
        };

        static BotLevel()
        {
            var v = Levels[3].Clone();     // 30 = 困难 without tactic skills (evaluation variant)
            v.Tactics = false;
            v.Name = "困难(无战术)";
            Levels[30] = v;
        }

        /// Set one param by its Lua name; unknown names are ignored (Lua keeps them but nothing reads them).
        public void Set(string key, JsonElement v)
        {
            bool B() => v.ValueKind == JsonValueKind.True || (v.ValueKind != JsonValueKind.False && v.ValueKind != JsonValueKind.Null);
            double D() => v.ValueKind == JsonValueKind.Number ? v.GetDouble() : throw new ArgumentException($"param {key}: not a number");
            switch (key)
            {
                case "name": Name = v.ToString(); break;
                case "think": Think = D(); break;
                case "reserve": Reserve = D(); break;
                case "noise": Noise = D(); break;
                case "counter": Counter = D(); break;
                case "extraGold": ExtraGold = D(); break;
                case "upgrade": Upgrade = B(); break;
                case "heroes": Heroes = B(); break;
                case "tactics": Tactics = B(); break;
                case "heroMul": HeroMul = D(); break;
                case "heroProd": HeroProd = D(); break;
                case "heroSaveRatio": HeroSaveRatio = D(); break;
                case "counterGain": CounterGain = D(); break;
                case "upgradeMinCount": UpgradeMinCount = D(); break;
                case "upgradeCrowd": UpgradeCrowd = D(); break;
                case "lateRound": LateRound = D(); break;
                case "lateMagic": LateMagic = D(); break;
                case "lateTank": LateTank = D(); break;
                case "earlyRound": EarlyRound = D(); break;
                case "earlyCheap": EarlyCheap = D(); break;
                case "tacticCycle": TacticCycle = D(); break;
                case "holdTime": HoldTime = D(); break;
                case "tacticMinCount": TacticMinCount = D(); break;
                case "zhushouAt": ZhushouAt = D(); break;
            }
        }

        public void Apply(JsonElement obj)
        {
            if (obj.ValueKind != JsonValueKind.Object) return;
            foreach (var p in obj.EnumerateObject()) Set(p.Name, p.Value);
        }

        /// makeLevel(levelNo, merged) after Bot.NewHeadless: level → BotParams.lua overrides → params.
        public static BotLevel Make(int levelNo, JsonElement parameters, bool shipped = true)
        {
            var lv = (Levels.TryGetValue(levelNo, out var b) ? b : Levels[3]).Clone();
            if (shipped && Shipped.TryGetValue(levelNo.ToString(), out var o)) lv.Apply(o);
            lv.Apply(parameters);
            return lv;
        }

        // Offline/BotParams.lua (the JSON copy inside the --[[json ... ]] block, written by tune.py --apply)
        static Dictionary<string, JsonElement> _shipped;
        public static string ShippedPath;

        public static Dictionary<string, JsonElement> Shipped
        {
            get
            {
                if (_shipped != null) return _shipped;
                _shipped = new Dictionary<string, JsonElement>();
                string path = ShippedPath ?? Path.Combine(Paths.Root, "mods", "offline", "lua", "Offline", "BotParams.lua");
                if (path != "" && File.Exists(path))
                {
                    string text = File.ReadAllText(path).Replace("\r\n", "\n");
                    int i = text.IndexOf("--[[json\n", StringComparison.Ordinal);
                    int j = i < 0 ? -1 : text.IndexOf("\n]]", i, StringComparison.Ordinal);
                    if (i >= 0 && j > i)
                        foreach (var p in JsonDocument.Parse(text.Substring(i + 9, j - i - 9)).RootElement.EnumerateObject())
                            _shipped[p.Name] = p.Value.Clone();
                }
                return _shipped;
            }
        }
    }

    public static class Paths
    {
        static string _root;
        /// Repository root (the folder holding port/PORTING.md), found upwards from the executable.
        public static string Root
        {
            get
            {
                if (_root != null) return _root;
                var d = AppContext.BaseDirectory;
                while (d != null && !File.Exists(Path.Combine(d, "port", "PORTING.md"))) d = Path.GetDirectoryName(d);
                return _root = d ?? ".";
            }
        }
        public static string ConfigDir => Path.Combine(Root, "data", "re", "config");
    }
}
