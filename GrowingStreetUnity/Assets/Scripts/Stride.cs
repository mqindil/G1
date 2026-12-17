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

        // A wide cruise band keeps walking easy to hold on a phone.
        public const float WalkRing=.755f;
        public static float Stick(float distance)
        {
            const float dead=.073f;
            if(distance<=dead) return 0;
            if(distance>=1) return 1;
            if(distance<=WalkRing) return (distance-dead)*.68f/(WalkRing-dead);
            return .68f+(distance-WalkRing)*.32f/(1-WalkRing);
        }

        public static float Speed(float input,bool carry)
        {
            float walk=2.12f*input;
            float run=Math.Max(0,(input-.68f)/.32f);
            return walk+(carry?-.09f:1.10f)*run*run*(3-2*run);
        }

        // Two footfalls per cycle. Lengthen the step while shortening support
        // time at a run, keeping the ankle inside the leg's reachable arc.
        public static float Cycle(float rate,float run)
        {
            float length=.492f+.608f*Math.Clamp(rate/1.42f,0,1)+.862f*run;
            return length*(.36f+.64f*Math.Clamp(rate/.54f,0,1));
        }

        // Blend distance under load, not the two stance percentages. The old
        // crossfade lengthened the planted step at jogging speed. Allow a
        // short double support when walking and a flight phase when running.
        public static float Stance(float run) => (.572f-.027f*run)/(1.10f+.862f*run);

        // Two equal compressions per cycle. Size the drop to the actual stride,
        // including short steps, instead of snapping down to the reach limit.
        public static float LoadHeight(float phase,float halfStride,float run,float effort,float rise)
        {
            float span=halfStride*effort;
            float dip=.628f-MathF.Sqrt(.625f*.625f-span*span);
            float contact=.5f+.5f*MathF.Cos(4*MathF.PI*(phase+.038f+.105f*run));
            float mid=.006f+.55f*dip+.003f*run;
            return .001f-effort*(mid+(dip+.005f-mid)*contact+.003f*(1-rise));
        }

        // Distance-linked arm and shoulder response. Preserve phase at both
        // contacts and damp the clip at small thumb deflections.
        public static float Pendulum(float phase,float left,float right)
        {
            float angle=(phase-.038f)*2*MathF.PI;
            return .74f*MathF.Cos(angle)+.13f*(left-right);
        }

        // An exponential response capped by a real acceleration in metres/s².
        // Evaluating the change in speed (not position) works at variable frame rates.
        public static float SpeedStep(float delta,float dt,bool braking,bool reverse)
        {
            float limit=reverse?22:braking?16:10.8f;
            float rate=reverse?26:braking?20:12;
            return Math.Min(limit*dt,delta*(1-MathF.Exp(-dt*rate)));
        }

        public static float FollowLength(float current,float clear,float dt)
        {
            if(current<=0 || clear<current) return clear;
            return current+(clear-current)*(1-MathF.Exp(-dt*6.8f));
        }

        // The sole travels backwards at ground speed on either side of contact.
        // A cubic return matches that velocity at lift-off and landing.
        public static float Along(float phase,float stance)
        {
            if(phase<stance) return 1-2*phase/stance;
            float t=(phase-stance)/(1-stance);
            float tangent=-2*(1-stance)/stance;
            // A plain Hermite overshoots by 34% during a sprint and forces the
            // pelvis down to make the leg reach. Ease its tangent term only
            // in flight, retaining the exact ground velocity at both ends.
            float edge=1-2*t;
            float trim=Math.Clamp((.52f-stance)/.24f,0,1);
            float edge4=edge*edge*edge*edge;
            float blend=1-edge4*edge4;
            float gain=1-trim*blend*blend;
            return -1+2*t*t*(3-2*t)+tangent*t*(1-t)*edge*gain;
        }

        // Support points measured from the packed shoe soles (family.py), in
        // ankle space. Match the contact height to both the shoe and pitch.
        public static float AnkleHeight(float pitch,bool child)
        {
            float angle=pitch*(MathF.PI/180);
            float end=pitch>=0?(child?.12944f:.13994f):(child?-.05875f:-.0635f);
            return .091f*MathF.Cos(angle)+end*MathF.Sin(angle);
        }

        // Project both heel and toe against ascending world X. The same test
        // works when walking down backwards or pivoting on a step.
        public static float StairSupport(float ankle,float facingX,float scale,float run,float rise,int steps)
        {
            float high=ankle+Math.Max(.13f*facingX,-.059f*facingX)*scale;
            return MathF.Ceiling(Math.Clamp(.5f+high/run,0,1)*steps)*(rise/steps);
        }

        // Bridge the vertical discontinuity *before* the toe meets the
        // next riser. The envelope always contains the measured support.
        public static float StepEnvelope(float ankle,float facingX,float scale,float run,float rise,int steps,float swing)
        {
            float side=.049f*MathF.Sqrt(Math.Max(0,1-facingX*facingX))*scale;
            float x=ankle+side;
            float hard=StairSupport(x,facingX,scale,run,rise,steps);
            float d=run/steps;
            float ahead=StairSupport(x+.63f*d,facingX,scale,run,rise,steps);
            float edge=(hard/rise-.5f)*run;
            float toe=x+Math.Max(.13f*facingX,-.059f*facingX)*scale;
            float t=Math.Clamp(1-(edge-toe)/(.63f*d),0,1);
            return hard+(ahead-hard)*t*t*(3-2*t)*swing;
        }

        // Allow braking on the landing, before the controller touches the ramp.
        public static float ApproachLimit(float distance,float headingX)
        {
            float u=Math.Clamp((distance-.12f)/.54f,0,1);
            float limit=StairLimit(headingX);
            return limit+(3.22f-limit)*u*u*(3-2*u);
        }

        // Bound the whole near plane, including the corners on wide phones.
        public static float LensRadius(float near,float angle,float aspect)
        {
            float y=near*MathF.Tan(angle*MathF.PI/360);
            return MathF.Sqrt(near*near+y*y*(1+aspect*aspect))+.012f;
        }

        public static float StairLimit(float headingX) => .65f+.066f*Math.Clamp(-headingX,0,1);
        public static float Settle(float previous,float support,float dt) =>
            Math.Max(support,previous-1.55f*dt);

        public static float Lift(float swing,float clip,float run)
        {
            if(swing<=0 || swing>=1) return 0;
            float bell=4*swing*(1-swing);
            return bell*bell*(.047f+.042f*run+clip*(.023f+.043f*run));
        }
    }
}
