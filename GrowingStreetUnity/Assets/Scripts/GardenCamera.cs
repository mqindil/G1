using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        float boomLift, cameraFloor;
        bool floorSet;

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
