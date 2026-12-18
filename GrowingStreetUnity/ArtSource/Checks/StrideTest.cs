using System;
using System.IO;
using System.IO.Compression;
using GrowingStreet;
using V3=System.Numerics.Vector3;
using Q=System.Numerics.Quaternion;
class Verify
{
    // Replay full-depth dig, cover and release in body space from the packed
    // rig. Unity still owns the collision sweep, limb solver and interpolation.
    static void GroundContact(V3[] rig,int grade)
    {
        const float rad=MathF.PI/180;
        var lean=Q.CreateFromYawPitchRoll(-15*rad,GardenReach.GroundLean*rad,-4*rad);
        var scale=GardenReach.Crown(grade)/1.5625f;
        var shoulder=V3.UnitY*.024f+scale*(rig[1]+new V3(-.021f,.001f-.187f-GardenReach.GroundDrop,GardenReach.WorkShift)
            +V3.Transform(rig[6]-rig[1],lean));
        var arm=scale*(V3.Distance(rig[6],rig[7])+V3.Distance(rig[7],rig[8]));
        var wrist=new V3(-GardenReach.SocketX,-GardenReach.SocketY,-GardenReach.SocketZ);
        var tilt=Q.CreateFromAxisAngle(V3.UnitX,GardenReach.GroundTilt*rad);
        var lever=V3.Transform(wrist-V3.UnitZ*(GardenReach.ScoopLength*GardenReach.ScoopScale),tilt);
        float longest=0;
        foreach(float distance in new[]{.46f,GardenReach.GroundReach,GardenReach.GroundReach+.08f})
        foreach(bool dig in new[]{true,false})
        for(int i=0;i<=100;i++)
        {
            float t=i*.01f;
            var edge=GardenReach.CoverEdge(t,false);
            var tip=new V3(dig?.034f:edge.right,GardenReach.FigHeight-(dig?.034f:.021f),
                distance-(dig?.017f+.105f*t:edge.back));
            longest=MathF.Max(longest,V3.Distance(shoulder,tip+lever));
        }
        var stem=new V3(0,GardenReach.FigHeight+GardenReach.StemGrip,GardenReach.PlantReach+.04f);
        var place=V3.Distance(shoulder,stem+wrist);
        Console.WriteLine($"Ground reach • 606 strokes {longest:F4} m max, release {place:F4} m, arm {arm:F4} m");
        if(MathF.Max(longest,place)>arm-.001f) throw new Exception("Ground work exceeds right arm");
    }

