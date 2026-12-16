using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        float boomLift, cameraFloor;
        bool floorSet;

        // Frame from the eye to the curled grip. Allow for a phone cutout
        // without stretching the wrist on ultrawide screens.
        Vector3 FirstGrip(float fold=0)
        {
            var inset=1-Screen.safeArea.xMax/Mathf.Max(1,Screen.width);
            var pose=GardenReach.ViewGrip(view.fieldOfView,view.aspect,inset,fold,
                tool==Tool.Can,tool==Tool.Sapling,tool==Tool.Grabber);
            return view.transform.TransformPoint(new Vector3(pose.x,pose.y,pose.depth));
        }

        Quaternion FirstAngle(float fold=0) => view.transform.rotation*Quaternion.Euler(
            (tool==Tool.Can?1:tool==Tool.Sapling?12:tool==Tool.Grabber?-9:-13)-20*fold,
            -19-13*fold,tool==Tool.Trowel?-16:tool==Tool.Can?0:-5);

        void CarryTool()
        {
            if(first)
            {
                hand.SetPositionAndRotation(FirstGrip(),FirstAngle());
                return;
            }
            bool can=tool==Tool.Can;
            float swing=hamza.Sway;
            // Let the elbow travel back. Keep the can outside the thigh and
            // carry the scoop low instead of pointing it ahead like a wand.
            hand.localPosition=GripOffset+new Vector3((can?.034f:.014f)*walkSpeed,
                (can?.015f:.039f)*swing*swing-.014f*walkSpeed,
                (can?.091f:.139f)*swing-(can?.038f:.075f)*hamza.Pace);
            hand.localRotation=Quaternion.Euler(can?2-3*swing:tool==Tool.Seed?-6:tool==Tool.Sapling?0:tool==Tool.Grabber?21-6*swing:27-13*swing,
                can?6:11,can?0:-9);
        }

        static readonly Quaternion GrabWrist=Quaternion.Euler(GardenReach.GripPitch,0,GardenReach.NearRoll);
        Transform nearHand,nearArm;
        void FrameWrist()
        {
            bool visible=first && !overhead && !showGrowth && !timeLapse &&
                (tool!=Tool.Hand || workCamera>0);
            if(!visible && !nearHand) return;
            EnsureWrist();
            if(nearHand.gameObject.activeSelf!=visible) nearHand.gameObject.SetActive(visible);
            if(visible)
            {
                nearHand.localRotation=tool==Tool.Grabber?GrabWrist:
                    Quaternion.Euler(0,0,tool is Tool.Trowel or Tool.Can?-88:0);
                PositionArm(view.transform.TransformPoint(tool==Tool.Grabber?
                    new Vector3(.384f,-.32f,.184f):new Vector3(.44f,-.39f,.161f)));
            }
        }

        void EnsureWrist()
        {
            if(!nearHand)
            {
                nearHand=hamza.MakeNearHand(hand);
                nearArm=CourtyardCharacter.Garment(nearHand,"Jacket cuff","832C40",
                    new(.034f,0,.034f),new(.035f,.08f,.035f),
                    new(.034f,.35f,.035f),new(.045f,.73f,.044f),new(.041f,1,.041f));
                foreach(var r in nearHand.GetComponentsInChildren<Renderer>())
                    r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        void PositionArm(Vector3 elbow)
        {
            Vector3 wrist=nearHand.TransformPoint(FamilyRig.Wrist+Vector3.down*.014f);
            var axis=elbow-wrist;
            nearArm.SetPositionAndRotation(wrist,Quaternion.FromToRotation(Vector3.up,axis));
            nearArm.localScale=new Vector3(1,axis.magnitude,1);
        }

        void ResetBoom()
        {
            floorSet=false;
            cameraReach=boomLift=boomYaw=0;
        }

        float boomYaw;

        float SmoothFloor(float y)
        {
            if(!floorSet || Mathf.Abs(cameraFloor-y)>.32f) cameraFloor=y;
            else cameraFloor=Mathf.Lerp(cameraFloor,y,1-Mathf.Exp(-12*Time.deltaTime));
            floorSet=true;
            return cameraFloor;
        }

        // Prefer looking over the tap or a seat to passing through the back
        // of Hamza's head. Test the actual interpolated boom every frame.
        static float FreeDistance(Vector3 origin,Vector3 arm)
        {
            float length=arm.magnitude;
            if(!Physics.SphereCast(origin,.163f,arm/length,out RaycastHit hit,length,1,
                QueryTriggerInteraction.Ignore)) return length;
            return Mathf.Max(.036f,hit.distance-.035f);
        }

        Vector3 ClearBoom(Vector3 target,Vector3 arm)
        {
            float free=FreeDistance(target,arm), lift=0;
            float desired=arm.magnitude;
            if(free<desired-.08f && !timeLapse)
            {
                // Move the lens upwards around the pivot, without moving the
                // camera's target to the far side of a wall.
                var higher=arm+Vector3.up*1.64f;
                float highReach=FreeDistance(target,higher);
                if(highReach/higher.magnitude>free/desired+.082f) lift=1.64f;
            }
            boomLift=Mathf.Lerp(boomLift,lift,1-Mathf.Exp(-Time.deltaTime*(lift>0?14:5)));
            if(boomLift>.009f)
            {
                arm.y+=boomLift;
                free=FreeDistance(target,arm);
            }
            // Slide along a nearby wall if there is useful room on one
            // shoulder. Cast the interpolated arm too, even during recovery.
            float turn=0;
            if(free<1.46f && !timeLapse)
            {
                float best=free+.19f;
                for(int side=-1;side<=1;side+=2)
                {
                    float yaw=side*44;
                    float reach=FreeDistance(target,Quaternion.Euler(0,yaw,0)*arm);
                    if(boomYaw*side>0) reach+=.15f;
                    if(reach>best) { best=reach; turn=yaw; }
                }
            }
            boomYaw=Mathf.MoveTowards(boomYaw,turn,Time.deltaTime*(turn==0?84:194));
            if(Mathf.Abs(boomYaw)>.01f)
            {
                arm=Quaternion.Euler(0,boomYaw,0)*arm;
                free=FreeDistance(target,arm);
            }
            cameraReach=Stride.FollowLength(cameraReach,free,Time.deltaTime);
            return arm.normalized*cameraReach;
        }
    }
}
