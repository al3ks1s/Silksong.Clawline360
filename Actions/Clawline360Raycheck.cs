using HutongGames.PlayMaker.Actions;
using UnityEngine;
using System;
using HutongGames.PlayMaker;

namespace Clawline360.Actions
{
    internal class Clawline360Raycheck : HarpoonDashRayCheck
    {

        public new FsmVector2 Direction;

        public override void OnEnter()
        {
            this.StoreHitObject.Value = null;
            this.StoreHitPoint.Value = Vector2.zero;
            GameObject safe = this.Hero.GetSafe(this);
            if (!safe)
            {
                base.Finish();
                return;
            }
            Vector2 a = safe.transform.position;
            this.hitChecks[0] = this.CheckRay(a + new Vector2(0f, 0.425f), false);
            this.hitChecks[1] = this.CheckRay(a + new Vector2(0f, -1.05f), false);
            this.hitChecks[2] = this.CheckRay(a + new Vector2(0f, -0.31249997f), false);
            this.hitChecks[3] = this.CheckRay(a + new Vector2(0f, 0.05625002f), true);
            this.hitChecks[4] = this.CheckRay(a + new Vector2(0f, -0.68125f), true);
            this.hitChecks[5] = this.CheckRay(a + new Vector2(0f, -0.31249997f), true);
            HarpoonDashRayCheck.HitTypes hitTypes = HarpoonDashRayCheck.HitTypes.None;
            RaycastHit2D hit = default(RaycastHit2D);
            foreach (HarpoonDashRayCheck.HitCheck hitCheck in this.hitChecks)
            {
                if (hitCheck.HitType >= hitTypes)
                {
                    hitTypes = hitCheck.HitType;
                    hit = hitCheck.Hit;
                }
            }
            float num = float.PositiveInfinity;
            RaycastHit2D raycastHit2D = default(RaycastHit2D);
            foreach (HarpoonDashRayCheck.HitCheck hitCheck2 in this.hitChecks)
            {
                if (hitCheck2.HitType == HarpoonDashRayCheck.HitTypes.Terrain)
                {
                    RaycastHit2D hit2 = hitCheck2.Hit;
                    if (hit2.distance <= num)
                    {
                        hit2 = hitCheck2.Hit;
                        num = hit2.distance;
                        raycastHit2D = hitCheck2.Hit;
                    }
                }
            }
            if (num < hit.distance)
            {
                hitTypes = HarpoonDashRayCheck.HitTypes.Terrain;
                hit = raycastHit2D;
            }

            switch (hitTypes)
            {
                case HarpoonDashRayCheck.HitTypes.None:
                    base.Fsm.Event(this.NoHitEvent);
                    base.Finish();
                    return;
                case HarpoonDashRayCheck.HitTypes.Terrain:
                    this.RecordSuccess(hit);
                    base.Fsm.Event(this.TerrainEvent);
                    base.Finish();
                    return;
                case HarpoonDashRayCheck.HitTypes.Tinker:
                    this.RecordSuccess(hit);
                    base.Fsm.Event(this.TinkEvent);
                    base.Finish();
                    return;
                case HarpoonDashRayCheck.HitTypes.HarpoonRing:
                    this.RecordSuccess(hit);
                    base.Fsm.Event(this.RingEvent);
                    base.Finish();
                    return;
                case HarpoonDashRayCheck.HitTypes.BouncePod:
                    this.RecordSuccess(hit);
                    base.Fsm.Event(this.BouncePodEvent);
                    base.Finish();
                    return;
                case HarpoonDashRayCheck.HitTypes.Enemy:
                    this.RecordSuccess(hit);
                    base.Fsm.Event(this.EnemyEvent);
                    base.Finish();
                    return;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public new HarpoonDashRayCheck.HitCheck CheckRay(Vector2 origin, bool isTerrainCheck)
        {
            Vector2 direction = this.Direction.Value.normalized;
            float distance = 10.5f;
            int a = Physics2D.Raycast(origin, direction, new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = (isTerrainCheck ? 256 : 657408),
                useTriggers = true
            }, this.results, distance);
            HarpoonDashRayCheck.HitCheck result;
            for (int i = 0; i < Mathf.Min(a, this.results.Length); i++)
            {
                RaycastHit2D hit = this.results[i];
                Collider2D collider = hit.collider;
                if (collider.gameObject.layer == 11)
                {
                    HealthManager healthManager;
                    if (!HitTaker.TryGetHealthManager(collider.gameObject, out healthManager) || !healthManager.IsInvincible || !healthManager.PreventInvincibleEffect || healthManager.InvincibleFromDirection == 2 || healthManager.InvincibleFromDirection == 4 || healthManager.InvincibleFromDirection == 7)
                    {
                        result = new HarpoonDashRayCheck.HitCheck
                        {
                            Hit = hit,
                            HitType = HarpoonDashRayCheck.HitTypes.Enemy
                        };
                        return result;
                    }
                }
                else
                {
                    if (collider.CompareTag("Bounce Pod") || collider.GetComponent<BouncePod>() || collider.GetComponent<HarpoonHook>())
                    {
                        result = new HarpoonDashRayCheck.HitCheck
                        {
                            Hit = hit,
                            HitType = HarpoonDashRayCheck.HitTypes.BouncePod
                        };
                        return result;
                    }
                    if (collider.CompareTag("Harpoon Ring"))
                    {
                        result = new HarpoonDashRayCheck.HitCheck
                        {
                            Hit = hit,
                            HitType = HarpoonDashRayCheck.HitTypes.HarpoonRing
                        };
                        return result;
                    }
                    if (collider.gameObject.layer == 17 && collider.GetComponent<TinkEffect>() && !collider.GetComponent<TinkEffect>().noHarpoonHook)
                    {
                        result = new HarpoonDashRayCheck.HitCheck
                        {
                            Hit = hit,
                            HitType = HarpoonDashRayCheck.HitTypes.Tinker
                        };
                        return result;
                    }
                    if (collider.gameObject.layer == 8)
                    {
                        result = new HarpoonDashRayCheck.HitCheck
                        {
                            Hit = hit,
                            HitType = HarpoonDashRayCheck.HitTypes.Terrain
                        };
                        return result;
                    }
                }
            }
            result = new HarpoonDashRayCheck.HitCheck
            {
                Hit = default(RaycastHit2D),
                HitType = HarpoonDashRayCheck.HitTypes.None
            };
            return result;
        }

    }
}
