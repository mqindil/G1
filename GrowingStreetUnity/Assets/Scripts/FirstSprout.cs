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
        int dayIndex,dayRevision,paintedDay;
        bool dayRetry;
        static readonly string[] OrderKeys={"Loosen","MakeHole","PlantFig","HideRoots"};
        static readonly string[] SeedKeys={"BeansRow","RocketRow"};
        static readonly string[] WetKeys={"DryBed","AddWater","MoistBed","DrainBed"};
        static readonly int[] OrderSlots={2,0,3,1};
        string DayLine=>dayPanel switch
        {
            DayPanel.Drain=>dayRetry?"WaterBlocked":"LeakAlert",
            DayPanel.Saeed=>"SaeedChallenge",
            DayPanel.Omar=>"OmarPromise",
            DayPanel.Order=>dayRetry?"TryOrder":confirmedGrade<=2?OrderKeys[dayIndex]:"NextPlantStep",
            DayPanel.Seeds=>SeedKeys[dayIndex],
            DayPanel.Water=>WetKeys[dayIndex],
            _=>null
        };

        // Aim across both furrows. The gameplay camera still owns the strokes.
        void FrameRows()=>Shot(Plot+new Vector3(-.47f,1.84f,-.52f),
            Plot+new Vector3(-.47f,.025f,.035f),52);

        IEnumerator DayPrompt(DayPanel panel)
        {
            dayIndex=0;
            dayRetry=false;
            bool frameRows=panel is DayPanel.Order or DayPanel.Seeds or DayPanel.Water;
            if(frameRows) FrameRows();
            dayPanel=panel;
            dayRevision++;
            touchButtons.Clear();
            buttons.Clear();
            try
            {
                while(dayPanel!=DayPanel.None) yield return null;
            }
            finally
            {
                dayPanel=DayPanel.None;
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
            dayRetry=false;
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
                    if(input!=dayIndex) return;
                    SyncRows(true,0,dayIndex+1);
                    if(++dayIndex<2) return;
                    break;
                case DayPanel.Water:
                    // A dose changes the preview only. Commit water once, on stop.
                    if(dayIndex==3) { dayIndex=1; return; }
                    if(input==0) { dayIndex++; return; }
                    if(dayIndex!=2) return;
                    break;
            }
            dayPanel=DayPanel.None;
        }

        Transform drainSet,drainValve,drainLeak,drainPlug;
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
                for(int i=0;i<3;i++)
                    Ball(drainLeak,"Spray",new(.025f*i,-.24f,.027f*(i-1)),new(.019f,.04f,.019f),"ADE6E0");
            }
            if(drainSet) drainSet.gameObject.SetActive(show);
        }

        readonly Transform[] plantedRows=new Transform[2],rowLeaves=new Transform[2];
        void SyncRows(bool show,float time,int count=2)
        {
            for(int row=0;row<2;row++)
            {
                bool active=show && row<count && onMission;
                if(active && !plantedRows[row])
                {
                    var soil=new StreetMesh();
                    var sprouts=new StreetMesh();
                    var offset=Plot+new Vector3(-.73f,.04f,.095f+row*.386f);
                    for(int i=0;i<7;i++)
                    {
                        float x=.101f*(i-3);
                        float left=x-.051f;
                        for(int band=0;band<4;band++)
                        {
                            Vector3 Ridge(float u,int side)
                            {
                                float d=(side-2)*.5f;
                                return new(u,.034f*(1-d*d)-.013f+.007f*Mathf.Cos(29*u),d*(.141f+.012f*Mathf.Sin(34*u)));
                            }
                            var a=Ridge(left,band);
                            var b=Ridge(left+.102f,band);
                            soil.Panel(a,Ridge(left,band+1),Ridge(left+.102f,band+1),b,
                                ColorOf(band==1?"94613F":band==2?"805233":"603F2C"));
                        }
                        float height=row==0?.29f+.03f*(i%3):.072f;
                        sprouts.Board(x,height/2,0,.015f,height,.015f,"66844A");
                        for(int j=0;j<7;j++)
                        {
                            float angle=137*i+109*j;
                            var rot=Quaternion.Euler(0,angle,0);
                            var a=new Vector3(x,height*(row==0?.33f+.10f*j:.15f),0);
                            var axis=rot*new Vector3(.108f,.046f+.014f*(j%4),0);
                            var wing=rot*Vector3.forward*.041f;
                            var mid=a+axis*.55f;
                            Color32 tint=ColorOf((i+j)%2==0?"73AA50":"91BC57");
                            var crest=mid+Vector3.up*.018f;
                            sprouts.Panel(a,mid+wing,a+axis,crest,tint);
                            sprouts.Panel(a,crest,a+axis,mid-wing,ColorOf(row==0?"54833F":"74A942"));
                            sprouts.Panel(a,crest,a+axis,mid+wing,tint);
                            sprouts.Panel(a,mid-wing,a+axis,crest,tint);
                        }
                    }
                    plantedRows[row]=StreetMesh.Place(transform,OwnStationMesh(soil.Finish(row==0?"Fava":"Rocket")),offset);
                    rowLeaves[row]=StreetMesh.Place(plantedRows[row],OwnStationMesh(sprouts.Finish("New growth")),Vector3.up*.018f);
                }
                if(!plantedRows[row]) continue;
                plantedRows[row].gameObject.SetActive(active);
                if(!active) continue;
                float growth=row==1?Ease(time,.04f,.43f):Ease(time,.21f,.95f);
                rowLeaves[row].gameObject.SetActive(growth>.01f);
                rowLeaves[row].localScale=Vector3.one*growth;
            }
        }
    }
}