    static void ApproachTests()
    {
        const float w=GardenReach.HalfWidth,d=GardenReach.HalfDepth;
        int edges=0;
        foreach(int rate in new[]{24,30,60,90,120})
        for(int a=0;a<360;a++)
        {
            float angle=a*MathF.PI/180;
            float x=MathF.Sin(angle)*1.64f,z=MathF.Cos(angle)*1.64f;
            for(int i=0;i<rate;i++)
            {
                float dx=-MathF.Sin(angle)*3.22f/rate,dz=-MathF.Cos(angle)*3.22f/rate;
                float before=dx*dx+dz*dz;
                GardenReach.AlongRim(x,z,ref dx,ref dz);
                x+=dx; z+=dz;
                float rx=Math.Max(0,Math.Abs(x)-w),rz=Math.Max(0,Math.Abs(z)-d);
                if(rx*rx+rz*rz<.2859f*.2859f || dx*dx+dz*dz>before+.00001f)
                    throw new Exception("Crossed planter rim or injected motion");
                edges++;
            }
        }
        Console.WriteLine($"{edges} planter approach sweeps passed from 360 directions at five rates");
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
        foreach(var (width,depth) in new[]{(w,d),(.416f,.355f),(.67f,.144f),(.67f,.215f),(1.38f,.49f)})
        for(int a=0;a<360;a++)
        for(int b=0;b<360;b+=15)
        foreach(float step in new[]{-.31f,0,.31f})
        {
            float nx=MathF.Cos(a*MathF.PI/180), nz=MathF.Sin(a*MathF.PI/180);
            float fx=MathF.Cos(b*MathF.PI/180), fz=MathF.Sin(b*MathF.PI/180);
            float lip=Math.Min(width/Math.Abs(nx),depth/Math.Abs(nz));
            float x=nx*(lip+.246f)+step*fx, z=nz*(lip+.246f)+step*fz;
            GardenReach.ClearSole(ref x,ref z,fx,fz,1,width,depth);
            foreach(float toe in new[]{-.063f,.15f})
            foreach(float side in new[]{-.055f,.055f})
                if(Math.Abs(x+fx*toe-fz*side)<width && Math.Abs(z+fz*toe+fx*side)<depth)
                    throw new Exception("Shoe inside fixture");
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

    static void ResponseTests()
    {
        foreach(float aspect in new[]{1.33f,1.778f,2.22f,2.4f})
        foreach(float fov in new[]{43f,57f,60f,70f})
        {
            float y=.065f*MathF.Tan(fov*MathF.PI/360);
            float corner=new V3(y*aspect,y,.065f).Length();
            if(Stride.LensRadius(.065f,fov,aspect)<corner+.011f) throw new Exception("Lens corner");
        }
        foreach(int hz in new[]{24,30,60,90,120})
        {
            float dt=1f/hz;
            foreach(float direction in new[]{-1f,1f})
            {
                float remaining=.8f, approach=3.22f;
                while(remaining>0)
                {
                    float limit=Stride.ApproachLimit(remaining,direction);
                    approach-=Stride.SpeedStep(Math.Max(0,approach-limit),dt,true,false);
                    remaining-=approach*dt;
                }
                if(approach>Stride.StairLimit(direction)+.14f) throw new Exception("Landing approach "+approach);
            }
            float v=0, reach=Stride.FollowLength(0,3.32f,dt);
            if(reach!=3.32f) throw new Exception("Camera start");
            float stop=0;
            foreach(float goal in new[]{1.42f,3.22f,0,-1.42f,1.42f})
            {
                for(int i=0;i<hz;i++)
                {
                    bool reverse=v*goal<0;
                    bool slow=Math.Abs(v)>Math.Abs(goal);
                    float step=Stride.SpeedStep(Math.Abs(goal-v),dt,slow,reverse);
                    if(step<0 || step>Math.Abs(goal-v) || step>(reverse?22:slow?16:10.8f)*dt+.0001f)
                        throw new Exception("Acceleration envelope");
                    v+=Math.Sign(goal-v)*step;
                    if(goal==0) stop+=Math.Abs(v)*dt;
                }
                if(Math.Abs(v-goal)>.001f) throw new Exception("Speed did not settle");
            }
            if(stop<.22f || stop>.38f) throw new Exception("Brake distance");
            reach=Stride.FollowLength(reach,.43f,dt);
            if(reach>.43f) throw new Exception("Obstructed lens");
            for(int i=0;i<hz;i++)
            {
                float next=Stride.FollowLength(reach,3.32f,dt);
                if(next<reach || next>3.32f) throw new Exception("Camera overshoot");
                reach=next;
            }
            if(reach<3.31f) throw new Exception("Camera recovery");
            for(int i=0;i<=hz;i++)
            {
                float t=i*dt;
                if(Math.Abs(Stride.Pendulum(t,.1f,.2f)-Stride.Pendulum(t+1,.1f,.2f))>.00001f)
                    throw new Exception("Arm loop");
            }
        }
        Console.WriteLine("Walk, run, brake, reverse, shoulder loop and boom passed at 24/30/60/90/120 Hz");
    }

    // Read the installed family meshes, independent of any Blender dependencies.
    // Find the lowest sole vertex around its actual ankle at each test angle.
    // Sample the production triangles in right wrist bind space. Small
    // contacts are desirable, a shaft passing through the palm is not.
    static void GripTest(string directory)
    {
        using var raw=File.OpenRead(Path.Combine(directory,"Hamza.bytes"));
        using var zip=new GZipStream(raw,CompressionMode.Decompress);
        using var reader=new BinaryReader(new BufferedStream(zip));
        if(reader.ReadUInt32()!=0x3153474f || reader.ReadUInt16()!=15) throw new Exception("Hand rig");
        int n=reader.ReadUInt16(), indices=reader.ReadInt32();
        var joints=new V3[15];
        var pivot=V3.Zero;
        for(int bone=0;bone<15;bone++)
        {
            var point=new System.Numerics.Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
            joints[bone]=point;
            if(bone==8) pivot=point;
        }
        for(int grade=1;grade<=6;grade++)
        {
            if(MathF.Abs(GardenReach.Crown(grade)-(1.21f+.04f*(grade-1)))>.0001f)
                throw new Exception("Pupil growth");
            GroundContact(joints,grade);
        }
        var points=new System.Numerics.Vector3[n];
        var rigid=new bool[n];
        for(int i=0;i<n;i++)
        {
            points[i]=new System.Numerics.Vector3(reader.ReadInt16(),reader.ReadInt16(),reader.ReadInt16())/16000-pivot;
            for(int j=0;j<11;j++) reader.ReadByte();
            int a=reader.ReadByte(),b=reader.ReadByte(),weight=reader.ReadByte();
            rigid[i]=a==8 && weight==0 || b==8 && weight==255;
        }
        var wrist=Q.CreateFromYawPitchRoll(0,GardenReach.GripPitch*MathF.PI/180,GardenReach.NearRoll*MathF.PI/180);
        var axis=V3.Normalize(new V3(0,.131f,.025f));
        if(V3.Dot(axis,V3.Transform(V3.UnitZ,wrist))<.9999f) throw new Exception("Tilted handle leaves palm");
        int total=0,touch=0,old=0,sectors=0;
        for(int i=0;i<indices;i+=3)
        {
            int a=reader.ReadUInt16(),b=reader.ReadUInt16(),c=reader.ReadUInt16();
            if(!rigid[a] || !rigid[b] || !rigid[c]) continue;
            for(int u=0;u<=4;u++)
            for(int v=0;v<=4-u;v++)
            {
                var pos=(points[a]*u+points[b]*v+points[c]*(4-u-v))*.25f;
                float x=pos.X-GardenReach.SocketX,y=pos.Y-GardenReach.SocketY;
                float r=MathF.Sqrt(x*x+y*y);
                if(r<GardenReach.GrabRadius-.0025f) throw new Exception("Shaft penetrates palm");
                if(r<GardenReach.GrabRadius) touch++;
                if(r<GardenReach.GrabRadius+.0035f)
                    sectors|=1<<(int)((MathF.Atan2(y,x)+MathF.PI)*4/MathF.PI);
                if((pos.X+.031f)*(pos.X+.031f)+(pos.Y+.056f)*(pos.Y+.056f)<.033f*.033f) old++;
                total++;
            }
        }
        if(total<5000 || touch==0 || touch>total*.03f || (sectors&255)!=255)
            throw new Exception("Missing finger contact or poor shaft fit");
        Console.WriteLine($"Packed grip samples inside shaft {old} before, {touch} after / {total}, 8 contact sectors");
    }

    static void FootwearTests(string directory)
    {
        int cases=0;
        foreach(string name in new[]{"Hamza","Omar","Grandma","Grandpa","Vendor","Walker"})
        {
            using var raw=File.OpenRead(Path.Combine(directory,name+".bytes"));
            using var zip=new GZipStream(raw,CompressionMode.Decompress);
            using var reader=new BinaryReader(new BufferedStream(zip,32768));
            if(reader.ReadUInt32()!=0x3153474f || reader.ReadUInt16()!=15)
                throw new Exception("Unexpected rig for "+name);
            int size=reader.ReadUInt16();
            reader.ReadInt32();
            float[] ankleY=new float[15], ankleZ=new float[15];
            for(int j=0;j<15;j++)
            {
                reader.ReadSingle();
                ankleY[j]=reader.ReadSingle();
                ankleZ[j]=reader.ReadSingle();
            }
            var soles=new System.Collections.Generic.List<(int bone,float y,float z)>();
            for(int j=0;j<size;j++)
            {
                reader.ReadInt16();
                float y=reader.ReadInt16()/16000f, z=reader.ReadInt16()/16000f;
                for(int k=0;k<11;k++) reader.ReadByte();
                int bone=reader.ReadByte();
                reader.ReadUInt16();
                if(bone==11 || bone==14)
                    soles.Add((bone,y-ankleY[bone],z-ankleZ[bone]));
            }
            foreach(int foot in new[]{11,14})
            for(int i=-60;i<=136;i++)
            {
                float degrees=i*.25f;
                float radians=degrees*MathF.PI/180;
                float low=float.MaxValue;
                foreach(var v in soles)
                    if(v.bone==foot)
                        low=Math.Min(low,v.y*MathF.Cos(radians)-v.z*MathF.Sin(radians));
                float h=Stride.AnkleHeight(degrees,name=="Hamza" || name=="Omar");
                if(Math.Abs(low+h)>.00005f) throw new Exception("Sole mismatch "+name);
                cases++;
            }
        }
        Console.WriteLine($"{cases} packed shoe angle checks passed");
    }

    static void GaitTests()
    {
        if(Stride.Stance(0)<=.5f || Stride.Stance(1)>=.5f) throw new Exception("Support phases");
        int cases=0;
        for(int mix=0;mix<=20;mix++)
        {
            float run=mix/20f, stance=Stride.Stance(run);
            float half=Stride.Cycle(1.42f+1.8f*run,run)*stance*.5f;
            for(int i=0;i<500;i++)
            {
                float p=i/1000f;
                var a=Stride.At(p,stance,run);
                var b=Stride.At(p+.5f,stance,run);
                float rise=(a.rise+b.rise)*.5f;
                float hip=Stride.LoadHeight(p,half,run,1,rise);
                float next=Stride.LoadHeight(p+.5f,half,run,1,rise);
                if(Math.Abs(hip-next)>.00001f || hip<-.095f || hip>.002f ||
                    Math.Abs(Stride.Pendulum(p,a.swing,b.swing)+Stride.Pendulum(p+.5f,b.swing,a.swing))>.00001f)
                    throw new Exception("Uneven gait");
                if(p+.001f<stance)
                {
                    float slip=half*(Stride.Along(p+.001f,stance)-Stride.Along(p,stance))+.002f*half/stance;
                    if(Math.Abs(slip)>.000001f) throw new Exception("Foot slide during support");
                }
                cases++;
            }
        }
        Console.WriteLine($"{cases} paired hip, shoulder and planted-step samples passed");
    }

    // Bound the entire working end by its nearest horizontal projection
    // toward the root centre. This also covers the faces between vertices.
    static void CoverClearance(string directory)
    {
        using var file=File.OpenRead(Path.Combine(directory,"Boulevard.bytes"));
        using var zip=new GZipStream(file,CompressionMode.Decompress);
        using var data=new BinaryReader(new BufferedStream(zip));
        if(data.ReadUInt32()!=0x3144414D) throw new Exception("Boulevard format");
        int count=data.ReadUInt16();
        for(int part=0;part<count;part++)
        {
            string name=data.ReadString();
            int size=data.ReadUInt16(), indices=data.ReadInt32();
            if(name!="Scoop")
            {
                data.ReadBytes(12*size+2*indices);
                continue;
            }
            var blade=new System.Collections.Generic.List<V3>();
            for(int i=0;i<size;i++)
            {
                var v=new V3(data.ReadInt16(),data.ReadInt16(),data.ReadInt16())*.00025f;
                data.ReadBytes(6);
                if(v.Z>=.147f) blade.Add((v-V3.UnitZ*GardenReach.ScoopLength)*GardenReach.ScoopScale);
            }
            if(blade.Count==0) throw new Exception("Missing trowel blade");
            float clearance=float.MaxValue;
            foreach(bool lesson in new[]{true,false})
            for(int tilt=lesson?19:8;tilt<=GardenReach.GroundTilt;tilt++)
            {
                var q=Q.CreateFromYawPitchRoll((lesson?-55:0)*MathF.PI/180,tilt*MathF.PI/180,0);
                // Both strokes approach monotonically. Project on the final radial axis.
                var edge=GardenReach.CoverEdge(1,lesson);
                var tip=new V3(edge.right,0,-edge.back);
                var radial=V3.Normalize(tip);
                foreach(var v in blade)
                    clearance=Math.Min(clearance,V3.Dot(tip+V3.Transform(v,q),radial)-.124f);
            }
            Console.WriteLine($"Cover clearance • {blade.Count} vertices, {clearance:F4} m minimum projected margin");
            if(clearance<=0) throw new Exception("Blade enters fig roots");
            return;
        }
        throw new Exception("Missing packed scoop");
    }

    static void PlasticFilm()
    {
        V3 previous=default, priorBottle=default;
        int[] count=new int[3];
        float fishMin=1, bottleMin=1, separation=float.MaxValue;
        for(int frame=0;frame<PlasticFilmTiming.Frames;frame++)
        {
            float t=PlasticFilmTiming.Seconds(frame);
            int cut=PlasticFilmTiming.Shot(frame);
            count[cut]++;
            var f=PlasticFilmTiming.Fish(t);
            var b=PlasticFilmTiming.Bottle(t);
            var c=PlasticFilmTiming.Camera(cut,t);
            V3 fish=new(f.x,f.y,f.z), bottle=new(b.x,b.y+.069f,b.z);
            V3 eye=new(c.x,c.y,c.z), aim=new(c.ax,c.ay,c.az);
            var forward=V3.Normalize(aim-eye);
            var right=V3.Normalize(V3.Cross(V3.UnitY,forward));
            var up=V3.Cross(forward,right);
            float field=MathF.Tan(c.fov*MathF.PI/360);
            (float x,float y,float scale) Project(V3 p)
            {
                var d=p-eye;
                float depth=V3.Dot(d,forward);
                if(depth<.035f) throw new Exception("Target behind preview camera");
                float vertical=depth*field;
                return (V3.Dot(d,right)/(vertical*16/9),V3.Dot(d,up)/vertical,1/(2*vertical));
            }
            if(frame>0 && (V3.Distance(fish,previous)>.026f || V3.Distance(bottle,priorBottle)>.061f))
                throw new Exception("Preview motion discontinuity");
            previous=fish;
            priorBottle=bottle;
            if(fish.Y+.09f>=PlasticFilmTiming.Surface || fish.X> -20.9f || bottle.X> -20.9f)
                throw new Exception("Fish or bottle intersects bank or fish breaches surface");
            separation=Math.Min(separation,V3.Distance(fish,bottle));
            if(cut==1 && frame>=90)
            {
                var p=Project(bottle);
                // The early drop deliberately enters at the top of the shot.
                if(Math.Abs(p.x)>.75f || Math.Abs(p.y)>.85f && frame>=108)
                    throw new Exception("Bottle contact off screen");
                bottleMin=Math.Min(bottleMin,.136f*p.scale);
            }
            if(cut==2)
            {
                if(eye.Y>=PlasticFilmTiming.Surface-.1f) throw new Exception("Underwater camera above surface");
                var p=Project(fish);
                if(Math.Abs(p.x)>.72f || Math.Abs(p.y)>.72f)
                    throw new Exception("Fish off screen");
                fishMin=Math.Min(fishMin,.18f*p.scale);
                if(frame<210)
                {
                    var q=Project(bottle);
                    if(Math.Abs(q.x)>.8f || Math.Abs(q.y)>.8f)
                        throw new Exception("Cause absent from underwater opening");
                }
            }
        }
        if(count[0]!=78 || count[1]!=90 || count[2]!=132 || fishMin<.10f || bottleMin<.075f || separation<.32f)
            throw new Exception("Preview timing, target size or separation");
        Console.WriteLine($"Plastic film • 300 frames, fish {fishMin:P0}, bottle {bottleMin:P0} of image height (projected vertical diameters), separation {separation:F3} m");
    }

    static void RiverTurn()
    {
        float minimum=float.MaxValue;
        for(int frame=1;frame<=1000;frame++)
        for(int i=0;i<3;i++)
        {
            var a=RiverMotion.Sample(i,(frame-1)/1000f);
            var b=RiverMotion.Sample(i,frame/1000f);
            float angle=b.yaw*MathF.PI/180;
            float forward=(b.x-a.x)*MathF.Sin(angle)+(b.z-a.z)*MathF.Cos(angle);
            if(forward<.0012f || forward>.0025f || Math.Abs(b.yaw-a.yaw)>.55f)
                throw new Exception("Discontinuous or reversing fish");
            for(int j=0;j<i;j++)
            {
                var other=RiverMotion.Sample(j,frame/1000f);
                float dx=b.x-other.x,dz=b.z-other.z;
                minimum=Math.Min(minimum,MathF.Sqrt(dx*dx+dz*dz));
            }
        }
        Console.WriteLine($"3000 river motion steps, minimum centre spacing {minimum:F3} m");
        if(minimum<.55f) throw new Exception("Fish bodies overlap");
    }

    static void IntakeMotion()
    {
        float previous=0, shortest=float.MaxValue, longest=0;
        const float depth=2.45f;
        for(int frame=0;frame<=100;frame++)
        {
            float length=0;
            V3 last=default;
            for(int j=0;j<=GardenReach.HoseLinks;j++)
            {
                var p=GardenReach.HoseJoint(j,frame/100f,depth);
                var v=new V3(p.x,p.y,p.z);
                if(j>0)
                {
                    if(v.Z<=last.Z || v.Z<.449f || v.Y<.024f || Math.Abs(v.X)>.215f)
                        throw new Exception("Intake intersects trolley or lawn");
                    length+=V3.Distance(last,v);
                }
                last=v;
            }
            if(last.Z<=previous || last.Z<.63f || last.Y<.034f)
                throw new Exception("Intake head reversed or buried");
            if(frame==100 && V3.Distance(last,new V3(0,.035f,depth))>.0001f)
                throw new Exception("Intake missed pool");
            previous=last.Z;
            shortest=Math.Min(shortest,length);
            longest=Math.Max(longest,length);
        }
        Console.WriteLine($"101 hose samples, length {shortest:F3} to {longest:F3} m");
        if(longest>shortest*1.06f) throw new Exception("Hose stretched");
    }

    static void Main(string[] args)
    {
        IntakeMotion();
        if(args.Length==1 && args[0]=="--stations") { StationTest.Corner(); return; }
        RiverTurn();
        PlasticFilm();
        StoryTest.Run();
        if(args.Length>1) StoryTest.Routes(args[1]);
        int frames=0;
        foreach(float aspect in new[]{4f/3,16f/9,2f,20f/9})
        foreach(float cutout in new[]{0f,.06f,.11f})
        foreach(float fov in new[]{57f,58.2f})
        foreach(float fold in new[]{0f,.5f,1f})
        for(int tool=0;tool<4;tool++)
        {
            if(tool==2 && fold>0) continue;
            var grip=GardenReach.ViewGrip(fov,aspect,cutout,fold,tool==1,tool==2,tool==3);
            void Project(float x,float y,float z)
            {
                float half=(grip.depth+z)*MathF.Tan(fov*MathF.PI/360);
                float u=.5f+.5f*(grip.x+x)/(half*aspect);
                float v=.5f-.5f*(grip.y+y)/half;
                if(u<=.02f || u>=.98f-cutout || v<=.01f || v>=.99f)
                    throw new Exception($"Near tool {tool} offscreen {aspect}, {fold}, {u}, {v}");
            }
            Project(0,0,0);
            if(tool==2)
            {
                Project(0,.53f,.11f);
                Project(0,-.22f,-.04f);
            }
            else
            {
                float pitch=((tool==0?-13:tool==1?1:-9)-20*fold)*MathF.PI/180;
                float yaw=(-19-13*fold)*MathF.PI/180;
                if(tool==3)
                {
                    var pose=Q.CreateFromYawPitchRoll(yaw,pitch,-5*MathF.PI/180);
                    foreach(var point in new[]{new V3(0,-.082f,-.013f),new V3(0,.08f,.124f),
                        new V3(.13f,.018f,.75f),new V3(-.13f,.018f,.75f)})
                    {
                        var projected=V3.Transform(point,pose);
                        Project(projected.X,projected.Y,projected.Z);
                    }
                }
                float length=tool==0?.433f*.88f:tool==1?.4f*.84f:.79f;
                float y=tool==1?-.081f*.84f:0;
                float z=length*MathF.Cos(pitch)+y*MathF.Sin(pitch);
                Project(z*MathF.Sin(yaw),y*MathF.Cos(pitch)-length*MathF.Sin(pitch),z*MathF.Cos(yaw));
            }
            frames++;
        }
        Console.WriteLine($"{frames} landscape first-person grip and tip projections passed");
        if(args.Length>0) { FootwearTests(args[0]); GripTest(args[0]); CoverClearance(args[0]); }
        ResponseTests();
        GaitTests();
        LunchTests();
        foreach(float v in new[]{1.42f,3.22f})
        {
            float run=v>2?1:0;
            float steps=2*v/Stride.Cycle(v,run);
            if(steps<(run==0?2.3f:3f) || steps>(run==0?2.65f:3.5f)) throw new Exception("Cadence");
            Console.WriteLine($"{v} m/s gives {steps:f2} steps/s");
        }
        for(int direction=-1;direction<=1;direction++)
        for(int i=-2000;i<=2000;i++)
        {
            float x=i*.001f;
            float support=Stride.StairSupport(x,direction,1,3.6f,2.891f,17);
            foreach(float sole in new[]{-.05875f,.12944f})
            {
                float u=Math.Clamp((x+sole*direction+1.8f)/3.6f,0,1);
                if(support+.0001f<MathF.Ceiling(u*17)*2.891f/17 || support>2.892f)
                    throw new Exception("Tread intersects sole");
            }
        }
        Console.WriteLine("12003 ankle positions checked against both shoe endpoints on stairs");
        foreach(int fps in new[]{24,30,60,90,120})
        foreach(int direction in new[]{-1,1})
        {
            float dt=1f/fps, level=direction>0?0:2.891f;
            float speed=Stride.StairLimit(direction);
            if(direction<0 ? speed<=.65f || speed>.72f : speed!=.65f) throw new Exception("Stair limit");
            for(float d=-2.2f;d<2.2f;d+=speed*dt)
            {
                float x=d*direction;
                float hard=Stride.StairSupport(x,direction,1,3.6f,2.891f,17);
                float smooth=Stride.StepEnvelope(x,direction,1,3.6f,2.891f,17,1);
                float next=Stride.Settle(level,smooth,dt);
                if(next<hard-.0001f || level-next>1.56f*dt || next-level>1.6f*dt)
                    throw new Exception("Step support discontinuity");
                level=next;
            }
        }
        Console.WriteLine("Ascent and descent support envelopes passed at 24/30/60/90/120 Hz");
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
