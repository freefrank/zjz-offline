// The battle the game drives through the library. A Battle subclass only to reach protected state: it overrides
// nothing, so the simulation is the BattleCore one.
//
// FightMsg ports the AI-mode branch of the client's BattleField.SendFightMsg (RVA 0x2386490,
// data/re/decomp_client/BattleField.c): in the original local battle the client applies these messages itself,
// partly through Battle methods (3/5/12/13/14/17, see Inputs.Apply) and partly inline (the cases below).
// Message numbers: Data/BattleData.lua sendMsgEvent. Cases missing from the original switch do nothing.
using System.Collections.Generic;
using System.Reflection;
using BattleManager;
using MsgDef;

namespace BattleNative
{
    public class HostBattle : Battle
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        static readonly FieldInfo AttackTarget = typeof(AttackComponent).GetField("_target", F);
        static readonly FieldInfo ComponentActor = typeof(ActorComponent).GetField("_actor", F);

        static SyncEvent Ev(int type, int id, int iArg1)
        {
            var e = new SyncEvent();
            e.eventType = type;
            e.id = id;
            e.iArg1 = iArg1;
            return e;
        }

        Player PlayerOf(int pid) => _allPlayers != null && _allPlayers.TryGetValue(pid, out var p) ? p : null;

        /// Returns 1 when handled (including the original's no-ops), -2 for messages only 2v2 sends.
        public int FightMsg(int e, int playerID, int id, int flag)
        {
            switch (e)
            {
                case 18:   // SendEmot
                    _battleSyncSystem.GetBattleEvents().events.Add(Ev(59, playerID, id));
                    return 1;
                case 21:   // SetFocusActor: the original only looks the actor up
                    _allActors?.TryGetValue(id, out _);
                    return 1;
                case 24:   // ChangeGodAttackType
                {
                    _battleSyncSystem.PushBattleEvent(Ev(67, playerID, id));
                    Actor god = (playerID & 1) == 0 ? _leftGOW : _rightGOW;
                    god.GetComponent<AttriComponent>(ComponentType.AttriComponent).Set((AttriType)0x47, (float)id);
                    var attack = god.GetComponent<AttackComponent>(ComponentType.AttackComponent);
                    Actor t = attack.CanSenseTarget(null);
                    if (t != null && attack.IsInAttackRange(t))
                    {
                        if (!t.Dead) t.OnActorBecomeFocusEvent((Actor)ComponentActor.GetValue(attack));
                        AttackTarget.SetValue(attack, t);
                    }
                    return 1;
                }
                case 26:   // SendChat2v2
                    _battleSyncSystem.GetBattleEvents().events.Add(Ev(74, playerID, id));
                    return 1;
                case 27:   // CancelAIReplace
                {
                    var p = PlayerOf(playerID);
                    if (p == null) return 1;
                    p.AIReplace = false;
                    p.RefreshIdleFlag();
                    int mate = (p.ID + 2) % 4;
                    if (PlayerOf(mate) != null) _battleSyncSystem.PushBattleEvent(Ev(25, mate, 23));
                    return 1;
                }
                case 28:   // FinishiChooseRune
                {
                    if (flag == 1) return 1;
                    var p = PlayerOf(playerID);
                    if (p == null || !p.CheckCanChangeRune()) return 1;
                    var pages = p.PlayerRunePages;
                    string key = id.ToString();
                    if (pages == null || !pages.ContainsKey(key)) return 1;
                    p.ChangeNewRunePage(pages[key]);
                    p.CurChooseRunePage = id;
                    _battleSyncSystem.PushBattleEvent(Ev(84, playerID, id));
                    return 1;
                }
                case 22: case 23: case 25:   // 2v2 surrender / refuse / help refresh: not ported
                    return -2;
                default:
                    return 1;
            }
        }
    }
}
