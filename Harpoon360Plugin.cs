using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Harpoon360.Patches;
using InControl;


namespace Harpoon360
{

    [BepInAutoPlugin(id: "io.github.al3ks1s.harpoon360")]
    [BepInDependency(Silksong.FsmUtil.Plugin.Id)]
    [BepInDependency("io.github.flibber-hk.filteredlogs", BepInDependency.DependencyFlags.SoftDependency)]
    public partial class Harpoon360Plugin : BaseUnityPlugin
    {

        internal static ManualLogSource Log;
        private void Awake()
        {
            FilteredLogs.API.ApplyFilter(Name, BepInEx.Logging.LogLevel.Fatal | BepInEx.Logging.LogLevel.Error);
            Harpoon360Plugin.Log = new ManualLogSource("Harpoon360");

            BepInEx.Logging.Logger.Sources.Add(Log);

            Harmony.CreateAndPatchAll(typeof(HarpoonPatch));

            Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");

        }


        private void Update()
        {
            if (HeroController.instance != null) { 
                GameManager gm = GameManager.instance;
                InputHandler ih = gm.GetComponent<InputHandler>();

                PlayerTwoAxisAction result = null;
                if (gm != null)
                { 
                    if (((ih != null) ? ih.inputActions : null) != null)
                    {
                        result = ih.inputActions.MoveVector;
                        if (result.Vector.magnitude > 0.01f) { 
                            //Log.LogInfo($"InputHandler: Angle:{result.Angle}, Vector: {result.Vector}, Magnitude:{result.Vector.magnitude}, Normalized:{result.Vector.normalized}");
                        }
                    }
                }
            }  
        }
    }
}
