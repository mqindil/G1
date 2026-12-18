using System;

namespace GrowingStreet
{
    // Distances are measured from the bed centre in the XZ plane.
    // The outer lip is wider than the block that supports the soil.
    static class GardenReach
    {
        public const float HalfWidth=.872f, HalfDepth=.646f;
        public const float ControllerRadius=.278f;
        public const float WorkShift=.007f;
        public const float HamzaScale=1.25f/1.5625f;
        // Art direction in metres, not a measurement of the player.
        public static float Crown(int grade)=>1.25f+.04f*(Math.Clamp(grade,1,6)-2);

        // Packed wrist 8, centre of the finger arc and shaft (metres).
        public const float SocketX=-.0395f, SocketY=-.0535f, SocketZ=.009f, GrabRadius=.0125f;
        public const float GripPitch=-79, NearRoll=-28;
        public const float FigHeight=.058f, ScoopLength=.433f, ScoopScale=.88f;
        public const float GroundLean=67, GroundDrop=.085f, GroundTilt=51;
        public const float PlantReach=.52f, StemGrip=.216f, GroundReach=.64f;

        // Pull soil from the loose mound to the outer edge of the root ball.
        // Practice uses player axes, the close-up uses the plot axes.
        public static (float right,float back) CoverEdge(float sweep,bool lesson)
            =>lesson?(.305f-.177f*sweep,.093f):(.216f-.104f*sweep,.122f-.022f*sweep);

        // Local to the trolley. Keep the two windings ahead of the coupling.
        // Paying out the tail must never pull the intake back through the motor.
        public const int HoseLinks=34;
        public static (float x,float y,float z) HoseJoint(int i,float extension,float depth)
        {
            if(i==0) return (.049f,.373f,.396f);
            const int lastTurn=25;
            if(i<=lastTurn)
            {
                float u=(i-1f)/(lastTurn-1);
                float angle=4*MathF.PI*u, radius=.162f*(1-extension);
                return (.049f+radius*MathF.Sin(angle),.373f+radius*(1-MathF.Cos(angle)),
                    .453f+.114f*u);
            }
            float along=(i-lastTurn)/(float)(HoseLinks-lastTurn);
            float paid=along*extension;
            float drop=Math.Min(1,paid/.35f);
            float y=.373f-.348f*drop*drop*(3-2*drop);
            // The mesh intake is 10 mm deeper than the rubber line.
            if(i==HoseLinks) y=Math.Max(y,.035f);
            return (.049f*(1-paid),y,.567f+.072f*along+(depth-.639f)*paid);
        }

        public const float BedTop=.319f;
        // A rounded capsule can roll over a lip even above stepOffset. Restrict
        // the requested displacement to the bed's near tangent plane before
        // the controller sweep. Keep tangential motion and all vertical motion.
        public static void AlongRim(float x,float z,ref float dx,ref float dz)
        {
            const float radius=ControllerRadius+.008f;
            float nx=x-Math.Clamp(x,-HalfWidth,HalfWidth);
            float nz=z-Math.Clamp(z,-HalfDepth,HalfDepth);
            float normal=nx*dx+nz*dz;
            if(normal>=0) return;
            float length=MathF.Sqrt(nx*nx+nz*nz);
            float excess=normal+length*Math.Max(0,length-radius);
            if(excess>=0 || length<.0001f) return;
            float scale=excess/(length*length);
            dx-=nx*scale;
            dz-=nz*scale;
        }

        // Optical centre to hand, in metres. A tall sapling needs a deeper
        // frame than a trowel. Insets are fractions of the whole display.
        public static (float x,float y,float depth) ViewGrip(float fov,float aspect,float inset,float fold,
            bool can,bool plant,bool grabber)
        {
            float depth=can?.69f-.20f*fold:plant?.76f:(grabber?.57f:.52f)-.20f*fold;
            float half=depth*MathF.Tan(fov*MathF.PI/360);
            float x=Math.Min(grabber?.235f:.245f,half*aspect*(.48f-2*Math.Clamp(inset,0,.15f)));
            float y=can?-.058f:plant?-.36f:grabber?-.47f:-.54f;
            return (x*(1-.24f*fold),half*(y+.16f*fold),depth);
        }

        static float LipDistanceSquared(float x,float z)
        {
            // The diagonal includes a rounded corner, not a second full radius.
            float ax=Math.Max(0,Math.Abs(x)-HalfWidth);
            float az=Math.Max(0,Math.Abs(z)-HalfDepth);
            return ax*ax+az*az;
        }

        // Project the rotated shoe footprint out of the stone rim. This also
        // guards the toe when the controller stops in the middle of a stride.
        public static void ClearSole(ref float x,ref float z,float fx,float fz,float scale,
            float halfWidth=HalfWidth,float halfDepth=HalfDepth)
        {
            float cx=x+.0435f*fx*scale, cz=z+.0435f*fz*scale;
            float dx=halfWidth+(.108f*Math.Abs(fx)+.055f*Math.Abs(fz)+.008f)*scale-Math.Abs(cx);
            float dz=halfDepth+(.108f*Math.Abs(fz)+.055f*Math.Abs(fx)+.008f)*scale-Math.Abs(cz);
            if(dx<=0 || dz<=0) return;
            if(dx<dz) x+=cx<0 ? -dx : dx;
            else z+=cz<0 ? -dz : dz;
        }

        public static bool InReach(float x,float z,bool fill)
        {
            if(fill) return z>=.075f && x*x+z*z<=.72f*.72f;
            // Check both the distance from the lip and the reach to the centre.
            const float margin=ControllerRadius+.103f;
            return LipDistanceSquared(x,z)<=margin*margin && x*x+z*z<=1.42f*1.42f;
        }

        public static float ApproachSpeed(float distance,bool fill,float workDistance=.91f)
        {
            float remaining=distance-(fill?.49f:workDistance);
            return Math.Min(2.05f,Math.Max(0,remaining*9));
        }
    }
}
