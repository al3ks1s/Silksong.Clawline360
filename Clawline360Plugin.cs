using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Clawline360.Patches;


namespace Clawline360
{

    [BepInAutoPlugin(id: "io.github.al3ks1s.clawline360")]
    [BepInDependency(Silksong.FsmUtil.Plugin.Id)]
    [BepInDependency("io.github.flibber-hk.filteredlogs", BepInDependency.DependencyFlags.SoftDependency)]
    public partial class Clawnline360Plugin : BaseUnityPlugin
    {

        internal static ManualLogSource Log;
        private void Awake()
        {
            FilteredLogs.API.ApplyFilter(Name, BepInEx.Logging.LogLevel.Fatal | BepInEx.Logging.LogLevel.Error);
            Clawnline360Plugin.Log = new ManualLogSource("Harpoon360");

            BepInEx.Logging.Logger.Sources.Add(Log);

            Harmony.CreateAndPatchAll(typeof(ClawlinePatch));

            Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");

        }
    }
}
