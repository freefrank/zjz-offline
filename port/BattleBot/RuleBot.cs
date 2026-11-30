// C# port of the rule bot (mods/offline/lua/Offline/Bot.lua), headless variant (Bot.NewHeadless / Bot.Tick).
// Reads the battle directly and acts through the same Battle/Player calls the Lua bot makes by reflection
// (also what Offline/Replay.lua apply() replays): AddStructureWithID, UpgradeStructure, UseSkill,
// GetUnitCard, Player.ChangeMyGold.
// Keep this a literal port: same double arithmetic, same order of random draws, same quirks.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using BattleManager;

namespace BattleBot
{
    /// Park-Miller generator of Bot.newRand(seed).
    public sealed class ParkMiller
    {
        long _state;
        public ParkMiller(long seed)
        {
            long m = 2147483646;
            _state = ((seed % m) + m) % m + 1;
        }
        public double Next()
        {
            _state = _state * 16807 % 2147483647;
            return _state / 2147483647.0;
        }
    }

    public struct BotAction
    {
        public int Frame, Pid, Slot, Id, Branch;
        public string Kind;      // bot_build | bot_hero | bot_upgrade | bot_skill | bot_gold (Recorder input names) | card (GetUnitCard)
        public override string ToString() => $"{Frame} p{Pid} {Kind} slot={Slot} id={Id} branch={Branch}";
    }

    public sealed class RuleBot
    {
        // attack type x armor type (C# Caculate.Coefficient); Lua COEF[atk][def]
        static readonly double[][] COEF =
        {
            new[] { 0.9, 1.3, 0.8, 0.9, 1.0, 0.85 },
            new[] { 0.8, 1.0, 1.3, 0.8, 1.0, 0.85 },
            new[] { 1.3, 0.8, 1.1, 0.7, 1.0, 0.85 },
            new[] { 0.9, 0.9, 0.8, 1.3, 1.0, 0.85 },
            new[] { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 },
            new[] { 1.1, 1.1, 1.1, 1.1, 1.1, 1.1 },
            new[] { 1.0, 1.0, 1.0, 1.0, 1.0, 0.85 },
        };

        // slots 0..23 are barracks (24/25 heroes); x closest to the middle line first
        static readonly int[] FRONT = { 23, 22, 21, 17, 16, 15, 9, 8, 7 };
        static readonly int[] MID = { 14, 13, 6, 5, 4, 3 };
        static readonly int[] BACK = { 12, 11, 10, 20, 19, 18, 2, 1, 0 };

        const int SK_TUN = 700001, SK_CHONG = 700002, SK_ZHUSHOU = 700003;
        static readonly Regex Digits = new Regex("[0-9]+", RegexOptions.CultureInvariant);

        public readonly int Pid, LevelNo;
        public readonly BotLevel Level;
        readonly Battle _bt;
        readonly ParkMiller _rand;
        readonly Func<int> _frame;

        public int Built, Upgraded, Heroes, Errors;
        public string LastError;
        public bool Dead;
        public List<BotAction> Trace;            // set to a list to record actions

        int _nextThink = 10;
        double _lastRound = -1;
        bool _zhushouUsed;
        double? _nextTun, _chongAt;

        public RuleBot(Battle bt, int pid, int levelNo, BotLevel level, long seed, Func<int> frame)
        {
            _bt = bt; Pid = pid; LevelNo = levelNo; Level = level; _rand = new ParkMiller(seed); _frame = frame;
        }

        /// Bot.Tick: called before each Battle.Update with the number of steps already run.
        public void Tick()
        {
            int frame = _frame();
            if (Dead || frame < _nextThink) return;
            _nextThink = frame + Math.Max(1, (int)Math.Floor(Level.Think * 10 + 0.5));
            try
            {
                Think();
            }
            catch (Exception e)
            {
                Errors++;
                LastError = e.GetType().Name + ": " + e.Message;
                if (Errors > 20) Dead = true;
            }
        }

        void Record(string kind, int slot = -1, int id = 0, int branch = 0) =>
            Trace?.Add(new BotAction { Frame = _frame(), Pid = Pid, Kind = kind, Slot = slot, Id = id, Branch = branch });

        static double Coef(double atk, double def)
        {
            var row = atk >= 1 && atk <= 7 && atk == Math.Floor(atk) ? COEF[(int)atk - 1] : COEF[0];
            return def >= 1 && def <= 6 && def == Math.Floor(def) ? row[(int)def - 1] : 1;
        }

