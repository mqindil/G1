using UnityEngine;

namespace GrowingStreet
{
    sealed partial class FamilyRig
    {
        readonly Vector3[] contacts=new Vector3[2];
        readonly bool[] planted=new bool[2];
        readonly float[] lifts=new float[2], pitches=new float[2];
        float phase, effort, lean, rate, turnStep, push, hipHeight, hipVelocity;
        Vector3 path;
        public float Sway { get; private set; }
        public float Pace => effort;
        public void GroundShade()
        {
            var offset=model.forward*.042f;
            Limestone.Footprints(joints[11].position+offset,joints[14].position+offset);
        }

        public void ResetSteps()
        {
            planted[0]=planted[1]=false;
            phase=rate=lean=turnStep=push=effort=Sway=hipHeight=hipVelocity=0;
            path=model.forward;
        }

        // Advance on actual displacement, so pushing against a planter never plays running steps.
        public bool Travel(Vector3 delta, float turn, bool basket=false, bool levelPatio=false)
        {
            float dt=Mathf.Max(.001f,Time.deltaTime);
            float scale=model.lossyScale.y;
            float metres=delta.magnitude/scale;
            float speed=metres/dt;
            float response=1-Mathf.Exp(-dt*15);
            // Accelerating, coasting and braking lead the torso in different directions.
            push=Mathf.Lerp(push,Mathf.Clamp((speed-rate)*.88f,-1,1),response);
            rate=Mathf.Lerp(rate,speed,response);
            float run=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.49f,2.98f,rate));
            float moving=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.54f,rate));
            effort=Mathf.MoveTowards(effort,moving,dt*(moving>effort?7:5.5f));
            float pivot=Mathf.InverseLerp(45,275,Mathf.Abs(turn))*(1-effort);
            turnStep=Mathf.Lerp(turnStep,pivot,response);
            if(path.sqrMagnitude<.5f) path=model.forward;
            if(metres>.0001f)
            {
                Vector3 heading=delta.normalized;
                path=Vector3.Dot(path,heading)<-.45f ? heading :
                    Vector3.Slerp(path,heading,1-Mathf.Exp(-dt*24)).normalized;
            }
            float cycle=Stride.Cycle(rate,run);
            float stance=Stride.Stance(run);
            int lastHalf=Mathf.FloorToInt(phase*2);
            float movingPhase=metres/(cycle*Mathf.Max(.62f,effort))+turnStep*Mathf.Abs(turn)*dt/235;
            // Finish the last step instead of holding a bent knee mid-swing.
            if(speed<.05f && effort>.001f) movingPhase+=dt*.93f;
            phase=Mathf.Repeat(phase+Mathf.Min(.24f,movingPhase),1);
            bool contact=lastHalf!=Mathf.FloorToInt(phase*2) && speed>.24f;
            var left=Stride.At(phase,stance,run);
            var right=Stride.At(Mathf.Repeat(phase+.5f,1),stance,run);
            // A smooth pendulum anchors the shoulders to the opposite foot.
            // Let the forearms trail through the change of direction.
            float beat=(phase-.031f)*Mathf.PI*2;
            float swing=Stride.Pendulum(phase,left.swing,right.swing);
            Sway=swing*effort;
            float breath=Mathf.Sin(Time.time*1.84f);
            float turning=Mathf.Clamp(turn/265,-1,1);
            lean=Mathf.Lerp(lean,turning,1-Mathf.Exp(-dt*10));
            float upper=effort*(3.2f+8.4f*run)+3.1f*push;
            Chest.localRotation=Quaternion.Euler(-1.2f+.8f*breath+upper,
                -(8+4*run)*Sway+lean*5+3*Mathf.Sin(.77f*Time.time)*(1-effort),
                1.76f*Mathf.Sin(beat)*effort-lean*effort*7.4f-1.5f*(1-effort));
            RelaxArms();
            // Retarget the source T-pose to our relaxed arm bind pose. Basket
            // and tool constraints retain ownership of the occupied wrists.
            float amplitude=(20+15*run)*effort;
            float counter=3.5f+run*13;
            float swingL=amplitude*(.32f*left.swing+.68f*swing);
            float swingR=amplitude*(.32f*right.swing-.68f*swing);
            float follow=Mathf.Sin(beat-.58f)*effort;
            float spread=3+2*effort+3*run;
            LeftArm.localRotation=Quaternion.Euler(basket?-12:Mathf.Lerp(5+2*breath,counter,effort)+swingL,
                basket?0:3*Sway,basket?-40:-spread-1.5f*follow);
            RightArm.localRotation=Quaternion.Euler(Mathf.Lerp(-3-2*breath,counter,effort)+swingR,
                3*Sway,spread-1.5f*follow);
            float bend=.42f+.43f*run;
            float lag=(6+4*run)*follow;
            joints[4].localRotation=Quaternion.Euler(basket?-8:-Mathf.Lerp(13,left.elbow*bend,effort)+lag,0,0);
            joints[7].localRotation=Quaternion.Euler(-Mathf.Lerp(6,right.elbow*bend,effort)-lag,0,0);
            LeftHand.localRotation=Quaternion.Euler(basket?0:5*follow,0,0);
            RightHand.localRotation=Quaternion.Euler(-5*follow,0,0);

            // A CharacterController may stop above the visible paving by its skin width.
            float baseOffset=0;
            if(!levelPatio && Physics.Raycast(model.position+Vector3.up*.14f,Vector3.down,out var ground,.36f,1,QueryTriggerInteraction.Ignore))
                baseOffset=Mathf.Clamp((ground.point.y-model.position.y)/scale,-.10f,.10f);
            float idle=1-effort;
            float settle=1-Mathf.Clamp01(effort+turnStep);
            float pelvis=.0019f-effort*(.006f+.006f*run);

            float halfStride=cycle*stance*.5f;
            float weight=Mathf.Sin((phase-.02f)*2*Mathf.PI)*(effort+.55f*turnStep)
                +settle*.34f*Mathf.Sin(Time.time*1.26f);
            for(int leg=0;leg<2;leg++)
            {
                float p=Mathf.Repeat(phase+leg*.5f,1);
                float side=leg==0?-1:1;
                float swingTime=Mathf.InverseLerp(stance,1,p);
                float arcHeight=Mathf.Sin(swingTime*Mathf.PI);
                float along=Stride.Along(p,stance);
                float spacing=.094f-.022f*effort;
                float rest=side*(.014f*idle+.092f*turnStep*turning*along);
                var sole=model.position+model.right*(side*scale*spacing)
                    +model.forward*(rest*scale)+path*(scale*along*halfStride*effort);
                // On recovery the heel trails the knee, especially during a run.
                sole-=path*(arcHeight*arcHeight*(1-swingTime)*run*.045f*scale*effort);
                bool locked=p<stance && effort>.27f && Mathf.Abs(turn)<147 && Vector3.Dot(model.forward,path)>.58f;
                if(locked && planted[leg])
                {
                    // Release a planted foot on sharp pivots before the shin can twist.
                    Vector3 correction=contacts[leg]-sole;
                    correction.y=0;
                    correction=Vector3.ClampMagnitude(correction,.048f*scale);
                    correction*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(stance,stance-.085f,p));
                    sole+=new Vector3(correction.x,0,correction.z);
                }
                if(!levelPatio) sole=GardenGame.ClearPlanters(sole,model.forward,scale);
                contacts[leg]=sole;
                planted[leg]=locked;
                Vector3 hip=model.position+model.right*((.085f*side-.018f*weight)*scale);
                float distance=(sole-hip).magnitude/scale;
                var clip=leg==0?left:right;
                float lift=effort*Stride.Lift(swingTime,clip.lift,run)+turnStep*.036f*arcHeight*arcHeight;
                float pitch=effort*(p<stance ? -6*(1-Mathf.SmoothStep(0,1,p*9))+
                    10*Mathf.SmoothStep(0,1,Mathf.InverseLerp(stance-.12f,stance,p)) :
                    Mathf.SmoothStep(10,-6,swingTime)+arcHeight*arcHeight*Mathf.Clamp(clip.pitch*.39f,-9,24));
                lifts[leg]=lift;
                pitches[leg]=pitch;
                float heel=(pitch>0?.142f:-.063f)*Mathf.Sin(pitch*Mathf.Deg2Rad);
                // Solve available leg reach for this foot before bending the knees.
                float reach=Mathf.Sqrt(Mathf.Max(.18f,.625f*.625f-distance*distance));
                pelvis=Mathf.Min(pelvis,lift+heel+reach-.622f);
            }
            float load=1-(left.rise+right.rise)*.5f;
            pelvis=Mathf.Min(pelvis,.0015f-effort*(.013f+.023f*load)+run*.014f*(1-load));
            // Anticipate heel strike to keep
            // the IK reach limit from pulling the torso down in one frame.
            float dip=Mathf.Max(0,.635f+.017f*run-Mathf.Sqrt(.625f*.625f-halfStride*halfStride));
            float landing=.5f+.5f*Mathf.Cos(4*Mathf.PI*(phase+.105f*run+.028f));
            pelvis=Mathf.Min(pelvis,-effort*Mathf.Lerp(.043f+.014f*run,dip,landing));
            // Ease recovery from load. Limit extension so a planted foot can
            // still reach the paving when a leg is at full stretch.
            hipHeight=Mathf.SmoothDamp(hipHeight,pelvis,ref hipVelocity,.096f,.99f,dt);
            if(hipHeight>pelvis+.002f)
            {
                hipHeight=pelvis+.002f;
                hipVelocity=Mathf.Min(0,hipVelocity);
            }
            joints[0].localPosition=new Vector3(-weight*.014f,.71f+hipHeight+baseOffset,0);
            joints[0].localRotation=Quaternion.Euler(0,5.6f*Sway-lean*2.2f,1.1f*weight);
            for(int i=0;i<2;i++)
            {
                var foot=contacts[i];
                float floor=model.position.y;
                if(!levelPatio && Physics.Raycast(foot+Vector3.up*.17f,Vector3.down,out RaycastHit hit,.38f,
                    1,QueryTriggerInteraction.Ignore) && hit.normal.y>.68f) floor=hit.point.y;
                foot.y=floor+scale*lifts[i];
                Step(i,foot,pitches[i]);
            }
            return contact;
        }

        public void Crouch(float down)
        {
            float offset=0;
            if(Physics.Raycast(model.position+Vector3.up*.14f,Vector3.down,out var floor,.36f,1,QueryTriggerInteraction.Ignore))
                offset=Mathf.Clamp(floor.point.y-model.position.y,-.10f,.10f);
            SetHipHeight(offset+.001f-down*.145f);
            joints[0].localRotation=Quaternion.identity;
            joints[0].localPosition-=Vector3.forward*(down*.045f);
            for(int i=0;i<2;i++)
            {
                var sole=model.TransformPoint(new Vector3(i==0?-.108f:.108f,0,(i==0?1:-1)*.075f*down));
                sole=GardenGame.ClearPlanters(sole,model.forward,model.lossyScale.y);
                if(Physics.Raycast(sole+Vector3.up*.16f,Vector3.down,out var hit,.37f,1,QueryTriggerInteraction.Ignore))
                    sole.y=hit.point.y;
                Step(i,sole,0);
            }
        }
    }
}
