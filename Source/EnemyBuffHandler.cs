using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoLEntitySideloader.CustomHandlers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EnemyRandomizer
{
    internal class EnemyBuffHandler
    {
        internal static List<(int enemyRootIndex, BuffInfo buffInfo)> randomEnemyBuffs = new List<(int, BuffInfo)> ();

        public static void RegisterHandlers()
        {
            CHandlerManager.RegisterBattleEventHandler(b => b.Player.TurnStarted, (args) =>
            {
                if (!args.Unit.Battle.GameRun.HasJadeBox<EnemyRandomizerJadebox>())//also check random buff mode enabled, or not? itll be set elsewhere anyway
                {
                    BepinexPlugin.log.LogInfo("Miracle Mode not enabled");
                    return;
                }

                foreach (var buffToApply in randomEnemyBuffs)
                {
                    EnemyUnit target = args.Unit.Battle.EnemyGroup.Alives.Where(e => e.RootIndex == buffToApply.enemyRootIndex).FirstOrDefault();
                    if (target == null)
                        continue;
                    args.Unit.Battle.React(new Reactor(new ApplyStatusEffectAction(buffToApply.buffInfo.SeType, target, buffToApply.buffInfo.Level, buffToApply.buffInfo.Duration, buffToApply.buffInfo.Count)), null, ActionCause.BattleStart);
                }
                randomEnemyBuffs.Clear();
            }, priority: GameEventPriority.Lowest);
        }

        internal struct BuffInfo
        {
            public Type SeType;
            public int? Level; 
            public int? Duration;
            public int? Count;

            public BuffInfo(Type seType, int? level, int? duration, int? count)
            {
                SeType = seType;
                Level = level;
                Duration = duration;
                Count = count;
            }
        }

        internal static List<(BuffInfo buff, int flatWeight, float percentWeight)> buffList = new List<(BuffInfo, int, float)>()
        {
            (new BuffInfo(typeof(Firepower), 1, null, null), 5, .1f),
            (new BuffInfo(typeof(Firepower), 2, null, null), 10, .1f),
            (new BuffInfo(typeof(Firepower), 3, null, null), 15, .1f),
            (new BuffInfo(typeof(Spirit), 3, null, null), 15, .1f),
            (new BuffInfo(typeof(NextTurnGainBlock), 10, null, null), 5, 0),
            //maphp increase, or just barrier gain
            //if enemy alive, spawn another unit
            //revenge, if other enemy dies, this unit gains stuff like fp or block
            //on card draw, gain tempfp or block?
        };
    }
}
