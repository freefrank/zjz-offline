// Battle set-up and player inputs in the JSON shapes the game already writes:
//   users  = Offline/Oracle.lua dumpUsers / Port.lua (MsgDef.UserData field by field)
//   inputs = Offline/Recorder.lua {t, p, a} (same mapping as Offline/Replay.lua apply and BattleCli Replay.Apply)
using System;
using System.Collections.Generic;
using System.Text.Json;
using BattleManager;
using MsgDef;

namespace BattleNative
{
    public static class Inputs
    {
        static int Int(JsonElement o, string k, int def = 0)
        {
            if (o.ValueKind != JsonValueKind.Object || !o.TryGetProperty(k, out var v)) return def;
            if (v.ValueKind == JsonValueKind.Number) return v.TryGetInt32(out int i) ? i : (int)v.GetDouble();
            if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out int s)) return s;
            if (v.ValueKind == JsonValueKind.True) return 1;
            return def;
        }

        static float Num(JsonElement o, string k) =>
            o.ValueKind == JsonValueKind.Object && o.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetSingle() : 0f;

        static string Str(JsonElement o, string k)
        {
            if (!o.TryGetProperty(k, out var v) || v.ValueKind == JsonValueKind.Null) return null;
            return v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString();
        }

        static void Ints(JsonElement o, string k, List<int> target)
        {
            // cjson writes an empty Lua table as {}: treat anything but an array as empty
            if (o.TryGetProperty(k, out var arr) && arr.ValueKind == JsonValueKind.Array)
                foreach (var x in arr.EnumerateArray())
                    target.Add(x.ValueKind == JsonValueKind.String ? int.Parse(x.GetString()) : x.GetInt32());
        }

        public static List<UserData> Users(JsonElement users)
        {
            var list = new List<UserData>();
            foreach (var u in users.EnumerateArray())
            {
                var d = new UserData();
                d.uid = long.Parse(u.GetProperty("uid").ToString());
                d.order = Int(u, "order");
                d.king_id = Int(u, "king_id");
                Ints(u, "talent_list", d.talent_list);
                Ints(u, "skill_list", d.skill_list);
                Ints(u, "building_list", d.building_list);
                d.is_ai_mode = Int(u, "is_ai_mode");
                d.ai_strategy = Int(u, "ai_strategy");
                d.ai_gold_level = Int(u, "ai_gold_level");
                d.diamond_num = Int(u, "diamond_num");
                d.war_coin_num = Int(u, "war_coin_num");
                d.rune_list = Str(u, "rune_list");
                d.free_card_data = Str(u, "free_card_data");
                list.Add(d);
            }
            return list;
        }

        /// Applies one input. Returns 1 when it went through, 0 when the battle refused it (build without gold),
        /// -2 for an unknown input. Methods that return nothing count as 1.
        public static int Apply(Battle bt, JsonElement inp)
        {
            string t = inp.GetProperty("t").GetString();
            int p = Int(inp, "p");
            var a = inp.TryGetProperty("a", out var aa) && aa.ValueKind == JsonValueKind.Object ? aa : default;
            BattleManager.Vector3 V(JsonElement pos) => pos.ValueKind == JsonValueKind.Object
                ? new BattleManager.Vector3 { X = Num(pos, "x"), Y = Num(pos, "y"), Z = Num(pos, "z") } : default;
            switch (t)
            {
                case "build": case "bot_build": case "bot_hero":
                    return bt.AddStructureWithID(Int(a, "slot"), p, Int(a, "id")) != null ? 1 : 0;
                case "upgrade": case "bot_upgrade":
                    bt.UpgradeStructure(Int(a, "slot"), Int(a, "branch"), p); return 1;
                case "bot_skill":
                    bt.UseSkill(Int(a, "id"), p, default, 0); return 1;
                case "bot_sell":
                    bt.SellBuilding(Int(a, "slot"), p, false); return 1;
                case "bot_card":
                    bt.GetUnitCard(p); return 1;
                case "bot_predict":
                    bt.Prediction(p); return 1;
                case "bot_gold":
                    bt.GetPlayer(p).ChangeMyGold(Int(a, "v"), (eGoldChange)2); return 1;
                case "over":
                    bt.BattleOver(Int(a, "group")); return 1;
                case "msg":
                    int e = Int(a, "e");
                    var pos = a.ValueKind == JsonValueKind.Object && a.TryGetProperty("pos", out var pp) ? pp : default;
                    switch (e)
                    {
                        case 17: bt.GetUnitCard(p); return 1;
                        case 5: bt.Prediction(p); return 1;
                        case 14: bt.UseSkill(Int(a, "id"), p, V(pos), Int(a, "flag")); return 1;
                        case 12:
                            bt.BuySkill(Int(a, "id"), p, pos.ValueKind == JsonValueKind.Object ? Num(pos, "x") : 0f,
                                pos.ValueKind == JsonValueKind.Object ? Num(pos, "y") : 0f);
                            return 1;
                        case 13: bt.UpgradeSkill(Int(a, "id"), p); return 1;
                        case 3: bt.SellBuilding(Int(a, "id"), p, false); return 1;
                        default:
                            return bt is HostBattle hb ? hb.FightMsg(e, p, Int(a, "id"), Int(a, "flag")) : -2;
                    }
                default: return -2;
            }
        }
    }
}
