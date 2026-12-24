using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Cirno;
using LBoL.EntityLib.StatusEffects.Enemy;
using LBoL.EntityLib.StatusEffects.Koishi;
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
                    //BepinexPlugin.log.LogInfo("Miracle Mode not enabled");
                    return;
                }

                foreach (var buffToApply in randomEnemyBuffs) //buffs clear after 1st turn, so no need to check that stuff
                {
                    EnemyUnit target = args.Unit.Battle.EnemyGroup.Alives.Where(e => e.RootIndex == buffToApply.enemyRootIndex).FirstOrDefault();
                    if (target == null)
                        continue;
                    args.Unit.Battle.React(new Reactor(new ApplyStatusEffectAction(buffToApply.buffInfo.SeType, target, buffToApply.buffInfo.Level, buffToApply.buffInfo.Duration, buffToApply.buffInfo.Count, buffToApply.buffInfo.Limit)), null, ActionCause.BattleStart);
                    //args.Unit.Battle.React(new Reactor(new ApplyStatusEffectAction(typeof(Firepower), target, 2)), null, ActionCause.BattleStart);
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
            public int? Limit;

            public BuffInfo(Type seType, int? level = null, int? duration = null, int? count = null, int? limit = null)
            {
                SeType = seType;
                Level = level;
                Duration = duration;
                Count = count;
                Limit = limit;
            }
        }

        internal static List<(BuffInfo buff, int flatWeight, float percentWeight)> buffList = new List<(BuffInfo, int, float)>()
        {
            //GENERAL BUFFS
            (new BuffInfo(typeof(Firepower), 2), 5, .1f),
            (new BuffInfo(typeof(Firepower), 3), 10, .15f),
            (new BuffInfo(typeof(Firepower), 5), 15, .3f),
            (new BuffInfo(typeof(TempFirepower), 4), 10, 0), //divine favor, cant use since it isnt removed for enemies lol
            (new BuffInfo(typeof(TempFirepower), 7), 25, .1f), //make this temp fp
            (new BuffInfo(typeof(TempFirepower), 10), 40, .2f),
            //(new BuffInfo(typeof(Spirit), 3), 15, .1f),//spirit is pretty useless id say, applying sp down next turn is more interesting
            (new BuffInfo(typeof(NextTurnGainBlock), 10), 5, 0),
            (new BuffInfo(typeof(NextTurnGainBlock), 30), 10, 0),
            //(new BuffInfo(typeof(NextTurnGainShield), 10), 10, 0), //doesnt have an icon, maybe remove?
            //(new BuffInfo(typeof(NextTurnGainShield), 25), 20, 0),
            (new BuffInfo(typeof(Amulet), 1), 5, .1f),
            (new BuffInfo(typeof(Amulet), 2), 10, .2f),
            (new BuffInfo(typeof(TempElectric), 3), 5, 0),
            (new BuffInfo(typeof(TempElectric), 5), 10, 0),
            (new BuffInfo(typeof(Electric), 2), 10, .2f), //static charge
            (new BuffInfo(typeof(Electric), 3), 20, .4f),
            (new BuffInfo(typeof(Electric), 5), 30, .9f),
            (new BuffInfo(typeof(Reflect), 7), 15, 0),
            (new BuffInfo(typeof(Reflect), 15), 30, 0),
            (new BuffInfo(typeof(Invincible), duration: 1), 10, .2f), //flawless
            //(new BuffInfo(typeof(Invincible), duration: 2), 15, .3f), //is 2 turns too uninteractive? atleast for single enemy fights
            (new BuffInfo(typeof(EnemyVulnerable), 1), 30, .1f),
            (new BuffInfo(typeof(EnemyVulnerable), 2), 50, .1f),
            (new BuffInfo(typeof(EnemyLockedOn), 2), 20, .1f),
            (new BuffInfo(typeof(EnemyLockedOn), 4), 50, .1f),

            //EXISTING ENEMIES
            (new BuffInfo(typeof(MaoyuBlock), 5), 5, 0), //fluffy
            (new BuffInfo(typeof(MaoyuBlock), 10), 5, 0),
            (new BuffInfo(typeof(Graze), 1), 5, 0),
            (new BuffInfo(typeof(Graze), 2), 10, .1f),
            (new BuffInfo(typeof(Graze), 3), 15, .15f),
            (new BuffInfo(typeof(Vampire)), 10, .5f),
            (new BuffInfo(typeof(DeathPoison), 2), 15, 0),
            (new BuffInfo(typeof(DeathPoison), 3), 30, 0),
            (new BuffInfo(typeof(DeathVulnerable), 1), 15, 0),
            (new BuffInfo(typeof(DeathVulnerable), 2), 25, 0),
            (new BuffInfo(typeof(AbsorbPower), 1), 15, .2f), //red orb, blue orb useless
            (new BuffInfo(typeof(AbsorbPower), 2), 20, .6f),
            (new BuffInfo(typeof(AbsorbPower), 3), 30, .9f),
            //fraud rabbit money steal? might be useless, since other enemies wont run. checked code and se is useless on its own, needs rabbit
            (new BuffInfo(typeof(DeathExplodeNotCount), 5), 5, 0), //spirit explode
            (new BuffInfo(typeof(DeathExplodeNotCount), 10), 10, 0),
            (new BuffInfo(typeof(DeathExplodeNotCount), 15), 20, 0),
            (new BuffInfo(typeof(Lunatic)), -20, -.2f),
            (new BuffInfo(typeof(WindGirl), 1), 25, .2f), //wind god girl
            (new BuffInfo(typeof(WindGirl), 2), 40, .7f),
            (new BuffInfo(typeof(Appliance)), 5, .5f), //household appliance
            (new BuffInfo(typeof(RockHard), 2), 10, .2f), //rockhard stone
            (new BuffInfo(typeof(RockHard), 4), 15, .5f),
            (new BuffInfo(typeof(ShenlingGold), 10), -10, 0), //heal and gold
            (new BuffInfo(typeof(ShenlingGold), 20), -20, 0),
            (new BuffInfo(typeof(ShenlingGold), 30), -25, .15f),
            (new BuffInfo(typeof(ShenlingHp), 2), -10, .1f),
            (new BuffInfo(typeof(ShenlingHp), 3), -20, .15f),
            (new BuffInfo(typeof(ShenlingHp), 5), -30, .2f),
            (new BuffInfo(typeof(LouguanJianSe), 1), 10, .6f), //roukanken
            (new BuffInfo(typeof(FastAttack), 5), 20, .2f), //fast attack
            (new BuffInfo(typeof(FastAttack), 10), 30, .7f),
            (new BuffInfo(typeof(PowerByDefense), 1), 10, .2f), //gain fp on defence
            (new BuffInfo(typeof(PowerByDefense), 2), 20, .8f),
            (new BuffInfo(typeof(EnemyTuanzi), 2), 5, .1f), //dango healing might be fine honestly
            (new BuffInfo(typeof(EnemyTuanzi), 4), 10, .4f),
            (new BuffInfo(typeof(EnemyTuanzi), 6), 20, .7f),
            (new BuffInfo(typeof(SuwakoHex), 1), 15, .4f), //frog
            (new BuffInfo(typeof(FirepowerIsJustice)), 10, .3f), //might makes right
            (new BuffInfo(typeof(PrivateSquare), 3, limit: 5), 10, .3f), //sakuya cardplay thing
            (new BuffInfo(typeof(PrivateSquare), 7, limit: 8), 20, .4f),
            (new BuffInfo(typeof(PrivateSquare), 25, limit: 20), 10, .6f),
            (new BuffInfo(typeof(FrostArmor), 5), 10, .1f), //frost armor
            (new BuffInfo(typeof(FrostArmor), 7), 15, .3f),
            (new BuffInfo(typeof(FlatPeach), 2), 10, .2f), //heal each hit? probs op at higher numbers
            (new BuffInfo(typeof(FlatPeach), 3), 20, .4f),
            //fate was probs hardcoded? yeah, probs easier to make a custom apply fox thing, but probs too unbalanced anyway, leave it to fox
            (new BuffInfo(typeof(Curiosity), 1), 10, .1f), //fp on ability
            (new BuffInfo(typeof(Curiosity), 2), 15, .3f),
            (new BuffInfo(typeof(JunkoPurify), 1), 10, .8f), //junko colorless lol
            //i wonder if seija buffs are hardcoded, eh not gonna try, they probs are
            //accuracy module from rabbits, may be hardcoded? yeah only works for rabbits
            (new BuffInfo(typeof(DroneBlock), 5), 15, .2f), //terminator block
            (new BuffInfo(typeof(DroneBlock), 10), 30, .6f),
            (new BuffInfo(typeof(EnemyLarva), 1), 20, .75f), //enemy larva, might be annoying cos guarenteed poison dmg
            (new BuffInfo(typeof(EnemyMaid), 4), 10, .2f), //enemy maid, 6 extra dmg
            (new BuffInfo(typeof(EnemyMaid), 7), 25, .4f),
            (new BuffInfo(typeof(LightingModule), 1), 10, .3f), //lighting module, glam starlight to draw
            (new BuffInfo(typeof(PurifyModule), 1), 10, .3f), //purify module, getting hit purify next turn
            (new BuffInfo(typeof(LimitedDamage), limit: 20), 10, .2f), //seija dmg limit
            (new BuffInfo(typeof(LimitedDamage), limit: 35), 10, .2f),
            (new BuffInfo(typeof(LimitedDamage), limit: 50), 10, .2f),
            (new BuffInfo(typeof(GuangxueMicai), duration: 1), 10, .1f), //optical camo
            (new BuffInfo(typeof(GuangxueMicai), duration: 2), 20, .3f),
            (new BuffInfo(typeof(CloseEyeSe), 2), 10, .1f), //hide enemy intentions, should work on enemy instead of player
            (new BuffInfo(typeof(CloseEyeSe), 3), 10, .2f), //could make a custom buff to make this apply during enemy turn and make it look better, but oh well
            
            //unused catchgoblin se, maybe not lol

            //CUSTOM BUFFS
            //maphp increase, or just barrier gain, could just make this next turn gain barrier
              //make this percentage of enemy hp
            //if enemy alive, spawn another unit
            //revenge, if other enemy dies, this unit gains stuff like fp or block
            //on card draw, gain tempfp or block?
            //next turn, apply drowning to you
            //apply cant draw next turn
            //next turn apply fp down/sp down, also temp versions with bigger nums?
            //next turn apply fragil/weak
            //(new BuffInfo(typeof(LoveGirlDamageReduce), 1), 20, .2f), //lovesick dmg reduction? maybe up to 1-2 points?
            //(new BuffInfo(typeof(LoveGirlDamageReduce), 2), 20, .5f), //replace this with a new buff that grants lovesick next turn and adds loveletter to draw
            //player gains 1 colorless, enemy gains fp when colorless used
            //player loses money/power each turn, an upside too? gain mana?
            //every X cards drawn, apply cant draw to player
            //gain block/barrier every card drawn
            //something with time limit? every X cards played?
            //something with sealed, every X times this enemy takes dmg?
            //something that applies purify next turn
            //maybe somethign with poison or law of mortality, need to be careful since it's basically guarenteed dmg
            //maybe mana freeze can be used?
            //first card played each turn is exiled
            //revenge exile, when dies, exile whole hand
        };
    }
}
