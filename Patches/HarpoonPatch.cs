
using HarmonyLib;
using Harpoon360.Actions;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using Silksong.FsmUtil;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Harpoon360.Patches
{
    internal class HarpoonPatch
    {

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayMakerFSM), "Start")]
        private static void PatchHarpoon(PlayMakerFSM __instance)
        {
            if (__instance.FsmName == "Harpoon Dash")
            {

                Harpoon360Plugin.Log.LogInfo("Listening to harpoon dash");

                var go = new GameObject("Harpoon360");
                go.transform.parent = HeroController.instance.gameObject.transform;
                go.transform.SetLocalPositionX(0);
                go.transform.SetLocalPositionY(0);
                go.transform.SetLocalPositionZ(0);
                go.AddComponent<BoxCollider2D>().CopyFrom(HeroController.instance.gameObject.GetComponent<BoxCollider2D>());

                FsmOwnerDefault gofsm = new FsmOwnerDefault { GameObject = go, OwnerOption = OwnerDefaultOption.SpecifyGameObject };
                                
                FsmFloat inputAngle =  __instance.AddFloatVariable("InputAngle");
                FsmFloat inputRectifiedAngle = __instance.AddFloatVariable("RectifiedAngle");
                FsmVector2 inputVector = __instance.AddVector2Variable("InputVector");
                FsmGameObject harpoonChild = __instance.AddGameObjectVariable("2ndCollider").Value = go;

                __instance.AddAction("Take Control", new GetHeroDirectionInput
                {
                    angle = inputAngle,
                    rectifiedAngle = inputRectifiedAngle,
                    directions = inputVector,
                    everyFrame = false
                });
                __instance.InsertAction("Kick Up?", new ActivateGameObject
                {
                    gameObject = gofsm,
                    activate = true,
                    recursive = false,
                }, 0);         // ProxyCollider
                __instance.InsertAction("Kick Up?", new SetCollider
                {
                    gameObject = new FsmOwnerDefault(),
                    active = false
                }, 1);                // ProxyCollider
                __instance.InsertAction("Kick Up?", new SetHeroControllerCollider
                {
                    gameObject = gofsm
                }, 2);  // ProxyCollider

                // Left Side -----------------------------------
                __instance.DisableAction("Ring Check L", 15);
                __instance.AddAction("Ring Check L", new Harpoon360Raycheck
                {
                    Hero = new FsmOwnerDefault(),
                    Direction = inputVector,
                    StoreHitObject = __instance.GetGameObjectVariable("Casted Object"),
                    StoreHitPoint = __instance.GetVector2Variable("Collision Point"),
                    NoHitEvent = FsmEvent.GetFsmEvent("FINISHED"),
                    TerrainEvent = FsmEvent.GetFsmEvent("HIT WALL"),
                    EnemyEvent = FsmEvent.GetFsmEvent("HIT ENEMY"),
                    RingEvent = FsmEvent.GetFsmEvent("RING"),
                    BouncePodEvent = FsmEvent.GetFsmEvent("BOUNCE POD"),
                    TinkEvent = FsmEvent.GetFsmEvent("HIT TINK"),
                });
                __instance.GetAction<SetDamageEnemyDirection>("Ring Check L", 11).damageDirection = inputRectifiedAngle;
                __instance.GetAction<SetDamageEnemyDirection>("Ring Check L", 12).damageDirection = inputRectifiedAngle;
                __instance.GetAction<SetFloatValue>("Ring Check L", 13).floatValue = inputRectifiedAngle;
                __instance.InsertAction("Ring Check L", new SetRotation
                {
                    gameObject = new FsmOwnerDefault(),
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = inputRectifiedAngle,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    quaternion = new FsmQuaternion { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0);
                __instance.InsertAction("Ring Check L", new Rotate
                {
                    gameObject = new FsmOwnerDefault(),
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 180,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 1);
                __instance.InsertAction("Ring Check L", new SetRotation
                {
                    gameObject = gofsm,
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = inputAngle,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    quaternion = new FsmQuaternion { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0); // ProxyCollider
                __instance.InsertAction("Ring Check L", new Rotate
                {
                    gameObject = gofsm,
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 90,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 1);      // ProxyCollider

                __instance.GetAction<Translate>("Air Needle L", 2).space = UnityEngine.Space.Self;
                __instance.GetAction<GetVector2XY>("Wall Needle L", 1).storeY = __instance.GetFloatVariable("Needle Y");
                __instance.GetAction<SetPosition>("Wall Needle L", 2).y = __instance.GetFloatVariable("Needle Y");
                __instance.GetAction<SetPosition>("Enemy Needle L", 3).y = __instance.GetFloatVariable("Needle Y");
                __instance.GetAction<SetDamageEnemyDirection>("Tink Needle L", 1).damageDirection = inputRectifiedAngle;
                

                // Right Side -----------------------------------
                __instance.DisableAction("Ring Check R", 15);
                __instance.AddAction("Ring Check R", new Harpoon360Raycheck
                {
                    Hero = new FsmOwnerDefault(),
                    Direction = inputVector,
                    StoreHitObject = __instance.GetGameObjectVariable("Casted Object"),
                    StoreHitPoint = __instance.GetVector2Variable("Collision Point"),
                    NoHitEvent = FsmEvent.GetFsmEvent("FINISHED"),
                    TerrainEvent = FsmEvent.GetFsmEvent("HIT WALL"),
                    EnemyEvent = FsmEvent.GetFsmEvent("HIT ENEMY"),
                    RingEvent = FsmEvent.GetFsmEvent("RING"),
                    BouncePodEvent = FsmEvent.GetFsmEvent("BOUNCE POD"),
                    TinkEvent = FsmEvent.GetFsmEvent("HIT TINK"),
                });
                __instance.GetAction<SetDamageEnemyDirection>("Ring Check R", 11).damageDirection = inputRectifiedAngle;
                __instance.GetAction<SetDamageEnemyDirection>("Ring Check R", 12).damageDirection = inputRectifiedAngle;
                __instance.GetAction<SetFloatValue>("Ring Check R", 13).floatValue = inputRectifiedAngle;
                __instance.InsertAction("Ring Check R", new SetRotation
                {
                    gameObject = new FsmOwnerDefault(),
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = inputRectifiedAngle,
                    vector = new FsmVector3 { UseVariable = true, name = ""},
                    quaternion = new FsmQuaternion { UseVariable = true, name = ""},
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0);
                __instance.InsertAction("Ring Check R", new Rotate
                {
                    gameObject = new FsmOwnerDefault(),
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 0,
                    vector = new FsmVector3 { UseVariable = true, name = ""},
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 1);
                __instance.InsertAction("Ring Check R", new SetRotation
                {
                    gameObject = gofsm,
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = inputAngle,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    quaternion = new FsmQuaternion { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0); // ProxyCollider
                __instance.InsertAction("Ring Check R", new Rotate
                {
                    gameObject = gofsm,
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 270,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 1);      // ProxyCollider

                __instance.GetAction<Translate>("Air Needle R", 2).space = UnityEngine.Space.Self;
                __instance.GetAction<Translate>("Air Needle R", 2).x = -9.25f;
                __instance.GetAction<GetVector2XY>("Wall Needle R", 1).storeY = __instance.GetFloatVariable("Needle Y");
                __instance.GetAction<SetPosition>("Wall Needle R", 2).y = __instance.GetFloatVariable("Needle Y");
                __instance.GetAction<SetPosition>("Enemy Needle R", 3).y = __instance.GetFloatVariable("Needle Y");
                __instance.GetAction<SetDamageEnemyDirection>("Tink Needle R", 1).damageDirection = inputRectifiedAngle;


                // Ring Catch
                __instance.DisableAction("Ring Dash", 5);
                __instance.InsertAction("Ring Dash", new GetDistance
                {
                    gameObject = new FsmOwnerDefault(),
                    target = __instance.GetGameObjectVariable("Hornet Grab Point"),
                    storeResult = __instance.GetFloatVariable("Needle Distance"),
                    everyFrame = true
                }, 5);

                // Resets --------------------------------------
                __instance.InsertAction("Unset Nail Charge", new SetRotation
                {
                    gameObject = gofsm,
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 0,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    quaternion = new FsmQuaternion { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0);        // ProxyCollider
                __instance.InsertAction("Unset Nail Charge", new ActivateGameObject
                {
                    gameObject = gofsm,
                    activate = false,
                    recursive = false,
                }, 0); // ProxyCollider
                __instance.InsertAction("Unset Nail Charge", new SetCollider
                {
                    gameObject = new FsmOwnerDefault(),
                    active = true
                }, 0); // ProxyCollider
                __instance.InsertAction("Unset Nail Charge", new SetHeroControllerCollider
                {
                    gameObject = new FsmOwnerDefault()
                }, 0); 
                __instance.InsertAction("Unset Nail Charge", new SetRotation
                {
                    gameObject = new FsmOwnerDefault(),
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 0,
                    vector = new FsmVector3 { UseVariable = true, name = ""},
                    quaternion = new FsmQuaternion { UseVariable = true, name = ""},
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0);

                __instance.InsertAction("Grab Anim", new SetRotation
                {
                    gameObject = gofsm,
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 0,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    quaternion = new FsmQuaternion { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0);        // ProxyCollider
                __instance.InsertAction("Grab Anim", new ActivateGameObject
                {
                    gameObject = gofsm,
                    activate = false,
                    recursive = false,
                }, 0); // ProxyCollider
                __instance.InsertAction("Grab Anim", new SetCollider
                {
                    gameObject = new FsmOwnerDefault(),
                    active = true
                }, 0); // ProxyCollider
                __instance.InsertAction("Grab Anim", new SetHeroControllerCollider
                {
                    gameObject = new FsmOwnerDefault()
                }, 0);
                __instance.InsertAction("Grab Anim", new SetRotation
                {
                    gameObject = new FsmOwnerDefault(),
                    xAngle = 0,
                    yAngle = 0,
                    zAngle = 0,
                    vector = new FsmVector3 { UseVariable = true, name = "" },
                    quaternion = new FsmQuaternion { UseVariable = true, name = "" },
                    space = UnityEngine.Space.World,
                    everyFrame = false,
                    lateUpdate = false,
                }, 0);

                __instance.DisableAction("Dash", 19);

            }
        }

        //[HarmonyPrefix]
        //[HarmonyPatch(typeof(FsmState), "OnEnter")]
        //private static void PatchStateListen(FsmState __instance)
        //{

        //    if (__instance.Fsm.Name == "Harpoon Dash")
        //    {
        //        Harpoon360Plugin.Log.LogInfo($"[STATE LISTENER] {__instance.name}");
        //    }
        //}

    }
}
