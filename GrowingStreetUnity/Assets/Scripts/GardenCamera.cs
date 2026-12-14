using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        float boomLift, cameraFloor;
        bool floorSet;

        // Keep the near tool above the bottom controls across landscape aspect
        // ratios. Use camera space even when aiming high or folding near a wall.
        Vector3 FirstGrip(float fold=0)
        {
            bool can=tool==Tool.Can;
            float depth=Mathf.Lerp(can?.804f:.61f,can?.551f:.344f,fold);
            float half=depth*Mathf.Tan(view.fieldOfView*.5f*Mathf.Deg2Rad);
            float x=Mathf.Min(.92f,view.aspect*.43f)-.15f*fold;
            float y=can?.103f+.136f*fold:-.278f+.10f*fold;
            return view.transform.TransformPoint(new Vector3(x*half,y*half,depth));
        }

        Quaternion FirstAngle(float fold=0) => view.transform.rotation*Quaternion.Euler(
            (tool==Tool.Can?0:-12)-fold*23,-29-17*fold,tool==Tool.Trowel?-16:0);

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
            hand.localRotation=Quaternion.Euler(can?2-3*swing:tool==Tool.Seed?-6:27-13*swing,
                can?6:11,can?0:-9);
        }

        void ResetBoom()
        {
            floorSet=false;
            cameraReach=boomLift=0;
        }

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
            cameraReach=Stride.FollowLength(cameraReach,free,Time.deltaTime);
            return arm.normalized*cameraReach;
        }
    }
}
