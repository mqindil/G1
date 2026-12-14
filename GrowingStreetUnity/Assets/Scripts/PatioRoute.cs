using System;

namespace GrowingStreet
{
    // Reverse flood on a 25 cm survey. Expand fixtures by the controller radius,
    // keep rounded corners, and never step diagonally through a narrow gap.
    sealed class PatioRoute
    {
        const int W=89, H=129, Size=W*H;
        readonly bool[] blocked=new bool[Size], planned=new bool[Size];
        int target=-2;
        readonly int[] next=new int[Size], queue=new int[Size];
        public static float X(int cell) => (cell%W-44)*.25f;
        public static float Z(int cell) => (cell/W-76)*.25f;
        static int Col(float x) => Math.Max(0,Math.Min(W-1,44+(int)Math.Round(x*4)));
        static int Row(float z) => Math.Max(0,Math.Min(H-1,76+(int)Math.Round(z*4)));
        public void Reset() => Array.Clear(blocked,0,Size);
        public void Block(float x,float z,float w,float d,float radius=.34f)
        {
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
    }
}
