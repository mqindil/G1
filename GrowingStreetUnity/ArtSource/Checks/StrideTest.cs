using System;
using GrowingStreet;
class Verify
{
    static void ApproachTests()
    {
        const float w=GardenReach.HalfWidth,d=GardenReach.HalfDepth;
        if(!GardenReach.InReach(0,d+.278f,false) || !GardenReach.InReach(w+.278f,0,false) ||
            GardenReach.InReach(w+.31f,d+.31f,false) || GardenReach.InReach(0,1.15f,false) ||
            !GardenReach.InReach(0,.49f,true) || GardenReach.InReach(0,-.49f,true) ||
            GardenReach.InReach(.5f,.6f,true)) throw new Exception("Reach");
        int cases=0;
        foreach(int fps in new[]{24,30,60,90,120})
        foreach(bool fill in new[]{false,true})
        {
            float distance=fill?2.1f:1.9f;
            float target=fill?.49f:.91f;
            for(int t=0;t<fps;t++)
            {
                distance-=GardenReach.ApproachSpeed(distance,fill)/fps;
                if(distance<target-.00001f) throw new Exception("Overshoot");
            }
            if(!GardenReach.InReach(0,distance,fill)) throw new Exception("Short approach");
        }
        for(int a=0;a<360;a++)
        for(int b=0;b<360;b+=15)
        foreach(float step in new[]{-.31f,0,.31f})
        {
            float nx=MathF.Cos(a*MathF.PI/180), nz=MathF.Sin(a*MathF.PI/180);
            float fx=MathF.Cos(b*MathF.PI/180), fz=MathF.Sin(b*MathF.PI/180);
            float lip=Math.Min(w/Math.Abs(nx),d/Math.Abs(nz));
            float x=nx*(lip+.246f)+step*fx, z=nz*(lip+.246f)+step*fz;
            GardenReach.ClearSole(ref x,ref z,fx,fz,1);
            foreach(float toe in new[]{-.063f,.15f})
            foreach(float side in new[]{-.055f,.055f})
                if(Math.Abs(x+fx*toe-fz*side)<w && Math.Abs(z+fz*toe+fx*side)<d)
                    throw new Exception("Shoe inside bed");
            cases++;
        }
        Console.WriteLine($"Reach, approach and {cases} shoe placements passed.");
    }

    static void LunchTests()
    {
        int wins=0;
        for(int i=0;i<3;i++)
        for(int j=0;j<3;j++)
        {
            var box=new LunchRound();
            box.Choose(-1); box.Choose(3); box.Open(); box.Next();
            if(box.AtBreak || box.Trip!=0 || box.Complete) throw new Exception("Skip");
            foreach(int slot in new[]{i,j})
            {
                int trip=box.Trip;
                box.Choose(slot); box.Open(); box.Choose((slot+1)%3);
                if(box.Selection!=slot || box.Left<0 || box.Packed.Count!=box.Need+box.Left ||
                    box.Clean!=(box.Left==0 && !box.Packed.Bag)) throw new Exception("Waste");
                bool advance=box.Clean;
                if(box.Complete) wins++;
                box.Next();
                if(box.Trip!=Math.Min(1,trip+(advance?1:0)) || box.AtBreak!=box.Complete)
                    throw new Exception("Retry");
            }
        }
        if(wins!=1) throw new Exception("Lunch paths");
        Console.WriteLine("9 lunch paths, retry, selection lock and completion passed");
    }

    static void Main()
    {
        LunchTests();
        foreach(float v in new[]{1.42f,3.22f})
        {
            float run=v>2?1:0;
            float steps=2*v/Stride.Cycle(v,run);
            if(steps<(run==0?2.3f:3f) || steps>(run==0?2.65f:3.5f)) throw new Exception("Cadence");
            Console.WriteLine($"{v} m/s gives {steps:f2} steps/s");
        }
        ApproachTests();
        if(Stride.Stick(.07f)!=0 || Stride.Stick(2)!=1 || Stride.Speed(Stride.Stick(Stride.WalkRing),false)>1.49f)
            throw new Exception("Walking range");
        const float h=.0005f;
        foreach(float run in new[]{0f,.5f,1f})
        {
            float support=Stride.Stance(run);
            float before=(Stride.Along(1,support)-Stride.Along(1-h,support))/h;
            float after=(Stride.Along(support+h,support)-Stride.Along(support,support))/h;
            if(Math.Abs(before+2/support)>.05f || Math.Abs(after+2/support)>.05f)
                throw new Exception("Sole velocity discontinuity");
        }
        int count=0;
        float discontinuity=0;
        foreach(bool loaded in new[]{true,false})
        {
            float previous=0;
            for(int step=0;step<=1000;step++){
                float speed=Stride.Speed(Stride.Stick(step*.001f),loaded);
                if(speed<previous || speed>(loaded?2.031f:3.221f)) throw new Exception("Non-monotone speed");
                previous=speed;
            }
        }
        for(int blend=0;blend<=20;blend++)
        {
            float run=blend/20f, stance=Stride.Stance(run);
            if(Stride.Cycle(3.22f,run)*stance>.61f) throw new Exception("Leg reach");
            var last=Stride.At(0,stance,run);
            for(int i=1;i<=1000;i++)
            {
                float p=i*.001f;
                var pose=Stride.At(p,stance,run);
                float lift=Stride.Lift(Math.Clamp((p-stance)/(1-stance),0,1),pose.lift,run);
                if(!float.IsFinite(lift)||lift<0||lift>.16f||p<=stance&&lift!=0) throw new Exception("contact error");
                discontinuity=Math.Max(discontinuity,Math.Abs(last.swing-pose.swing));
                last=pose;
                count++;
            }
            if(Math.Abs(last.swing-Stride.At(0,stance,run).swing)>.0001f) throw new Exception("loop");
        }
        Console.WriteLine($"Checked {count} samples. Peak swing delta per 1/1000 cycle {discontinuity:f3}");
    }
}
