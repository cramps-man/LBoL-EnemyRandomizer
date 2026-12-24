using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Cirno;
using LBoL.EntityLib.StatusEffects.Enemy;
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
                if (!args.Unit.Battle.GameRun.HasJadeBox<EnemyRandomizerJadebox>())
                {
                    BepinexPlugin.log.LogInfo("Miracle Mode not enabled");
                    return;
                }

                foreach (var buffToApply in randomEnemyBuffs) //buffs clear after 1st turn, so no need to check that stuff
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
            //GENERAL BUFFS
            (new BuffInfo(typeof(Firepower), 2, null, null), 5, .1f),
            (new BuffInfo(typeof(Firepower), 3, null, null), 10, .1f),
            //(new BuffInfo(typeof(Spirit), 3, null, null), 15, .1f),//spirit is pretty useless id say, applying sp down next turn is more interesting
            (new BuffInfo(typeof(NextTurnGainBlock), 15, null, null), 5, 0),
            (new BuffInfo(typeof(NextTurnGainBlock), 35, null, null), 10, 0),
            (new BuffInfo(typeof(NextTurnGainShield), 10, null, null), 5, 0),
            (new BuffInfo(typeof(NextTurnGainShield), 25, null, null), 10, 0),
            (new BuffInfo(typeof(Amulet), 1, null, null), 5, .1f),
            (new BuffInfo(typeof(Amulet), 2, null, null), 10, .2f),
            (new BuffInfo(typeof(TempElectric), 3, null, null), 5, 0),
            (new BuffInfo(typeof(TempElectric), 5, null, null), 10, 0),
            (new BuffInfo(typeof(Electric), 2, null, null), 10, .2f), //static charge
            (new BuffInfo(typeof(Electric), 3, null, null), 10, .4f),
            (new BuffInfo(typeof(TempFirepower), 4, null, null), 5, 0), //divine favor, cant use since it isnt removed for enemies lol
            (new BuffInfo(typeof(TempFirepower), 7, null, null), 10, 0), //make this temp fp
            (new BuffInfo(typeof(Reflect), 7, null, null), 10, 0),
            (new BuffInfo(typeof(Reflect), 15, null, null), 15, 0),
            (new BuffInfo(typeof(Invincible), null, 1, null), 10, .2f), //flawless
            (new BuffInfo(typeof(Invincible), null, 2, null), 15, .3f),
            (new BuffInfo(typeof(EnemyVulnerable), 1, null, null), 30, .1f),
            (new BuffInfo(typeof(EnemyVulnerable), 2, null, null), 50, .1f),
            (new BuffInfo(typeof(EnemyLockedOn), 2, null, null), 20, .1f),
            (new BuffInfo(typeof(EnemyLockedOn), 4, null, null), 40, .1f),

            //EXISTING ENEMIES
            (new BuffInfo(typeof(MaoyuBlock), 10, null, null), 10, 0), //fluffy
            (new BuffInfo(typeof(MaoyuBlock), 15, null, null), 15, 0),
            (new BuffInfo(typeof(Graze), 2, null, null), 10, .1f),
            (new BuffInfo(typeof(Graze), 3, null, null), 15, .1f),
            (new BuffInfo(typeof(Vampire), null, null, null), 20, .5f),
            (new BuffInfo(typeof(DeathPoison), 2, null, null), 10, 0),
            (new BuffInfo(typeof(DeathPoison), 3, null, null), 20, 0),
            (new BuffInfo(typeof(DeathVulnerable), 1, null, null), 15, 0),
            (new BuffInfo(typeof(DeathVulnerable), 2, null, null), 25, 0),
            (new BuffInfo(typeof(AbsorbPower), 1, null, null), 15, .2f), //red orb, blue orb useless
            (new BuffInfo(typeof(AbsorbPower), 2, null, null), 15, .4f),
            //fraud rabbit money steal? might be useless, since other enemies wont run. checked code and se is useless on its own, needs rabbit
            (new BuffInfo(typeof(DeathExplodeNotCount), 10, null, null), 15, 0), //spirit explode
            (new BuffInfo(typeof(DeathExplodeNotCount), 20, null, null), 25, 0),
            (new BuffInfo(typeof(Lunatic), null, null, null), -20, -.2f),
            (new BuffInfo(typeof(WindGirl), 1, null, null), 15, .2f), //wind god girl
            (new BuffInfo(typeof(WindGirl), 2, null, null), 25, .6f),
            (new BuffInfo(typeof(Appliance), null, null, null), 15, .4f), //household appliance
            (new BuffInfo(typeof(RockHard), 2, null, null), 15, .2f), //rockhard stone
            (new BuffInfo(typeof(RockHard), 4, null, null), 20, .4f),
            (new BuffInfo(typeof(ShenlingGold), 5, null, null), -10, 0), //heal and gold
            (new BuffInfo(typeof(ShenlingGold), 10, null, null), -20, 0),
            (new BuffInfo(typeof(LouguanJianSe), 1, null, null), 20, .5f), //roukanken
            (new BuffInfo(typeof(FastAttack), 5, null, null), 20, .2f), //fast attack
            (new BuffInfo(typeof(FastAttack), 10, null, null), 25, .4f),
            (new BuffInfo(typeof(PowerByDefense), 1, null, null), 20, .2f), //gain fp on defence
            (new BuffInfo(typeof(PowerByDefense), 2, null, null), 30, .5f),
            (new BuffInfo(typeof(EnemyTuanzi), 2, null, null), 10, .1f), //dango healing might be fine honestly
            (new BuffInfo(typeof(EnemyTuanzi), 4, null, null), 30, .2f),
            (new BuffInfo(typeof(SuwakoHex), 1, null, null), 30, .3f), //frog
            (new BuffInfo(typeof(FirepowerIsJustice), null, null, null), 10, .3f), //might makes right
            //(new BuffInfo(typeof(PrivateSquare), 2, null, null), 10, 0), //sakuya cardplay thing, might be hardcoded, needs limit
            (new BuffInfo(typeof(FrostArmor), 5, null, null), 10, .1f), //frost armor
            (new BuffInfo(typeof(FrostArmor), 7, null, null), 20, .2f),
            (new BuffInfo(typeof(FlatPeach), 2, null, null), 20, .2f), //heal each hit? probs op at higher numbers
            (new BuffInfo(typeof(FlatPeach), 3, null, null), 20, .4f),
            //fate was probs hardcoded? yeah, probs easier to make a custom apply fox thing, but probs too unbalanced anyway, leave it to fox
            (new BuffInfo(typeof(Curiosity), 1, null, null), 10, .1f), //fp on ability
            (new BuffInfo(typeof(Curiosity), 2, null, null), 15, .2f),
            (new BuffInfo(typeof(JunkoPurify), 1, null, null), 30, .7f), //junko colorless lol
            //i wonder if seija buffs are hardcoded
            //accuracy module from rabbits, may be hardcoded? yeah only works for rabbits
            (new BuffInfo(typeof(DroneBlock), 7, null, null), 20, .2f), //terminator block
            (new BuffInfo(typeof(DroneBlock), 15, null, null), 40, .5f),
            (new BuffInfo(typeof(EnemyLarva), 1, null, null), 20, .5f), //enemy larva, might be annoying cos guarenteed poison dmg
            (new BuffInfo(typeof(EnemyMaid), 4, null, null), 20, .2f), //enemy maid, 6 extra dmg
            (new BuffInfo(typeof(EnemyMaid), 7, null, null), 30, .4f),
            (new BuffInfo(typeof(LightingModule), 1, null, null), 20, .2f), //lighting module, glam starlight to draw
            //maybe seija dmg limit, need to add limit param annoyingly
            //add optical camo
            
            //unused catchgoblin se

            //CUSTOM BUFFS
            //maphp increase, or just barrier gain, could just make this next turn gain barrier
              //make this percentage of enemy hp
            //if enemy alive, spawn another unit
            //revenge, if other enemy dies, this unit gains stuff like fp or block
            //on card draw, gain tempfp or block?
            //next turn, apply drowning to you
            //apply cant draw next turn
            //next turn apply fp down/sp down
            //next turn apply fragil/weak
            //(new BuffInfo(typeof(LoveGirlDamageReduce), 1, null, null), 20, .2f), //lovesick dmg reduction? maybe up to 1-2 points?
            //(new BuffInfo(typeof(LoveGirlDamageReduce), 2, null, null), 20, .5f), //replace this with a new buff that grants lovesick next turn and adds loveletter to draw
        };
    }
}
