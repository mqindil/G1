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
            new(-2.71f,.024f,3.62f),new(.29f,.024f,4.42f),new(2.58f,.024f,3.38f),
            new(-4.48f,.024f,2.09f),new(-.67f,.024f,1.57f),new(1.03f,.024f,2.91f)
        };
        static readonly Vector3[] Services={
            new(-1.52f,.032f,-14.29f),new(-.57f,.032f,-14.29f),
            new(1.77f,0,-10.23f),new(-8.21f,.024f,4.92f)
        };
        static readonly Vector3 RiverView=new(-9.66f,.024f,-.40f);
        static readonly Vector3[] Lookouts={new(8.28f,.024f,3.25f),RiverView,
            new(0,.032f,-13.37f),RiverView};
        int piece=-1;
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
        Vector3 MarkerAnchor=>Step switch
        {
            TaskId.Door=>Bedroom.Origin+Vector3.forward*1.918f,
            TaskId.Sleep=>Bedroom.Bed,
            TaskId.CleanKit or TaskId.PlantKit=>Kiosk+Vector3.forward*.68f,
            TaskId.Pool or TaskId.Pump=>Pool+Vector3.back*.912f,
            TaskId.Fill=>Tap,
            TaskId.Sort or TaskId.Collection or TaskId.Choose=>Bay(1),
            TaskId.Dig or TaskId.Place or TaskId.Cover or TaskId.Irrigate or TaskId.Visit=>Plot,
            _=>Goal
        };
        bool AtGoal => Mathf.Abs(hero.position.y-Goal.y)<.48f && Flat(hero.position,Goal)<(Step switch
        {
            TaskId.Door=>.81f,TaskId.Sleep=>.63f,TaskId.Pickup=>1.08f,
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
                TaskId.Door or TaskId.Visit=>Bedroom.Wake,
                TaskId.Garden=>Bedroom.Door,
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

        Transform destination;
        void UpdateDestination()
        {
            bool visible=!busy && mode==ScreenMode.Play &&
                (onMission ? !story.Complete && !AtGoal : marketTrip ? !AtStand : !AtGardenPin && (!AtStand || !MarketReady));
            if(visible && !destination)
            {
                var arrow=new StreetMesh();
                for(int i=0;i<8;i++)
                {
                    var a=Quaternion.Euler(0,i*45,0)*Vector3.forward;
                    var b=Quaternion.Euler(0,(i+1)*45,0)*Vector3.forward;
                    var crown=Vector3.up*.29f;
                    var gold=ColorOf(i%2==0?"FFB12B":"FFE182");
                    arrow.Triangle(Vector3.zero,b*.20f+crown,a*.20f+crown,gold);
                    arrow.Panel(a*.083f+crown,b*.083f+crown,b*.083f+Vector3.up*.51f,a*.083f+Vector3.up*.51f,gold);
                    arrow.Triangle(crown,a*.20f+crown,b*.20f+crown,ColorOf("FFF4C8"));
                }
                destination=StreetMesh.Place(transform,arrow.Finish("Mission destination"),Vector3.zero);
            }
            if(!destination) return;
            if(destination.gameObject.activeSelf!=visible) destination.gameObject.SetActive(visible);
            if(!visible) return;
            if(onMission) destination.position=MarkerAnchor+Vector3.up*(Step==TaskId.Pickup?.48f:1.17f);
            else if(marketTrip) destination.position=StreetDetails.Stand+Vector3.up*1.61f;
            else destination.position=GardenPin;
            destination.rotation=Quaternion.Euler(0,Time.time*38,0);
        }

        void StoryUpdate()
        {
            if(Time.time>=surveyAt) RouteToGoal(false);
            else if(houseCount==0 && Step!=TaskId.Sleep) startCell=route.Start(hero.position.x,hero.position.z);
            if(!AtGoal) return;
            if(Step is TaskId.Garden or TaskId.Home or TaskId.Visit or TaskId.Collection)
                UseStory();
        }

        int NearbyScrap()
        {
            if(Step!=TaskId.Pickup) return -1;
            int candidate=-1;
            float nearest=1.08f;
            for(int i=0;i<Pieces.Length;i++)
            {
                float distance=Flat(hero.position,Pieces[i]);
                if(!story.Available(i) || distance>=nearest) continue;
                candidate=i;
                nearest=distance;
            }
            return candidate;
        }

        void UseStory()
        {
            if(busy || mode!=ScreenMode.Play) return;
            // Walking past another piece never retargets the pin. Picking it explicitly does.
            int nearby=NearbyScrap();
            if(nearby>=0) piece=nearby;
            if(!AtGoal) return;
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
            if(Step==TaskId.Pickup && !story.Available(piece))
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
            UpdateHouseRoute();
            if(houseCount>0 || Step==TaskId.Sleep)
            {
                startCell=-1;
                if(focus)
                {
                    Vector3 direction=LeadPoint()-hero.position;
                    desiredYaw=Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg;
                    desiredPitch=18;
                    if(Step==TaskId.Door) yaw=desiredYaw;
                }
                return;
            }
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

        // The 2D courtyard grid cannot represent two floors at the same X/Z.
        // Connect its hall entrance to the two landings in walking order.
        static readonly Vector3 hallExit=Bedroom.Origin+new Vector3(-2.27f,0,-.06f);
        static readonly Vector3[] HouseLinks={
            Bedroom.Upstairs+new Vector3(2.27f,0,0),
            Bedroom.Upstairs+new Vector3(2.27f,0,Bedroom.FlightZ),
            Bedroom.Origin+new Vector3(-2.27f,0,Bedroom.FlightZ),
            hallExit
        };
        readonly Vector3[] housePath=new Vector3[6];
        int houseCount;

        void UpdateHouseRoute()
        {
            houseCount=0;
            var pos=hero.position-Bedroom.Origin;
            bool upstairs=pos.y>Bedroom.Rise*.5f;
            bool inStairwell=pos.z<-.65f && pos.z>-2 && Mathf.Abs(pos.x)<2.8f;
            bool ascending=Step==TaskId.Sleep;
            if(!inStairwell && upstairs==ascending) return;
            int begin=ascending?3:0;
            if(inStairwell)
            {
                if(ascending) begin=pos.x>2.09f?0:1;
                else begin=pos.x< -2.09f?3:2;
                // Round the railing before turning onto the flight.
                if(pos.z>-.99f && Mathf.Abs(pos.x)>2 && ascending!=upstairs)
                    begin=ascending?2:1;
            }
            else if(Mathf.Abs(hero.position.x-HouseLinks[begin].x)<.21f && pos.z<.21f) begin+=ascending?-1:1;
            for(int i=begin;i>=0 && i<4;i+=ascending?-1:1)
                housePath[houseCount++]=HouseLinks[i];
            if(ascending) housePath[houseCount++]=Bedroom.Bedside;
            else housePath[houseCount++]=Bedroom.Door;
        }

        Vector3 LeadPoint()
        {
            if(houseCount>0) return housePath[0];
            if(Step==TaskId.Door) return Bedroom.Door;
            for(int n=startCell;n>=0 && route.Next(n)!=n;n=route.Next(n))
                if(Flat(hero.position,RoutePoint(n))>1.35f) return RoutePoint(n);
            return Goal;
        }
    }
}
