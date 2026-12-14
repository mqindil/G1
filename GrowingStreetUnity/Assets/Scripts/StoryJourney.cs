using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        const string StoryKey="street.maadi.v1";
        Restoration story;
        bool onMission;
        TaskId Step=>story.task;
        Transform bedroomDoor;
        static readonly Vector3 Arrival=new(-2.05f,.024f,2.86f);
        static readonly Vector3 Kiosk=new(-5.15f,.024f,5.92f);
        static readonly Vector3 Plot=new(4.49f,0,8.38f);
        static readonly Vector3 Station=new(-2.84f,.024f,5.34f);
        static readonly Vector3 Pool=new(-2.62f,0,8.55f);
        static readonly Vector3[] Pieces={
            new(-2.36f,.024f,3.19f),new(.29f,.024f,3.89f),new(2.49f,.024f,3.57f),
            new(-4.48f,.024f,1.33f),new(-.67f,.024f,1.57f),new(2.93f,.024f,1.32f)
        };
        static readonly Vector3[] Services={
            new(-1.52f,.032f,-14.29f),new(-.57f,.032f,-14.29f),
            new(1.77f,0,-10.23f),new(-8.21f,.024f,4.92f)
        };
        static readonly Vector3 RiverView=new(-9.66f,.024f,-.40f);
        static readonly Vector3[] Lookouts={new(8.28f,.024f,3.25f),RiverView,
            new(0,.032f,-13.37f),RiverView};
        int piece;
        Vector3 Goal => Step switch
        {
            TaskId.Door=>Bedroom.Door, TaskId.Garden=>Arrival,
            TaskId.CleanKit or TaskId.PlantKit=>Kiosk,
            TaskId.Pickup=>Pieces[piece],
            TaskId.Sort or TaskId.Collection or TaskId.Choose=>Station,
            TaskId.Pool or TaskId.Pump=>Pool+new Vector3(1.21f,.024f,-.56f),
            TaskId.Fill=>Tap+Vector3.forward*.89f,
            TaskId.Home=>Bedroom.Origin+Vector3.forward*2.98f,
            TaskId.Sleep=>Bedroom.Bedside,
            TaskId.Travel=>story.ServiceRoute?Services[story.delivered]:Lookouts[story.delivered],
            _=>Plot+Vector3.back*1.16f
        };
        // The pin shows the garden from the start. The nearby action and
        // physical barrier stay on the door until the player opens it.
        Vector3 MapGoal=>Step==TaskId.Door?Arrival:Goal;
        static float Flat(Vector3 a,Vector3 b)
        {
            a.y=b.y=0;
            return Vector3.Distance(a,b);
        }
        bool AtGoal => Flat(hero.position,Goal)<(Step switch
        {
            TaskId.Door=>.81f,TaskId.Sleep=>.63f,TaskId.Pickup=>1.19f,
            TaskId.Dig or TaskId.Place or TaskId.Cover or TaskId.Irrigate or TaskId.Fill or TaskId.Visit=>.62f,
            TaskId.Travel when story.ServiceRoute=>.45f,
            TaskId.Garden=>1.56f, _=>.94f
        }) && !Physics.Linecast(hero.position+Vector3.up*.8f,Goal+Vector3.up*.8f,1,QueryTriggerInteraction.Ignore);

        static Restoration LoadStory()
        {
            foreach(string key in new[]{StoryKey,StoryKey+".previous"})
            {
                if(!PlayerPrefs.HasKey(key)) continue;
                try
                {
                    var state=JsonUtility.FromJson<Restoration>(PlayerPrefs.GetString(key));
                    if(state!=null && state.Valid()) return state;
                }
                catch(System.ArgumentException) { }
            }
            return new Restoration();
        }

        void Checkpoint(TaskId step,int input=-1)
        {
            if(!onMission || Step!=step || !story.Valid()) return;
            // The disk primary may be the corrupt record we just recovered from.
            string before=JsonUtility.ToJson(story);
            if(!story.Advance(step,input)) return;
            PersistStory(before);
            PlayerPrefs.Save();
            SyncStory();
            if(!story.Complete) RouteToGoal(true);
        }

        void LaterVisit(bool lunch)
        {
            if(duel || onMission || !story.Complete) return;
            string before=JsonUtility.ToJson(story);
            if(!story.MarkLaterVisit(lunch)) return;
            // Save() flushes story and the legacy harvest/lunch keys together.
            PersistStory(before);
            ShowTree();
            ShowResults();
        }

        void PersistStory(string before)
        {
            PlayerPrefs.SetString(StoryKey+".previous",before);
            PlayerPrefs.SetString(StoryKey,JsonUtility.ToJson(story));
            if(story.Complete)
            {
                finishedStages=Mathf.Max(1,finishedStages);
                PlayerPrefs.SetInt(CompletedKey,finishedStages);
            }
        }

        void SlideDoor(float amount)
        {
            bedroomDoor.localPosition=Bedroom.Origin+new Vector3(1.32f*amount,0,1.918f);
        }

        void SyncStory()
        {
            SlideDoor(Step==TaskId.Door?0:1);
            morning=0;
            SetDaylight(onMission && story.Night?.5f:0);
            SyncProps();
        }

        void StartStory()
        {
            Tool? selected=lobbyChoice;
            StartGarden();
            onMission=true;
            body.enabled=false;
            hero.position=Step switch
            {
                TaskId.Door or TaskId.Garden or TaskId.Visit=>Bedroom.Wake,
                TaskId.Home=>Plot+new Vector3(0,.045f,-1.16f),
                TaskId.Sleep=>Bedroom.Origin+new Vector3(0,.04f,1.34f),
                TaskId.Travel or TaskId.Choose=>Station+Vector3.up*.035f,
                _=>new Vector3(0,.05f,2.08f)
            };
            body.enabled=true;
            yaw=desiredYaw=0;
            hero.rotation=Quaternion.identity;
            Equip(selected.HasValue && CanEquip(selected.Value) ? selected.Value :
                Step is TaskId.Pickup or TaskId.Sort ? Tool.Grabber : Tool.Hand);
            SyncStory();
            RouteToGoal(true);
        }

        void StoryUpdate()
        {
            if(Time.time>=surveyAt) RouteToGoal(false);
            else startCell=route.Start(hero.position.x,hero.position.z);
            if(!AtGoal) return;
            if(Step is TaskId.Garden or TaskId.Home or TaskId.Visit or TaskId.Collection)
                UseStory();
        }

        void UseStory()
        {
            if(busy || mode!=ScreenMode.Play || !AtGoal) return;
            StartCoroutine(StoryAction(Step));
        }

        IEnumerator StoryAction(TaskId step)
        {
            busy=true;
            StopMoving();
            touchButtons.Clear();
            if(step==TaskId.Door)
            {
                for(float t=0;t<1;t+=Time.deltaTime*1.26f)
                {
                    SlideDoor(Ease(t,0,1));
                    yield return null;
                }
                Checkpoint(step);
            }
            else if(step==TaskId.Home) Checkpoint(step);
            else yield return GardenStory(step);
            busy=false;
        }

        readonly PatioRoute route=new();
        Collider[] fixtures;
        float surveyAt;
        int startCell=-1;
        Vector3 RoutePoint(int cell)=>new(PatioRoute.X(cell),.08f,PatioRoute.Z(cell));
        void RouteToGoal(bool focus)
        {
            surveyAt=Time.time+.42f;
            if(Step==TaskId.Pickup)
            {
                float min=float.MaxValue;
                for(int i=0;i<Pieces.Length;i++)
                {
                    float d=Flat(hero.position,Pieces[i]);
                    if(!story.Available(i) || d>=min) continue;
                    piece=i; min=d;
                }
            }
            Vector3 goal=MapGoal;
            Physics.SyncTransforms();
            route.Reset();
#if UNITY_6000_0_OR_NEWER
            fixtures??=Object.FindObjectsByType<Collider>(FindObjectsInactive.Include,FindObjectsSortMode.None);
#else
            fixtures??=Object.FindObjectsOfType<Collider>(true);
#endif
            foreach(var c in fixtures)
            {
                if(!c || !c.enabled || !c.gameObject.activeInHierarchy || c.isTrigger || c==body ||
                   (Step==TaskId.Door && c.transform.IsChildOf(bedroomDoor)) ||
                   c.transform.IsChildOf(gateLeft) || c.transform.IsChildOf(gateRight)) continue;
                Bounds b=c.bounds;
                if(b.max.y<.119f || b.min.y>1.51f) continue;
                route.Block(b.center.x,b.center.z,b.extents.x,b.extents.z);
            }
            // Gate opens on approach. Reserve the full swing on both sides.
            route.Block(-GateSpan,StreetDetails.GateZ-.48f,.056f,.49f);
            route.Block(GateSpan,StreetDetails.GateZ-.48f,.056f,.49f);
            route.Plan(goal.x,goal.z);
            startCell=route.Start(hero.position.x,hero.position.z);
            if(!focus) return;
            Vector3 to=LeadPoint()-hero.position;
            if(to.sqrMagnitude>.04f) desiredYaw=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;
            desiredPitch=first?15:18;
            if(Step==TaskId.Door) yaw=desiredYaw;
        }

        Vector3 LeadPoint()
        {
            if(Step==TaskId.Door) return Bedroom.Door;
            for(int n=startCell;n>=0 && route.Next(n)!=n;n=route.Next(n))
                if(Flat(hero.position,RoutePoint(n))>1.35f) return RoutePoint(n);
            return Goal;
        }
    }
}
