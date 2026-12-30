using UnityEngine;

namespace GrowingStreet
{
    internal static class InteriorCameraRig
    {
        // Ease out of the over-shoulder offset on the narrow flight. Preserve
        // manual side views and keep the existing sphere cast as the final limit.
        internal static Vector3 StairArm(Vector3 feet,Vector3 arm,Quaternion rotation,bool cinematic)
        {
            if(cinematic) return arm;
            var p=feet-Bedroom.Origin;
            float lane=Mathf.InverseLerp(.94f,.43f,Mathf.Abs(p.z-Bedroom.FlightZ));
            float ends=Mathf.InverseLerp(Bedroom.HalfRun+1.13f,Bedroom.HalfRun,Mathf.Abs(p.x));
            float direction=(rotation*Vector3.forward).x;
            float blend=lane*ends*Mathf.InverseLerp(.55f,.85f,Mathf.Abs(direction));
            if(blend<=0) return arm;
            float eye=Mathf.Clamp(arm.y+(direction<0?.68f:-.68f),.18f,1.99f);
            var centered=new Vector3(arm.x*.78f,eye,Mathf.Clamp(arm.z,-.32f,.32f));
            return Vector3.Lerp(arm,centered,Mathf.SmoothStep(0,1,blend));
        }
    }
}
