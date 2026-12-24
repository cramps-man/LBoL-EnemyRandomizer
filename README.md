## Requires the Jadebox "Enemy Randomizer" to be enabled

## Replaces normal and elite battle enemies with random enemies, based on act and weight value

Each enemy in the game is given a weight value based on difficulty.  
The total weight of all enemies for this battle can not go over the maximum, based on the current act section. The maximum increases as you progress the run, allowing higher weight enemies and/or more enemies to spawn.  
There are 4 different max weights per act, 1 for each third of an act, and the elite node which has the highest max in each act.  
If there are any enemy behavioural issues, feel free to comment.  

## Custom rules for invalid encounters

 - Support type units can not spawn solo
 - Can not be more than 1 summoner type unit
 - Gloomy kappa can not spawn without a drone or nitori
 - Can not match an enemy formation seen for the current run
 - Can not match any enemy type from the previous encounter
 - Special rule for Fox to prevent unbalanced encounters

## Changes to vanilla game

 - Enemies that gain Firepower now gain Delayed Firepower, to prevent hidden damage mid enemy turn
 - Power gain is overridden and now scales based on the enemy's weight and the act weight. Overall power gain is probably a bit higher than vanilla

## Optional Configs

Act Weight Multiplier  
Multiplier for act weight. Always at least x1.0. For moderate difficulty increases try x1.25 or x1.5. x2.0 is a significant increase. Anything above that is reaching ridiculous territory.  

Miracle Mode  
Miracle Mode grants enemies a chance for random buffs on combat start (default 35%). The buffs modify the enemies weight by the strength of the buff.  