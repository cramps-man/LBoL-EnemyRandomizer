using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using LBoLEntitySideloader;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.PersistentValues;
using LBoLEntitySideloader.Resource;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


namespace EnemyRandomizer
{
    [BepInPlugin(global::EnemyRandomizer.PInfo.GUID, global::EnemyRandomizer.PInfo.Name, global::EnemyRandomizer.PInfo.version)]
    [BepInDependency(LBoLEntitySideloader.PluginInfo.GUID, BepInDependency.DependencyFlags.HardDependency)]
    [BepInProcess("LBoL.exe")]
    public class BepinexPlugin : BaseUnityPlugin
    {

        private static readonly Harmony harmony = global::EnemyRandomizer.PInfo.harmony;

        internal static BepInEx.Logging.ManualLogSource log;

        internal static TemplateSequenceTable sequenceTable = new TemplateSequenceTable();

        internal static IResourceSource embeddedSource = new EmbeddedSource(Assembly.GetExecutingAssembly());
        internal static DirectorySource directorySource = new DirectorySource(global::EnemyRandomizer.PInfo.GUID, "");

        internal static BatchLocalization jadeboxLoc = new BatchLocalization(directorySource, typeof(JadeBoxTemplate), "jadebox");
        internal static BatchLocalization StatusEffectsBatchLoc = new BatchLocalization(directorySource, typeof(StatusEffectTemplate), "statusEffect");
        internal static string CUSTOM_EIGHT_FORMATION = "8custom";

        internal static CustomGameRunSaveData previousEncounterSaveData = new PreviousEncounterSaveData();

        public static ConfigEntry<double> actWeightMultiplier;
        public static ConfigEntry<bool> enemyBuffModeEnabled;
        public static ConfigEntry<int> enemyBuffChance;
        private void Awake()
        {
            log = Logger;
            actWeightMultiplier = Config.Bind("RandomizerOptions", "ActWeightMultiplier", 1.0, "Multiplier for act weight. Always above x1.0. For moderate difficulty increases try x1.25 or x1.5. x2.0 is probably a significant increase. Anything above that is reaching ridiculous territory. ");
            enemyBuffModeEnabled = Config.Bind("Miracle Mode", "Enabled", false, "Miracle Mode grants enemies a chance for random buffs on combat start. The buffs modify the enemies weight by the strength of the buff. ");
            enemyBuffChance = Config.Bind("Miracle Mode", "Buff chance", 35, "A number between 1 and 100, the percentage chance an enemy will gain a buff at combat start. ");

            // very important. Without this the entry point MonoBehaviour gets destroyed
            DontDestroyOnLoad(gameObject);
            gameObject.hideFlags = HideFlags.HideAndDontSave;

            EntityManager.RegisterSelf();

            EnemyBuffHandler.RegisterHandlers();

            previousEncounterSaveData.RegisterSelf(PInfo.GUID);

            harmony.PatchAll();

            EnemyGroupTemplate.AddFormation(CUSTOM_EIGHT_FORMATION, new Dictionary<int, Vector2>()
            {
                {0, new Vector2(-1,2) },
                {1, new Vector2(-1,-1) },
                {2, new Vector2(0.5f,0.5f) },
                {3, new Vector2(2,2) },
                {4, new Vector2(2,-1) },
                {5, new Vector2(3.5f,0.5f) },
                {6, new Vector2(5,2) },
                {7, new Vector2(5,-1) },
            });
        }

        private void OnDestroy()
        {
            if (harmony != null)
                harmony.UnpatchSelf();
        }
    }
}
