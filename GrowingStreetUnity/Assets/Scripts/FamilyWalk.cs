using UnityEngine;

namespace GrowingStreet
{
    sealed partial class FamilyRig
    {
        public bool RaisedBeds;
        readonly Vector3[] contacts=new Vector3[2];
        readonly bool[] supported=new bool[2];
        readonly bool[] planted=new bool[2];
        readonly float[] lifts=new float[2], pitches=new float[2], floors=new float[2];
        float stairs, phase=.25f, effort, lean, rate, turnStep, push, hipHeight, hipVelocity;
        Vector3 path;
        public float Sway { get; private set; }
        public float Pace => effort;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
        public Vector3 Joint(int index)=>joints[index].position;
        public bool Planted(int leg)=>planted[leg];
        public float Support(int leg)=>floors[leg];
#endif
        public void GroundShade()
        {
            var offset=model.forward*.042f;
            Limestone.Footprints(joints[11].position+offset,joints[14].position+offset);
        }

        public void ResetSteps()
        {
            supported[0]=supported[1]=planted[0]=planted[1]=false;
            phase=.25f;
            stairs=rate=lean=turnStep=push=effort=Sway=hipHeight=hipVelocity=0;
            path=model.forward;
        }

        // Advance on actual displacement, so pushing against a planter never plays running steps.
        public bool Travel(Vector3 delta, float turn, bool basket=false, bool levelPatio=false,bool trolley=false)
        {
            float dt=Mathf.Max(.001f,Time.deltaTime);
            float scale=Scale;
            float metres=delta.magnitude/scale;
            float speed=metres/dt;
            float response=1-Mathf.Exp(-dt*15);
            // Accelerating, coasting and braking lead the torso in different directions.
            push=Mathf.Lerp(push,Mathf.Clamp((speed-rate)*.88f,-1,1),response);
            rate=Mathf.Lerp(rate,speed,response);
            float run=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.49f,2.98f,rate));
            float moving=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.54f,rate));
            effort=Mathf.Lerp(effort,moving,1-Mathf.Exp(-dt*(moving>effort?15:13)));
            if(moving==0 && effort<.002f) effort=0;
            float pivot=Mathf.InverseLerp(45,275,Mathf.Abs(turn))*(1-effort);
            turnStep=Mathf.Lerp(turnStep,pivot,response);
            if(path.sqrMagnitude<.5f) path=model.forward;
            if(metres>.0001f)
            {
                Vector3 heading=delta.normalized;
                path=Vector3.Dot(path,heading)<-.45f ? heading :
                    Vector3.Slerp(path,heading,1-Mathf.Exp(-dt*24)).normalized;
            }
            bool climbing=!levelPatio && Bedroom.OnFlight(model.position);
            stairs=Mathf.Lerp(stairs,climbing?Mathf.Abs(path.x):0,response);
            // A complete left/right cycle spans two treads at walking speed.
            float cycle=Mathf.Lerp(Stride.Cycle(rate,run),4*Bedroom.HalfRun/(Bedroom.Treads*scale),stairs);
            // Short steps under load. Frequency follows the same stride length,
            // so the planted shoe still travels at the speed of the chassis.
            if(trolley) cycle=Mathf.Min(cycle,.68f);
            float stance=Stride.Stance(run);
            int lastHalf=Mathf.FloorToInt(phase*2);
            float movingPhase=metres/(cycle*Mathf.Max(.62f,effort))+turnStep*Mathf.Abs(turn)*dt/235;
            // Finish the last step instead of holding a bent knee mid-swing.
            if(speed<.05f && effort>.001f && turnStep<.03f)
                movingPhase=Mathf.Min(Mathf.Repeat(.5f-phase,.5f),dt*.84f);
            phase=Mathf.Repeat(phase+Mathf.Min(.24f,movingPhase),1);
            bool contact=lastHalf!=Mathf.FloorToInt(phase*2) && speed>.24f;
            var left=Stride.At(phase,stance,run);
            var right=Stride.At(Mathf.Repeat(phase+.5f,1),stance,run);
            // A smooth pendulum anchors the shoulders to the opposite foot.
            // Let the forearms trail through the change of direction.
            float beat=(phase-.031f)*Mathf.PI*2;
            float swing=Stride.Pendulum(phase,left.swing,right.swing);
            Sway=swing*effort;
            float breath=Mathf.Sin(Time.time*1.84f+(scale-1)*23);
            float turning=Mathf.Clamp(turn/265,-1,1);
            lean=Mathf.Lerp(lean,turning,1-Mathf.Exp(-dt*10));
            float upper=effort*(3.2f+8.4f*run+stairs*(4+3*path.x))+3.1f*push;
            Chest.localRotation=Quaternion.Euler(-1.2f+.8f*breath+upper,
                -(7+3*run)*Sway+lean*5+3*Mathf.Sin(.77f*Time.time)*(1-effort),
                1.12f*Mathf.Sin(beat)*effort-lean*effort*5.2f-1.5f*(1-effort));
            RelaxArms();
            // Retarget the source T-pose to our relaxed arm bind pose. Basket
            // and tool constraints retain ownership of the occupied wrists.
            float amplitude=(20+15*run)*effort;
            float counter=3.5f+run*13;
            float swingL=amplitude*(.16f*(left.swing-right.swing)+.68f*swing);
            float swingR=-swingL;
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

            if(suit!=null && !basket && effort<.35f)
            {
                float rest=1-Mathf.SmoothStep(0,1,effort/.35f);
                joints[4].localRotation*=Quaternion.Euler(-6*rest,0,3*rest);
                RightArm.localRotation*=Quaternion.Euler(7*rest,8*rest,2*rest);
                joints[7].localRotation*=Quaternion.Euler(-8*rest,0,-2*rest);
                LeftHand.localRotation*=Quaternion.Euler(5*rest,-11*rest,6*rest);
                RightHand.localRotation*=Quaternion.Euler(7*rest,14*rest,-6*rest);
            }

            // A CharacterController may stop above the visible paving by its skin width.
            float baseOffset=0;
            if(!levelPatio && Physics.Raycast(model.position+Vector3.up*.14f,Vector3.down,out var ground,.36f,1,QueryTriggerInteraction.Ignore))
                baseOffset=Mathf.Clamp((ground.point.y-model.position.y)/scale,-.10f,.10f);
            float settle=1-Mathf.Clamp01(effort+turnStep);
            float clearance=.04f;

            float halfStride=cycle*stance*.5f;
            float weight=Mathf.Sin((phase-.014f)*2*Mathf.PI)*(effort+.45f*turnStep)
                +settle*.34f*Mathf.Sin(Time.time*1.26f);
            for(int leg=0;leg<2;leg++)
            {
                float p=Mathf.Repeat(phase+leg*.5f,1);
                float side=leg==0?-1:1;
                float swingTime=Mathf.InverseLerp(stance,1,p);
                float arcHeight=Mathf.Sin(swingTime*Mathf.PI);
                float along=Stride.Along(p,stance);
                float spacing=.094f-.022f*effort;
                float rest=side*.014f*settle+.068f*turnStep*turning*along;
                var sole=model.position+model.right*(side*scale*spacing)
                    +model.forward*(rest*scale)+path*(scale*along*halfStride*effort);
                // On recovery the heel trails the knee, especially during a run.
                sole-=path*(arcHeight*arcHeight*(1-swingTime)*run*.045f*scale*effort);
                bool locked=p<stance && effort>.24f && Mathf.Abs(turn)<174 && Vector3.Dot(model.forward,path)>.58f;
                if(locked && planted[leg])
                {
                    // Release a planted foot on sharp pivots before the shin can twist.
                    Vector3 correction=contacts[leg]-sole;
                    correction.y=0;
                    float hold=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.78f,effort))
                        *Mathf.SmoothStep(0,1,Mathf.InverseLerp(174,80,Mathf.Abs(turn)));
                    correction=Vector3.ClampMagnitude(correction,.037f*scale*hold);
                    correction*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(stance,stance-.085f,p));
                    sole+=new Vector3(correction.x,0,correction.z);
                }
                if(!levelPatio) sole=GardenGame.ClearPlanters(sole,model.forward,scale,RaisedBeds);
                contacts[leg]=sole;
                planted[leg]=locked;
                Vector3 hip=model.position+model.right*((.085f*side-.012f*weight)*scale);
                // Pelvis yaw advances the hip on the same side as the foot.
                hip-=model.forward*(side*.0083f*Sway*scale);
                float distance=Vector3.ProjectOnPlane(sole-hip,Vector3.up).magnitude/scale;
                var clip=leg==0?left:right;
                float lift=effort*Stride.Lift(swingTime,clip.lift,run)+turnStep*.036f*arcHeight*arcHeight;
                float pitch=effort*(p<stance ? -6*(1-Mathf.SmoothStep(0,1,p*9))+
                    10*Mathf.SmoothStep(0,1,Mathf.InverseLerp(stance-.12f,stance,p)) :
                    Mathf.SmoothStep(10,-6,swingTime)+arcHeight*arcHeight*Mathf.Clamp(clip.pitch*.39f,-9,24));
                float floor=model.position.y;
                bool stair=!levelPatio && Bedroom.OnFlight(sole);
                if(stair)
                {
                    floor=Bedroom.Origin.y+Stride.StepEnvelope(sole.x-Bedroom.Origin.x,
                        model.forward.x,scale,2*Bedroom.HalfRun,Bedroom.Rise,Bedroom.Treads,Mathf.Clamp01(arcHeight*2.4f)*effort);
                    lift+=.073f*effort*arcHeight*arcHeight;
                    pitch*=.23f;
                }
                else if(!levelPatio) floor=SoleSupport(sole,scale);
                // A descending support can drop 17 cm in one sample. Do not
                // drive the shin and pelvis through that entire distance in one frame.
                if(supported[leg] && Mathf.Abs(floors[leg]-floor)<.39f)
                    floor=Stride.Settle(floors[leg],floor,dt);
                supported[leg]=true;
                floors[leg]=floor;
                lifts[leg]=lift;
                pitches[leg]=pitch;
                float heel=Stride.AnkleHeight(pitch,child)-.091f;
                // Solve available leg reach for this foot before bending the knees.
                float reach=Mathf.Sqrt(Mathf.Max(.18f,.625f*.625f-distance*distance));
                // Never pull the hips down to a different storey on a rim miss.
                float floorOffset=Mathf.Clamp((floor-model.position.y)/scale-baseOffset,stair?-.28f:-.18f,0);
                clearance=Mathf.Min(clearance,floorOffset+lift+heel+reach-.623f);
            }
            float target=Stride.LoadHeight(phase,halfStride,run,effort,(left.rise+right.rise)*.5f);
            // Only the geometric limit constrains extension. Filtering the
            // animated target separately avoids a sharp downstroke every step.
            hipHeight=Mathf.SmoothDamp(hipHeight,target,ref hipVelocity,.054f,.96f,dt);
            if(hipHeight>clearance)
            {
                hipHeight=clearance;
                hipVelocity=Mathf.Min(0,hipVelocity);
            }
            joints[0].localPosition=new Vector3(-weight*.011f,.71f+hipHeight+baseOffset,0)*fit;
            joints[0].localRotation=Quaternion.Euler(0,5.6f*Sway-lean*2.2f,1.0f*weight);
            for(int i=0;i<2;i++)
            {
                var foot=contacts[i];
                foot.y=floors[i]+scale*lifts[i];
                Step(i,foot,pitches[i]);
            }
            return contact;
        }

        float SoleSupport(Vector3 sole,float scale)
        {
            float floor=model.position.y;
            // A single ankle ray misses a threshold under the toe or heel.
            // Only sample walkable ledges within one riser of the feet.
            float Support(Vector3 p,float fallback)
            {
                if(Physics.Raycast(p+Vector3.up*.19f,Vector3.down,out var hit,.46f,
                    1,QueryTriggerInteraction.Ignore) && hit.normal.y>=.707f &&
                    hit.point.y>=model.position.y-.182f && hit.point.y<=model.position.y+.18f)
                    return hit.point.y;
                return fallback;
            }
            var axis=model.forward*scale;
            floor=Support(sole,floor);
            floor=Mathf.Max(floor,Support(sole+axis*(child?.12944f:.13994f),floor));
            floor=Mathf.Max(floor,Support(sole-axis*(child?.05875f:.0635f),floor));
            return floor;
        }

        public void RestOnBed(float tuck,float recline)
        {
            // Fold the thighs towards the torso, then extend towards the foot rail.
            float bend=tuck*(1-recline);
            SetHipHeight(0);
            joints[0].localRotation=Quaternion.identity;
            for(int k=0;k<2;k++)
            {
                int i=9+k*3;
                joints[i].localRotation=Quaternion.Euler(-80*bend,0,0);
                joints[i+1].localRotation=Quaternion.Euler(74*bend*(1-Mathf.Clamp01(recline*2)),0,0);
                joints[i+2].localRotation=Quaternion.Euler(7*bend,0,0);
            }
            Chest.localRotation=Quaternion.Euler(14*bend,0,0);
            joints[3].localRotation=Quaternion.Euler(-12,0,-5);
            joints[6].localRotation=Quaternion.Euler(-12,0,5);
            RelaxArms();
        }

        public void Crouch(float down,bool groundWork=false)
        {
            float offset=0;
            if(Physics.Raycast(model.position+Vector3.up*.14f,Vector3.down,out var floor,.36f,1,QueryTriggerInteraction.Ignore))
                offset=Mathf.Clamp((floor.point.y-model.position.y)/fit,-.10f,.10f);
            down=Mathf.Clamp01(down);
            float deep=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.45f,1,down));
            // Lower before solving the legs so both feet use their real support.
            SetHipHeight(offset+.001f-down*.143f-deep*.044f-(groundWork?GardenReach.GroundDrop*down:0));
            joints[0].localRotation=Quaternion.identity;
            joints[0].localPosition+=new Vector3(-.021f*deep,0,(groundWork?GardenReach.WorkShift:-.045f)*down)*fit;
            for(int i=0;i<2;i++)
            {
                var sole=model.TransformPoint(new Vector3(i==0?-.108f:.108f,0,(i==0?1:-1)*(.075f*down+.043f*deep))*fit);
                sole=GardenGame.ClearPlanters(sole,model.forward,Scale,RaisedBeds);
                sole.y=SoleSupport(sole,Scale);
                contacts[i]=sole;
                floors[i]=sole.y;
                supported[i]=true;
                planted[i]=false;
                Step(i,sole,0);
            }
        }
    }
}