        // my damage on them / their damage on me
        static double CounterFactor(UnitInfo me, List<UnitInfo> enemies)
        {
            if (enemies.Count == 0) return 1;
            double off = 0, def = 0;
            foreach (var e in enemies)
            {
                off = off + Coef(me.Atk, e.Def);
                def = def + Coef(e.Atk, me.Def);
            }
            return (off / enemies.Count) / (def / enemies.Count);
        }

        static double PhaseFactor(UnitInfo info, double round, BotLevel L)
        {
            double f = 1;
            if (round >= L.LateRound)
            {
                if (info.Atk == 2 || info.Atk == 3) f = f * L.LateMagic;
                if (info.Range >= 300 && info.Ehp >= 700) f = f * L.LateTank;
            }
            else if (round <= L.EarlyRound)
            {
                if (info.Cost <= 150) f = f * L.EarlyCheap;
            }
            return f;
        }

        static int? PickSlot(UnitInfo info, SortedDictionary<int, int> mine)
        {
            int[][] order;
            if (info.Range <= 160 && info.Ehp >= 600) order = new[] { FRONT, MID, BACK };
            else if (info.Range >= 300) order = new[] { BACK, MID, FRONT };
            else order = new[] { MID, FRONT, BACK };
            foreach (var group in order)
                foreach (var slot in group)
                    if (!mine.ContainsKey(slot)) return slot;
            return null;
        }

        // slot -> unit id, iterated in slot order (the Lua bot sorts the slots too)
        static SortedDictionary<int, int> ReadBuildings(Player p)
        {
            var o = new SortedDictionary<int, int>();
            var d = p.Buildings;
            if (d == null) return o;
            foreach (var kv in d) if (kv.Value != null) o[kv.Key] = kv.Value.DataID;
            return o;
        }

        bool UseSkill(int id)
        {
            try
            {
                _bt.UseSkill(id, Pid, default, 0);
            }
            catch (Exception)
            {
                return false;
            }
            Record("bot_skill", -1, id);
            return true;
        }

        static readonly FieldInfo FComps = typeof(Actor).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        AttriComponent _godAttri;
        bool _godLooked;

        /// SimMT:GodRate: god HP ratio from Battle.LeftGOW/RightGOW's AttriComponent (1 when unknown).
        public static double GodRate(Battle bt, int pid, ref AttriComponent cache, ref bool looked)
        {
            if (!looked)
            {
                looked = true;
                try
                {
                    var actor = pid == 0 ? bt.LeftGOW : bt.RightGOW;
                    if (actor != null && FComps.GetValue(actor) is ActorComponent[] comps)
                        foreach (var c in comps)
                            if (c != null && c.GetType() == typeof(AttriComponent)) { cache = (AttriComponent)c; break; }
                }
                catch (Exception) { cache = null; }
            }
            if (cache == null) return 1;
            double cur = cache.Get(AttriType.curHp), max = cache.Get(AttriType.maxHp);
            if (max <= 0) return 1;
            return cur / max;
        }

        void Tactics(int myCount)
        {
            var L = Level;
            int now = _frame();
            double rate = GodRate(_bt, Pid, ref _godAttri, ref _godLooked);
            if (!_zhushouUsed && rate < L.ZhushouAt)
                if (UseSkill(SK_ZHUSHOU)) _zhushouUsed = true;
            if (myCount < L.TacticMinCount) return;
            if (_nextTun == null || now >= _nextTun)
            {
                if (UseSkill(SK_TUN))
                {
                    _chongAt = now + L.HoldTime;
                    _nextTun = now + L.TacticCycle;
                }
            }
            else if (_chongAt != null && now >= _chongAt)
            {
                UseSkill(SK_CHONG);
                _chongAt = null;
            }
        }

        sealed class Option
        {
            public string Kind;
            public UnitInfo Info;
            public double Score;
            public int Slot, Idx;
        }

