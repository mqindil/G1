using System;

namespace GrowingStreet
{
    // Distance drives phase. Speed changes blend the two clips at the same
    // foot contact, so transitioning to a run cannot restart either foot.
    static partial class Stride
    {
        public readonly struct Pose
        {
            public readonly float swing, elbow, lift, pitch, rise;
            public Pose(float swing,float elbow,float lift,float pitch,float rise)
            {
                this.swing=swing;
                this.elbow=elbow;
                this.lift=lift;
                this.pitch=pitch;
                this.rise=rise;
            }
            public Pose Blend(Pose b,float t) => new(
                swing+(b.swing-swing)*t,elbow+(b.elbow-elbow)*t,
                lift+(b.lift-lift)*t,pitch+(b.pitch-pitch)*t,rise+(b.rise-rise)*t);
        }

        static Pose Sample(Pose[] table,float unit)
        {
            float t=unit*table.Length;
            int i=(int)t;
            return table[i%table.Length].Blend(table[(i+1)%table.Length],t-i);
        }

        public static Pose At(float p,float stance,float run)
        {
            float unit=.5f*(p<stance?p/stance:1+(p-stance)/(1-stance));
            return Sample(Walk,unit).Blend(Sample(Run,unit),run);
        }

        public static float Speed(float input,bool carry)
        {
            // A continuous slope through the walk/run transition.
            float sprint=Math.Max(0,(input-.64f)/.36f);
            return 2.17f*input+1.05f*sprint*sprint-(carry?1.19f*sprint*sprint:0);
        }

        public static float Lift(float swing,float clip,float run)
        {
            if(swing<=0 || swing>=1) return 0;
            float bell=4*swing*(1-swing);
            return bell*(.054f+.038f*run+clip*(.024f+.042f*run));
        }
    }
}
