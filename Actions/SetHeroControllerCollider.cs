using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Clawline360.Actions
{
    internal class SetHeroControllerCollider: FsmStateAction
    {

        public FsmOwnerDefault gameObject;

        public override void OnEnter()
        {

            GameObject go = base.fsm.GetOwnerDefaultTarget(this.gameObject);
            if (go != null)
            {
                BoxCollider2D col2d = go.GetComponent<BoxCollider2D>();
                if (col2d != null)
                {
                    if (HeroController.instance != null)
                    {
                        HeroController.instance.col2d = col2d;
                    }
                }
            }

            base.Finish();
        }
            
    }
}