        /// One think() of Offline/Bot.lua.
        void Think()
        {
            var bt = _bt;
            var me = bt.GetPlayer(Pid);
            var foe = bt.GetPlayer(1 - Pid);
            var L = Level;
            double round = bt.GetCurrentRound();

            // extra economy (higher levels)
            if (L.ExtraGold > 0 && round != _lastRound)
            {
                _lastRound = round;
                if (round > 0)
                {
                    bool ok = true;
                    try { me.ChangeMyGold((int)L.ExtraGold, eGoldChange.Salary); } catch (Exception) { ok = false; }
                    if (ok) Record("bot_gold", -1, (int)L.ExtraGold);
                }
            }

            double gold = me.MyGold;
            string rtn = me.CurrentRtnString;
            if (string.IsNullOrEmpty(rtn))
            {
                bt.GetUnitCard(Pid);
                Record("card");
                return;
            }
            var hand = new List<string>();
            foreach (System.Text.RegularExpressions.Match m in Digits.Matches(rtn)) hand.Add(m.Value);

            var mine = ReadBuildings(me);
            var enemies = new List<UnitInfo>();
            foreach (var kv in ReadBuildings(foe))
            {
                var info = BotData.OfUnitID(kv.Value);
                if (info != null) enemies.Add(info);
            }
            int myCount = mine.Count;
            double productivity = me.MyProductivity;
            if (L.Tactics)
            {
                try { Tactics(myCount); } catch (Exception) { }
            }

            // candidates: barracks (0..23), heroes (24/25), upgrades, all by power per gold
            int? heroSlot = null;
            foreach (int hs in new[] { 24, 25 }) if (!mine.ContainsKey(hs)) { heroSlot = hs; break; }
            bool wantHero = L.Heroes && heroSlot != null && productivity >= L.HeroProd;
            var options = new List<Option>();
            Option heroSave = null;
            foreach (var bid in hand)
            {
                var info = BotData.OfBuilding(bid);
                if (info != null && (!info.Hero || wantHero))
                {
                    double score = info.Power / info.Cost;
                    score = score * (1 + L.Counter * (CounterFactor(info, enemies) - 1) * L.CounterGain);
                    score = score * PhaseFactor(info, round, L);
                    if (info.Hero) score = score * L.HeroMul;
                    score = score * (1 + (_rand.Next() * 2 - 1) * L.Noise);
                    if (info.Cost <= gold - L.Reserve)
                        options.Add(new Option { Kind = info.Hero ? "hero" : "build", Info = info, Score = score });
                    else if (info.Hero && (heroSave == null || score > heroSave.Score))
                        heroSave = new Option { Info = info, Score = score };
                }
            }
            if (L.Upgrade && myCount >= L.UpgradeMinCount)
            {
                foreach (var kv in mine)
                {
                    var cur = BotData.OfUnitID(kv.Value);
                    if (cur != null && !cur.Hero && cur.Upgrade != null)
                    {
                        for (int i = 0; i < cur.Upgrade.Count; i++)
                        {
                            var nxt = BotData.OfBuilding(cur.Upgrade[i]);
                            if (nxt != null && nxt.Cost > 0 && nxt.Cost <= gold - L.Reserve)
                            {
                                double gain = Math.Max(0, nxt.Power - cur.Power) / nxt.Cost;
                                gain = gain * (1 + L.Counter * (CounterFactor(nxt, enemies) - 1) * L.CounterGain);
                                gain = gain * (1 + (_rand.Next() * 2 - 1) * L.Noise);
                                // more barracks → upgrade rather than spread cheap units
                                gain = gain * (1 + Math.Max(0, myCount - 6) * L.UpgradeCrowd);
                                options.Add(new Option { Kind = "upgrade", Info = nxt, Score = gain, Slot = kv.Key, Idx = i });
                            }
                        }
                    }
                }
            }
            // wants a hero but can't pay: save up (higher levels)
            if (heroSave != null && L.Heroes && L.Counter >= 0.8)
            {
                bool cheaperBetter = false;
                foreach (var o in options) if (o.Score > heroSave.Score * L.HeroSaveRatio) cheaperBetter = true;
                if (!cheaperBetter) return;
            }
            // descending; stable for (practically impossible) ties
            var sorted = new List<Option>(options);
            for (int i = 1; i < sorted.Count; i++)
            {
                var x = sorted[i];
                int j = i - 1;
                while (j >= 0 && sorted[j].Score < x.Score) { sorted[j + 1] = sorted[j]; j--; }
                sorted[j + 1] = x;
            }
            foreach (var o in sorted)
            {
                int id = int.Parse(o.Info.Bid);
                if (o.Kind == "upgrade")
                {
                    bt.UpgradeStructure(o.Slot, o.Idx, Pid);
                    Upgraded++;
                    Record("bot_upgrade", o.Slot, id, o.Idx);
                    return;
                }
                int? slot = o.Kind == "hero" ? heroSlot : PickSlot(o.Info, mine);
                if (slot != null)
                {
                    var actor = bt.AddStructureWithID(slot.Value, Pid, id);
                    if (actor != null)
                    {
                        if (o.Kind == "hero") Heroes++; else Built++;
                        Record("bot_" + o.Kind, slot.Value, id);
                        return;
                    }
                }
            }
        }
    }
}
