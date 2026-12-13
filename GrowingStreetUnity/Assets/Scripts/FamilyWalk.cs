using UnityEngine;

namespace GrowingStreet
{
    sealed partial class FamilyRig
    {
        readonly Vector3[] contacts=new Vector3[2];
        readonly bool[] planted=new bool[2];
        float phase, effort, lean, rate;
        Vector3 path;
        public float Sway { get; private set; }
        public float Pace => effort;

        public void ResetSteps()
        {
            planted[0]=planted[1]=false;
            phase=rate=lean=effort=Sway=0;
            path=model.forward;
        }

        // Advance on actual displacement, so pushing against a planter never plays running steps.
        public bool Travel(Vector3 delta, float turn, bool basket=false)
        {
            float dt=Mathf.Max(.001f,Time.deltaTime);
            float scale=model.lossyScale.y;
            float metres=delta.magnitude/scale;
            float speed=metres/dt;
            rate=Mathf.Lerp(rate,speed,1-Mathf.Exp(-dt*14));
            float run=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.35f,2.9f,rate));
            effort=Mathf.MoveTowards(effort,Mathf.InverseLerp(.02f,.7f,rate),dt*8);
            if(metres>.0001f) path=delta.normalized;
            if(path.sqrMagnitude<.5f) path=model.forward;
            float cycle=Mathf.Lerp(.54f,1.01f,Mathf.Clamp01(rate/1.34f))+.78f*run;
            float stance=.548f-.242f*run;
            int lastHalf=Mathf.FloorToInt(phase*2);
            phase=Mathf.Repeat(phase+Mathf.Min(.24f,metres/cycle),1);
            bool contact=lastHalf!=Mathf.FloorToInt(phase*2) && speed>.24f;
            float swing=Mathf.Cos((phase-.033f)*Mathf.PI*2);
            Sway=swing*effort;
            float breath=Mathf.Sin(Time.time*1.9f);
            lean=Mathf.Lerp(lean,Mathf.Clamp(turn/270,-1,1)*effort,1-Mathf.Exp(-dt*9));
            Chest.localRotation=Quaternion.Euler(.7f*breath+effort*(3+9*run),
                -(8+6*run)*Sway,1.95f*Sway-lean*8);
            RelaxArms();
            float arc=(19+15*run)*Sway;
            // Positive pitch brings a hanging arm backward. The opposite arm leads the step.
            LeftArm.localRotation=Quaternion.Euler(basket?-12:5+arc,0,basket?-40:-4);
            RightArm.localRotation=Quaternion.Euler(5-arc,0,4);
            joints[4].localRotation=Quaternion.Euler(basket?-8:-9-35*run-5*effort,0,0);
            joints[7].localRotation=Quaternion.Euler(-9-35*run-5*effort,0,0);

            // A CharacterController may stop above the visible paving by its skin width.
            float baseOffset=0;
            if(Physics.Raycast(model.position+Vector3.up*.14f,Vector3.down,out var ground,.36f,1,QueryTriggerInteraction.Ignore))
                baseOffset=Mathf.Clamp((ground.point.y-model.position.y)/scale,-.10f,.10f);
            float pelvis=-.009f;
            float halfStride=cycle*stance*.5f;
            float weight=Mathf.Sin((phase-.04f)*2*Mathf.PI)*effort;
            for(int leg=0;leg<2;leg++)
            {
                float p=Mathf.Repeat(phase+leg*.5f,1);
                float side=leg==0?-1:1;
                float swingTime=Mathf.InverseLerp(stance,1,p);
                float arcHeight=Mathf.Sin(swingTime*Mathf.PI);
                float along=p<stance ? 1-2*p/stance : 2*Mathf.SmoothStep(0,1,swingTime)-1;
                var sole=model.position+model.right*(side*scale*(.089f-.024f*effort))
                    +path*(scale*along*halfStride*effort);
                bool locked=p<stance && effort>.72f;
                if(locked && planted[leg])
                {
                    // Release a planted foot on sharp pivots before the shin can twist.
                    Vector3 correction=Vector3.ClampMagnitude(contacts[leg]-sole,.055f*scale);
                    sole+=new Vector3(correction.x,0,correction.z);
                }
                contacts[leg]=sole;
                planted[leg]=locked;
                Vector3 hip=model.position+model.right*((.085f*side-.018f*weight)*scale);
                float distance=(sole-hip).magnitude/scale;
                float lift=arcHeight*effort*(.072f+.061f*run);
                pelvis=Mathf.Min(pelvis,lift-.012f-.89f*distance*distance);
            }
            // Keep the body low between successive contacts instead of bouncing on each footfall.
            pelvis=Mathf.Min(pelvis,-.011f-effort*(.019f+.016f*run));
            joints[0].localPosition=new Vector3(-weight*.018f,.71f+pelvis+baseOffset,0);
            joints[0].localRotation=Quaternion.Euler(0,4*Sway,1.8f*weight);
            for(int i=0;i<2;i++)
            {
                var foot=contacts[i];
                float p=Mathf.Repeat(phase+i*.5f,1);
                float u=Mathf.InverseLerp(stance,1,p);
                float lift=Mathf.Sin(u*Mathf.PI)*effort*(.072f+.061f*run);
                float pitch=effort*(p<stance ? -6*(1-Mathf.Clamp01(p*9))+13*Mathf.SmoothStep(0,1,Mathf.InverseLerp(stance-.12f,stance,p)) :
                    13*(1-u)+(12+run*17)*Mathf.Sin(2*u*Mathf.PI)*Mathf.Sin(u*Mathf.PI)-6*u);
                float floor=model.position.y;
                if(Physics.Raycast(foot+Vector3.up*.17f,Vector3.down,out RaycastHit hit,.38f,
                    1,QueryTriggerInteraction.Ignore) && hit.normal.y>.68f) floor=hit.point.y;
                foot.y=floor+scale*lift;
                Step(i,foot,pitch);
            }
            return contact;
        }

        public void Crouch(float down)
        {
            float offset=0;
            if(Physics.Raycast(model.position+Vector3.up*.14f,Vector3.down,out var floor,.36f,1,QueryTriggerInteraction.Ignore))
                offset=Mathf.Clamp(floor.point.y-model.position.y,-.10f,.10f);
            SetHipHeight(offset-.009f-down*.135f);
            joints[0].localRotation=Quaternion.identity;
            joints[0].localPosition-=Vector3.forward*(down*.045f);
            for(int i=0;i<2;i++)
            {
                var sole=model.TransformPoint(new Vector3(i==0?-.108f:.108f,0,(i==0?1:-1)*.075f*down));
                if(Physics.Raycast(sole+Vector3.up*.16f,Vector3.down,out var hit,.37f,1,QueryTriggerInteraction.Ignore))
                    sole.y=hit.point.y;
                Step(i,sole,0);
            }
        }
    }
}
