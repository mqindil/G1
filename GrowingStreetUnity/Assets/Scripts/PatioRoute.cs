using System;
using System.Collections.Generic;

namespace GrowingStreet
{
    // Reverse flood on a 25 cm survey. Expand fixtures by the controller radius,
    // keep rounded corners, and never step diagonally through a narrow gap.
    sealed class PatioRoute
    {
        public const float NearCurb=-12.38f, FarCurb=-17.58f, CrossZ=2.25f, HalfCross=1.24f;
        public const float GateZ=-.40f, MarketGateZ=-5.02f;
        const int W=129, H=129, Size=W*H;
        readonly bool[] blocked=new bool[Size], planned=new bool[Size];
        readonly List<(float x,float z,float w,float d)> footprints=new(128);
        int target=-2;
        readonly int[] next=new int[Size], queue=new int[Size];
        public static float X(int cell) => (cell%W-84)*.25f;
        public static float Z(int cell) => (cell/W-76)*.25f;
        static int Col(float x) => Math.Max(0,Math.Min(W-1,84+(int)Math.Round(x*4)));
        static int Row(float z) => Math.Max(0,Math.Min(H-1,76+(int)Math.Round(z*4)));
        public PatioRoute()=>Reset();
        public void Reset()
        {
            Array.Clear(blocked,0,Size);
            footprints.Clear();
            // Keep both vehicle lanes out of the survey except at the zebra.
            const float x=(NearCurb+FarCurb)*.5f,w=(NearCurb-FarCurb)*.5f;
            Block(x,CrossZ-HalfCross-11,w,11);
            Block(x,CrossZ+HalfCross+6,w,6);
        }

        // Continue along a sidewalk while traffic clears. Within the road the
        // only playable strip is the raised crossing between the guard returns.
        public static void Crossing(float x,float z,ref float dx,ref float dz,bool clear)
        {
            const float limit=HalfCross-.34f;
            bool inside=x<NearCurb && x>FarCurb;
            bool entering=x+dx<NearCurb && x+dx>FarCurb;
            if(!inside && !entering) return;
            if(!inside && (!clear || Math.Abs(z-CrossZ)>limit))
            {
                dx=(x>=NearCurb?NearCurb:FarCurb)-x;
                return;
            }
            dz=Math.Clamp(z+dz,CrossZ-limit,CrossZ+limit)-z;
        }
        // Stand clear of the two interaction circles. Follow the same legal
        // crossing strip as the player, including when traffic is clearing.
        public const float WaitX=-11.55f, WaitZ=3.10f, QuayX=-18.87f, QuayZ=1.26f;
        public static float CompanionFloor(float x,float z)
        {
            if(x<=FarCurb) return .098f;
            if(x<NearCurb) return .052f;
            if(x<=-10.97f) return .072f;
            return x<=-10.63f && Math.Abs(z-GateZ)<.97f?.056f:.024f;
        }

        public bool CompanionStep(float x,float z,float gx,float gz,float dt,bool clear,out float dx,out float dz)
        {
            dx=dz=0;
            int cell=Start(x,z);
            if(cell<0) return false;
            int turn=FirstTurn(cell,x,z);
            if(turn<0) return false;
            bool last=Next(cell)==cell;
            dx=(last?gx:X(turn))-x;
            dz=(last?gz:Z(turn))-z;
            float distance=MathF.Sqrt(dx*dx+dz*dz);
            float scale=Math.Min(1,1.24f*Math.Clamp(dt,0,.08f)/Math.Max(.001f,distance));
            dx*=scale;
            dz*=scale;
            Crossing(x,z,ref dx,ref dz,clear);
            return dx*dx+dz*dz>.0000001f;
        }

        public void Block(float x,float z,float w,float d,float radius=.34f)
        {
            footprints.Add((x,z,w,d));
            int right=Col(x+w+radius), top=Row(z+d+radius);
            for(int r=Row(z-d-radius);r<=top;r++)
                for(int c=Col(x-w-radius);c<=right;c++)
                {
                    int i=r*W+c;
                    float a=Math.Max(0,Math.Abs(X(i)-x)-w);
                    float b=Math.Max(0,Math.Abs(Z(i)-z)-d);
                    if(a*a+b*b<=radius*radius) blocked[i]=true;
                }
        }

