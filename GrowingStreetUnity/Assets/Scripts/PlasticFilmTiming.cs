using System;

namespace GrowingStreet
{
    // Seconds on one absolute clock. Used by the editor preview and offline tests.
    // This is a hypothetical consequence, viewed from the existing safe quay.
    public static class PlasticFilmTiming
    {
        public const int Fps=30, Frames=300, EntryFrame=78, UnderwaterFrame=168, ImpactFrame=120;
        public const float Surface=-.09f;
        public static float Seconds(int frame)=>Math.Clamp(frame,0,Frames-1)/(float)Fps;
        public static int Shot(int frame)=>frame<EntryFrame?0:frame<UnderwaterFrame?1:2;
        public static float Ease(float t,float a,float b)
        {
            float u=Math.Clamp((t-a)/(b-a),0,1);
            return u*u*(3-2*u);
        }
        // Single bottle throughout the film. Its drop begins beyond the railing,
        // without depicting Hamza handling or throwing waste.
        public static (float x,float y,float z,float roll) Bottle(float t)
        {
            float u=Math.Clamp((t-2.60f)/1.40f,0,1);
            float splash=Ease(t,4,4.40f);
            float drift=Ease(t,4,10);
            return (-21.83f-.23f*drift,Surface+.99f*(1-u*u)-.119f*splash,
                -.15f+.38f*drift, 26*(1-u)-12*MathF.Sin(splash*MathF.PI)+3*MathF.Sin(t*3)*splash);
        }
        public static (float x,float y,float z,float ax,float ay,float az,float fov) Camera(int shot,float t)
        {
            if(shot==0) return (-18.02f,1.87f,-2.67f+.36f*t,-21.08f,.78f,-.27f,45);
            var b=Bottle(t);
            if(shot==1) return (b.x-.96f,.84f,b.z-1.18f,b.x,.12f,b.z,39);
            var f=Fish(t);
            float blend=.35f*(1-Ease(t,5.6f,8.3f))+.16f;
            float x=f.x+(b.x-f.x)*blend,y=f.y+(b.y+.069f-f.y)*blend,z=f.z+(b.z-f.z)*blend;
            return (x-1.72f,y-.22f,z-.35f,x,y,z,42);
        }
        // A single continuous swim curve, using the existing tested river turn.
        // The fish begins below the surface and turns once the bottle is nearby.
        public static (float x,float y,float z,float yaw) Fish(float t)
        {
            float u=.06f*t;
            // Smoothly accelerate through the cut, integrating the speed ramp.
            float d=Math.Max(0,t-5.6f);
            float ramp=Math.Min(d,.45f);
            u+=.088f*(ramp*ramp/(2*.45f)+Math.Max(0,d-.45f));
            var p=RiverMotion.Sample(0,u);
            return (-22.57f+p.x, -.55f+.015f*MathF.Sin(t*2.7f), -.12f+p.z,p.yaw);
        }
    }
}
