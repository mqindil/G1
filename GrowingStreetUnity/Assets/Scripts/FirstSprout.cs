using System.Collections;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // These short activities share the enclosing action's checkpoint.
        // Quitting halfway through always resumes before the activity.
        enum DayPanel { None, Drain, Saeed, Omar, Order, Seeds, Water }
        DayPanel dayPanel;
        int sownMask,dayIndex,dayRevision,paintedDay;
        bool dayRetry,orderHint;
        static float HintWait(int grade)=>grade<=2?6f:grade<=4?12f:float.PositiveInfinity;
        float orderIdle;
        void TickOrderHint(float dt)
        {
            if(dayPanel!=DayPanel.Order || orderHint || dayRetry || applicationPaused) return;
            orderIdle+=dt;
            if(orderIdle<HintWait(confirmedGrade)) return;
            orderHint=true;
            dayRevision++;
        }
        static readonly string[] OrderKeys={"Loosen","MakeHole","PlantFig","HideRoots"};
        static readonly string[] SeedKeys={"BeansRow","RocketRow"};
        static readonly string[] WetKeys={"DryBed","AddWater","MoistBed","DrainBed"};
        static readonly int[] OrderSlots={2,0,3,1};
        string DayLine=>dayPanel switch
        {
            DayPanel.Drain=>dayRetry?"WaterBlocked":"LeakAlert",
            DayPanel.Saeed=>"SaeedChallenge",
            DayPanel.Omar=>"OmarPromise",
            DayPanel.Order=>dayRetry?"TryOrder":"NextPlantStep",
            DayPanel.Seeds=>sownMask==0?"SeedChoice":SeedKeys[sownMask==1?1:0],
            DayPanel.Water=>WetKeys[dayIndex],
            _=>null
        };

        // Aim across both furrows. The gameplay camera still owns the strokes.
        void FrameRows()=>Shot(Plot+new Vector3(-.47f,1.84f,-.52f),
            Plot+new Vector3(-.47f,.025f,.035f),52);

        IEnumerator DayPrompt(DayPanel panel)
        {
            sownMask=dayIndex=0;
            dayRetry=orderHint=false;
            orderIdle=0;
            bool frameRows=panel is DayPanel.Order or DayPanel.Seeds or DayPanel.Water;
            if(panel==DayPanel.Water) WaterView();
            else if(frameRows) FrameRows();
            dayPanel=panel;
            dayRevision++;
            touchButtons.Clear();
            buttons.Clear();
            try
            {
                while(dayPanel!=DayPanel.None)
                {
                    yield return null;
                    TickOrderHint(Time.deltaTime);
                }
            }
            finally
            {
                dayPanel=DayPanel.None;
                if(panel==DayPanel.Water) PreviewMoisture(0);
                if(frameRows) storyCamera=false;
                dayRevision++;
                touchButtons.Clear();
                buttons.Clear();
            }
        }

        void AnswerDay(int input)
        {
            if(applicationPaused || paintedDay!=dayRevision || dayPanel==DayPanel.None) return;
            dayRevision++;
            touchButtons.Clear();
            buttons.Clear();
            dayRetry=orderHint=false;
            orderIdle=0;
            switch(dayPanel)
            {
                case DayPanel.Drain:
                    if(input!=1) { dayRetry=true; return; }
                    break;
                case DayPanel.Order:
                    if(input!=dayIndex) { dayRetry=true; return; }
                    if(++dayIndex<OrderKeys.Length) return;
                    break;
                case DayPanel.Seeds:
                    if(input is <0 or >1 || (sownMask & (1<<input))!=0) return;
                    sownMask|=1<<input;
                    SyncRows(true,0,sownMask);
                    if(++dayIndex<2) return;
                    break;
                case DayPanel.Water:
                    // A dose changes the preview only. Commit water once, on stop.
                    if(dayIndex==3 || input==0)
                    {
                        dayIndex=dayIndex==3?1:dayIndex+1;
                        PreviewMoisture(dayIndex);
                        return;
                    }
                    if(dayIndex!=2) return;
                    break;
            }
            dayPanel=DayPanel.None;
        }

        Transform drainSet,drainValve,drainLeak,drainPlug;
        readonly Transform[] leakDrops=new Transform[3];
        void AnimateLeak(float now)
        {
            if(!drainLeak || !drainLeak.gameObject.activeInHierarchy) return;
            for(int i=0;i<leakDrops.Length;i++)
            {
                float f=reduceMotion?(i+.5f)/3:Mathf.Repeat(now*2.15f+i/3f,1);
                leakDrops[i].localPosition=new(.051f*f,-.258f*f*f,.021f*(i-1)*f);
            }
        }
        void SyncDrain()
        {
            bool show=onMission && story.drainLesson && Step>=TaskId.Garden && !duel;
            if(show && !drainSet)
            {
                drainSet=Group(transform,"Garden drain",Pool);
                var iron=new StreetMesh();
                iron.Board(0,.048f,0,.49f,.04f,.38f,"354448");
                for(int i=-4;i<=4;i++) iron.Board(i*.051f,.079f,0,.022f,.026f,.36f,"8B9B8B");
                foreach(int side in new[]{-1,1}) iron.Board(0,.079f,side*.18f,.49f,.028f,.03f,"849087");
                StreetMesh.Place(drainSet,OwnStationMesh(iron.Finish("Slotted drain")),Vector3.zero);
                drainPlug=Group(drainSet,"Trapped leaves",Vector3.zero);
                for(int i=0;i<6;i++)
                    Ball(drainPlug,"Leaf",new Vector3(.07f*(i%3-1),.105f+i*.004f,.08f*(i%2)-.04f),
                        new Vector3(.135f,.022f,.071f),i%2==0?"AF6539":"C39741").localRotation=Quaternion.Euler(0,i*59,0);
                var stem=new Vector3(-.37f,.35f,.15f);
                Rod(drainSet,stem-Vector3.up*.33f,stem,.035f,"346655");
                Rod(drainSet,stem,stem+Vector3.right*.19f,.033f,"B98A48");
                Rod(drainSet,stem,stem+Vector3.up*.055f,.02f,"936642");
                drainValve=Box(drainSet,"Valve handle",stem.x,.42f,stem.z,.21f,.039f,.063f,"CD5033");
                drainLeak=Group(drainSet,"Leak",stem+Vector3.right*.19f);
                Rod(drainLeak,Vector3.zero,new Vector3(.025f,-.27f,0),.013f,"88D9E5");
                for(int i=0;i<leakDrops.Length;i++)
                    leakDrops[i]=Ball(drainLeak,"Drip",Vector3.zero,new(.024f,.046f,.024f),"ADE6E0");
            }
            if(drainSet) drainSet.gameObject.SetActive(show);
        }

        // Spend the first third of the 14-second montage on emergence, then
        // turn the calendar faster. The date label uses this same clock.
        static float CropDay(float t)=>t<=.36f?t*(12f/.36f):12+72*Mathf.InverseLerp(.36f,1,t);

        // Half widths from petiole to tip. Each blade folds about a raised vein.
        static readonly float[] OvalEdge={.05f,.63f,.92f,1,.92f,.68f,.04f};
        static readonly float[] RocketEdge={.055f,.08f,.65f,.18f,.85f,.22f,.98f,.32f,.91f,1,.7f,.05f};
        static void Blade(StreetMesh m,Vector3 at,Vector3 axis,Vector3 wing,float[] shape,string green,string vein)
        {
            Color dark=ColorOf(green),light=ColorOf(vein);
            // Separate back vertices keep opposite normals from cancelling.
            for(int face=0;face<2;face++)
            {
                int start=m.Count;
                for(int j=0;j<shape.Length;j++)
                {
                    float t=(float)j/(shape.Length-1);
                    var arch=Vector3.up*(wing.magnitude*Mathf.Sin(t*Mathf.PI));
                    var p=at+axis*t+arch*.35f;
                    var spread=wing*shape[j];
                    m.Vertex(p-spread,face==0?Color.Lerp(dark,light,.16f*t):dark);
                    m.Vertex(p+arch*.19f,Color.Lerp(light,dark,face==0?.36f*t:.65f));
                    m.Vertex(p+spread,face==0?Color.Lerp(dark,light,.23f+.22f*t):dark);
                    if(j==0) continue;
                    for(int side=0;side<2;side++)
                    {
                        int k=start+(j-1)*3+side;
                        if(face==0) m.Quad(k,k+3,k+4,k+1);
                        else m.Quad(k+1,k+4,k+3,k);
                    }
                }
            }
        }

        static void Stem(StreetMesh m,Vector3 a,Vector3 b,float radius,string shade,string sun)
        {
            var q=Quaternion.FromToRotation(Vector3.up,b-a);
            for(int j=0;j<6;j++)
            {
                var d=q*Quaternion.Euler(0,j*60,0)*Vector3.right*radius;
                var e=q*Quaternion.Euler(0,j*60+60,0)*Vector3.right*radius;
                m.Panel(a+d,a+e,b+e*.73f,b+d*.73f,ColorOf(j<3?shade:sun));
            }
        }

        static void Crop(StreetMesh leaves,StreetMesh shoots,StreetMesh flowers,StreetMesh pods,Vector3 root,int i,bool fava)
        {
            var up=Vector3.up;
            var crown=root+up*(fava?.068f:.031f);
            Stem(shoots,root,crown,.005f,"60893A","98B840");
            for(int j=0;j<2;j++)
            {
                var q=Quaternion.Euler(0,117*i+180*j,0);
                Blade(shoots,crown,q*new Vector3(0,.02f,.038f),q*Vector3.right*.016f,OvalEdge,"81A943","C4D96B");
            }
            if(!fava)
            {
                for(int j=0;j<8;j++)
                {
                    var q=Quaternion.Euler(0,71*i+137.51f*j,0);
                    Blade(leaves,root,q*new Vector3(0,.039f+j*.013f,.157f-.01f*j),
                        q*Vector3.right*.032f,RocketEdge,j%2==0?"63952E":"80AC39","C0D967");
                }
                return;
            }
            // Paired oval leaflets leave the front of the raceme open.
            float h=.58f+.036f*(i%3);
            Stem(leaves,root,root+up*h,.017f,"487351","91AC69");
            for(int j=0;j<5;j++)
            {
                var fork=root+up*(h*(.23f+.183f*j));
                var q=Quaternion.Euler(0,((i+j)%3-1)*32,0);
                for(int side=-1;side<=1;side+=2)
                {
                    var tip=fork+q*new Vector3(.041f*side,.021f,.034f);
                    Stem(leaves,fork,tip,.006f,"597A4A","93A966");
                    Blade(leaves,tip,q*new Vector3(.071f*side,.054f,.047f),
                        q*new Vector3(.029f,0,-side*.044f),OvalEdge,j%2==0?"568565":"6E9779","BAD293");
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                var node=root+up*(h*(side<0?.53f:.81f));
                var basePoint=node+new Vector3(.038f*side,.025f+.023f*Mathf.Sin(4*i+side),side<0?-.154f:-.084f);
                Stem(flowers,node,basePoint,.008f,"64854D","9EBA79");
                // A broad standard, paired wings and a pale keel in three-quarter view.
                // Turn one wing away so only the near wing shows its dark marking.
                var turn=Quaternion.Euler(0,side*33+5*i,side*(14+i));
                Blade(flowers,basePoint,turn*new Vector3(0,.085f,.021f),
                    turn*Vector3.right*.048f,OvalEdge,"FFF7DD","FFFFFF");
                var wing=basePoint+Vector3.back*.01f;
                foreach(int sign in new[]{-1,1})
                    Blade(flowers,wing,turn*new Vector3(.046f*sign,.028f,-.039f),
                        turn*Vector3.up*.024f,OvalEdge,"FFF9E5","FFEDB9");
                Blade(flowers,wing+turn*new Vector3(.015f*side,.014f,-.026f),
                    turn*new Vector3(.021f*side,.009f,-.019f),turn*Vector3.up*.009f,OvalEdge,"44273B","291929");
                Blade(flowers,wing,turn*new Vector3(0,-.013f,-.056f),
                    turn*Vector3.right*.018f,OvalEdge,"F3DA91","FFFAE2");
                var neck=Vector3.Lerp(node,basePoint,.72f);
                neck+=new Vector3(.016f*side,.012f*Mathf.Sin(i),.009f*i);
                Stem(pods,node,neck,.007f,"486439","7D994A");
                BeanPod(pods,neck,side,.82f-.12f*Mathf.Sin(i+side));
            }
        }

        // One continuous skin, three seed bulges, lighter suture and a tapered beak.
        static void BeanPod(StreetMesh m,Vector3 basePoint,int side,float length)
        {
            int first=m.Count;
            const int steps=18,around=9;
            for(int j=0;j<=steps;j++)
            {
                float t=(float)j/steps;
                float bulge=Mathf.Sin(t*Mathf.PI);
                float r=(.0215f-.0036f*Mathf.Cos(t*6*Mathf.PI))*
                    Mathf.Min(1,.15f+6*t,.035f+4*(1-t));
                var p=basePoint+new Vector3(side*(.035f*bulge+.012f*t),-.192f*t*length,-.088f*t*length-.013f*bulge);
                for(int k=0;k<around;k++)
                {
                    float a=k*2*Mathf.PI/around;
                    var n=new Vector3(Mathf.Sin(a),.59f*Mathf.Cos(a),-.81f*Mathf.Cos(a));
                    m.Vertex(p+n*r,ColorOf(k==0?"ADB965":k<4?"83A550":k>6?"678B42":"426A42"));
                    if(j==0) continue;
                    int last=first+(j-1)*around, a0=last+k, a1=last+(k+1)%around;
                    m.Quad(a0,a1,a1+around,a0+around);
                }
            }
        }

        readonly Transform[] plantedRows=new Transform[2],rowLeaves=new Transform[2],rowShoots=new Transform[2];
        Transform favaFlowers,favaPods;
        void BuildRow(int row)
        {
            bool fava=row==0;
            var soil=new StreetMesh();
            var shoots=new StreetMesh();
            var leaves=new StreetMesh();
            var flowers=new StreetMesh();
            var pods=new StreetMesh();
            var offset=Plot+new Vector3(-.73f,.04f,.095f+row*.386f);
            for(int i=0;i<7;i++)
            {
                float x=.101f*(i-3);
                float left=x-.0505f;
                for(int band=0;band<10;band++)
                {
                    Vector3 Ridge(float u,int side)
                    {
                        float d=(side-5)*.2f;
                        float end=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.27f,.422f,Mathf.Abs(u)));
                        float y=.021f-.046f*d*d-.035f*end+.007f*Mathf.Cos(29*u+3*d)
                            +.005f*Mathf.Sin(34*u+side*13+row);
                        float width=.182f+.014f*Mathf.Sin(31*u+row)-.041f*end;
                        return new(u+.004f*Mathf.Sin(3*side),y,d*width+.008f*Mathf.Cos(18*u));
                    }
                    void Patch(float lo,float hi)
                    {
                        var tint=Color.Lerp(ColorOf("7D5033"),ColorOf("AD7147"),
                            .44f+.31f*Mathf.Sin(band*7+i*3+row)+.19f*Mathf.Abs(band-5)/5);
                        soil.Panel(Ridge(lo,band),Ridge(lo,band+1),Ridge(hi,band+1),Ridge(hi,band),tint);
                    }
                    Patch(left,left+.101f);
                    if(i==0) Patch(-.438f,left);
                    if(i==6) Patch(left+.101f,.438f);
                }
                // Small seed impressions remain in the furrow after covering.
                var spot=new Vector3(x,.021f+.007f*Mathf.Cos(29*x),.009f*Mathf.Sin(i*5));
                Stem(soil,spot-Vector3.up*.004f,spot+Vector3.up*.005f,fava?.021f:.012f,"593821","AC7441");
                if(i%2==0) Crop(leaves,shoots,flowers,pods,new Vector3(x,0,spot.z),i,fava);
            }
            var bed=plantedRows[row]=StreetMesh.Place(transform,OwnStationMesh(soil.Finish(fava?"Fava":"Rocket")),offset);
            Transform Layer(StreetMesh m,string label)=>StreetMesh.Place(bed,OwnStationMesh(m.Finish(label)),Vector3.up*.013f);
            rowShoots[row]=Layer(shoots,"First shoots");
            rowLeaves[row]=Layer(leaves,fava?"Paired leaflets":"Rocket rosettes");
            if(fava)
            {
                favaFlowers=Layer(flowers,"Spotted fava blossoms");
                favaPods=Layer(pods,"Filling pods");
            }
        }

        void SyncRows(bool show,float time,int mask=3)
        {
            float days=CropDay(time);
            for(int row=0;row<2;row++)
            {
                bool active=show && (mask & (1<<row))!=0 && onMission;
                if(active && !plantedRows[row]) BuildRow(row);
                if(!plantedRows[row]) continue;
                plantedRows[row].gameObject.SetActive(active);
                if(!active) continue;
                bool fava=row==0;
                float emergence=fava?10:4;
                float firstLeaf=fava?15:8;
                float growth=Ease(days,firstLeaf,fava?58:27);
                var shoot=rowShoots[row];
                shoot.gameObject.SetActive(days>=emergence && days<firstLeaf);
                float rise=Mathf.InverseLerp(emergence,firstLeaf,days);
                float scale=reduceMotion?Ease(rise,0,1):1-Mathf.Exp(-5*rise)*Mathf.Cos(7*rise);
                shoot.localScale=new Vector3(1,.24f+.76f*scale,1);
                rowLeaves[row].gameObject.SetActive(days>=firstLeaf);
                // Preserve seed spacing as stems rise instead of scaling the whole bed to its centre.
                float height=Mathf.Lerp(fava?.15f:.35f,1,growth);
                rowLeaves[row].localScale=new Vector3(1,height,Mathf.Lerp(.49f,1,growth));
                if(fava)
                {
                    favaFlowers.gameObject.SetActive(days>=51 && days<68);
                    favaPods.gameObject.SetActive(days>=68);
                }
            }
        }
    }
}