        int Closest(float x,float z,bool reachable)
        {
            int best=-1;
            float distance=1.25f*1.25f;
            for(int r=Row(z-1.25f);r<=Row(z+1.25f);r++)
                for(int c=Col(x-1.25f);c<=Col(x+1.25f);c++)
                {
                    int i=r*W+c;
                    if(blocked[i] || reachable && next[i]<0) continue;
                    float a=X(i)-x,b=Z(i)-z,sq=a*a+b*b;
                    if(sq>=distance) continue;
                    distance=sq;
                    best=i;
                }
            return best;
        }

        // Keep the reverse field as the player moves. Rebuild only when the
        // destination cell or actual expanded obstacle footprint changes.
        public bool Plan(float x,float z)
        {
            int end=Closest(x,z,false);
            if(end==target && blocked.AsSpan().SequenceEqual(planned)) return false;
            Array.Copy(blocked,planned,Size);
            target=end;
            Array.Fill(next,-1);
            if(end<0) return true;
            next[end]=end;
            queue[0]=end;
            int n=1;
            for(int head=0;head<n;head++)
            {
                int a=queue[head];
                if(a%W==0 || a%W==W-1 || a<W || a>=Size-W) continue;
                for(int y=-1;y<=1;y++)
                    for(int dx=-1;dx<=1;dx++)
                    {
                        int b=a+y*W+dx;
                        if(next[b]>=0 || blocked[b] || blocked[a+dx] || blocked[a+y*W]) continue;
                        next[b]=a;
                        queue[n++]=b;
                    }
            }
            return true;
        }
        public int Start(float x,float z)=>Closest(x,z,true);
        public int Next(int cell)=>next[cell];

        // Walk every grid square touched by a shortcut, including both side
        // squares at exact corners. The survey already includes capsule width.
        bool Visible(int start,int end)
        {
            int dx=end%W-start%W,dz=end/W-start/W;
            int sx=Math.Sign(dx),sz=Math.Sign(dz)*W;
            int w=Math.Abs(dx),h=Math.Abs(dz),x=0,z=0;
            while(x<w || z<h)
            {
                int compare=(1+2*x)*h-(1+2*z)*w;
                if(compare==0 && (blocked[start+sx] || blocked[start+sz])) return false;
                if(compare<=0) { start+=sx; x++; }
                if(compare>=0) { start+=sz; z++; }
                if(blocked[start]) return false;
            }
            return true;
        }

        // The nearest cell can lie up to 17.7 cm from the feet. A shortcut
        // starting there can cut a pump corner when taken from the true pose.
        // Test the swept disc from the continuous position before omitting
        // the centre. Keep the existing flood and never displace the player.
        public int FirstTurn(int cell,float x,float z)
        {
            if(cell<0 || next[cell]<0) return -1;
            int far=Straight(cell);
            if(far==cell || Clear(x,z,far)) return far;
            return far!=next[cell] && Clear(x,z,next[cell])?next[cell]:cell;
        }

        bool Clear(float x,float z,int end)
        {
            const float pad=GardenReach.ControllerRadius+.025f;
            float dx=X(end)-x,dz=Z(end)-z;
            float length=MathF.Sqrt(dx*dx+dz*dz);
            foreach(var f in footprints)
            {
                float a=x-f.x,b=z-f.z;
                if(Math.Abs(a+dx*.5f)>f.w+pad+Math.Abs(dx)*.5f ||
                   Math.Abs(b+dz*.5f)>f.d+pad+Math.Abs(dz)*.5f) continue;
                // Endpoint separation along the nearest face or corner.
                float u=a-Math.Clamp(a,-f.w,f.w),v=b-Math.Clamp(b,-f.d,f.d);
                if(u*dx+v*dz>=0 && (u!=0 || v!=0)) continue;
                u=a+dx-Math.Clamp(a+dx,-f.w,f.w);
                v=b+dz-Math.Clamp(b+dz,-f.d,f.d);
                if(u*dx+v*dz<=0 && u*u+v*v>=pad*pad) continue;
                // The nearest point is between the endpoints. Project the
                // expanded footprint onto the segment's perpendicular.
                if(Math.Abs(a*dz-b*dx)<f.w*Math.Abs(dz)+f.d*Math.Abs(dx)+pad*length)
                    return false;
            }
            return true;
        }

        public int Straight(int cell)
        {
            int far=next[cell],probe=far;
            for(int i=1;i<28 && probe!=next[probe];i++)
            {
                probe=next[probe];
                // An unblocked grid line can still graze an open gate
                // between cells. Check the actual capsule corridor too.
                if(Visible(cell,probe) && Clear(X(cell),Z(cell),probe)) far=probe;
            }
            return far;
        }
    }
}
