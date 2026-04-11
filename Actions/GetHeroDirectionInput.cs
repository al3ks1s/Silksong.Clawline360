using HutongGames.PlayMaker;
using InControl;
using UnityEngine;

namespace Clawline360.Actions
{
    internal class GetHeroDirectionInput: FsmStateAction
    {

        public FsmFloat angle;
        public FsmFloat rectifiedAngle;
        public FsmVector2 directions;
        public bool everyFrame;

        public override void Reset()
        {
            this.angle = null;
            this.directions = null;
        }

        public override void OnEnter()
        {
            this.DoGetInput();
            if (!this.everyFrame)
            {
                base.Finish();
            }
        }

        public override void OnUpdate()
        {
            this.DoGetInput();
        }

        public void DoGetInput()
        {
            if (HeroController.instance != null)
            {
                GameManager gm = GameManager.instance;
                InputHandler ih = gm.GetComponent<InputHandler>();

                PlayerTwoAxisAction result = null;

                if (gm != null)
                { 
                    if (((ih != null) ? ih.inputActions : null) != null)
                    {

                        result = ih.inputActions.MoveVector;
                        
                        if (result.Vector.magnitude > 0)
                        {

                            this.angle.Value = result.Angle;
                            this.rectifiedAngle.Value = ((-1 * result.Angle) + 360 + 90) % 360;
                            this.directions.Value = result.Vector.normalized;

                            if (HeroController.instance.GetCState("onGround"))
                            {

                                if (this.rectifiedAngle.Value > 180) { 
                                    if (HeroController.instance.gameObject.transform.GetScaleX() == 1)
                                    {
                                        this.angle.Value = 270;
                                        this.rectifiedAngle.Value = 180;
                                        this.directions.Value = Vector2.leftVector;

                                        return;
                                    }
                                    else
                                    {
                                        this.angle.Value = 90;
                                        this.rectifiedAngle.Value = 0;
                                        this.directions.Value = Vector2.rightVector;

                                        return;
                                    }
                                }
                            }

                            return;
                        }

                        if (HeroController.instance.gameObject.transform.GetScaleX() == 1)
                        {
                            this.angle.Value = 270;
                            this.rectifiedAngle.Value = 180;
                            this.directions.Value = Vector2.leftVector;

                            return;
                        }
                        else
                        {
                            this.angle.Value = 90;
                            this.rectifiedAngle.Value = 0;
                            this.directions.Value = Vector2.rightVector;

                            return;
                        }
                        
                    }
                }
                    
                Vector2 vec = new Vector2(HeroController.instance.move_input, HeroController.instance.vertical_input);
                if (vec.magnitude > 0)
                {
                    this.angle.Value = vec.DirectionToAngle();
                    this.rectifiedAngle.Value = ((-1 * vec.DirectionToAngle()) + 360 + 90) % 360;
                    this.directions.Value = result;
                }

                if (HeroController.instance.gameObject.transform.GetScaleX() == 1)
                {
                    this.angle.Value = 270;
                    this.rectifiedAngle.Value = 180;
                    this.directions.Value = Vector2.leftVector;

                    return;
                }
                else
                {
                    this.angle.Value = 90;
                    this.rectifiedAngle.Value = 0;
                    this.directions.Value = Vector2.rightVector;

                    return;
                }

            }
        }

    }
}
