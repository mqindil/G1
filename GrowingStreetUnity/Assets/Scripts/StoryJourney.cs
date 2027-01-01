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
        static readonly Vector3 Arrival=new(-2.87f,.024f,2.27f);
        static readonly Vector3 Kiosk=new(-5.15f,.024f,5.92f);
        // All surface contacts are relative to the same strip of bare soil.
        static readonly Vector3 SoilCentre=new(-.15f,0,4.11f);
        static Vector3 Plot=>SoilCentre+new Vector3(2f,0,.14f);
        static readonly Vector3 Station=new(-3.14f,.024f,5.71f);
        static Vector3 Pool=>SoilCentre+new Vector3(-.90f,0,.24f);
        static readonly Vector3[] Pieces={
            new(-2.88f,.034f,3.54f),new(.45f,.034f,4.72f),new(3.12f,.034f,4.07f),
            new(-2.55f,.034f,4.61f),new(.18f,.034f,2.84f),new(1.31f,.034f,5.41f)
        };
        static readonly Vector3[] Services={
            new(-1.52f,.032f,-14.29f),new(-.57f,.032f,-14.29f),
            new(1.77f,0,-10.23f),new(-8.21f,.024f,4.92f)
        };
        static readonly Vector3 RiverView=new(-19.46f,.098f,-.40f);
        static readonly Vector3[] Lookouts={new(-1.47f,.032f,-13.62f),RiverView,
            new(0,.032f,-13.37f),RiverView};
        int piece=-1;
        Vector3 Goal => Step switch
        {
            TaskId.Door=>Bedroom.Door, TaskId.Garden=>Arrival,
            TaskId.CleanKit or TaskId.PlantKit=>Kiosk,
            TaskId.Pickup=>Pieces[piece],
            TaskId.Sort or TaskId.Collection or TaskId.Choose=>Station,
            TaskId.Pump when story.waterPlan==1=>neighbours[2].position,
            TaskId.Pump when story.waterPlan==2=>RiverView,
            TaskId.Pool or TaskId.Pump=>Observer,
            TaskId.Fill=>Tap+Vector3.forward*.89f,
            TaskId.Home=>Bedroom.Origin+Vector3.forward*2.98f,
            TaskId.Sleep=>Bedroom.Bedside,
            TaskId.Travel=>story.ServiceRoute?Services[story.delivered]:Lookouts[story.delivered],
            _=>Plot+Vector3.back*.79f
        };
        static float Flat(Vector3 a,Vector3 b)
        {
            a.y=b.y=0;
            return Vector3.Distance(a,b);
        }
        Vector3 MarkerAnchor=>Step switch
        {
            TaskId.Door when Guide!=4 && onMission && hero.position.y>Bedroom.Rise-.18f=>HouseLinks[1],
            TaskId.Door when Guide!=4 && onMission && hero.position.y>.34f=>HouseLinks[2],
            TaskId.Door=>Bedroom.Origin+Vector3.forward*1.54f,
            TaskId.Sleep=>Bedroom.Bed,
            TaskId.CleanKit or TaskId.PlantKit=>Kiosk+Vector3.forward*.68f,
            TaskId.Pump when story.waterPlan is 1 or 2=>Goal,
            TaskId.Travel when story.ServiceRoute=>Desk(story.delivered),
            TaskId.Pool or TaskId.Pump=>Pool,
            TaskId.Fill=>Tap,
            TaskId.Sort or TaskId.Collection or TaskId.Choose=>Bay(1),
            TaskId.Dig or TaskId.Place or TaskId.Cover or TaskId.Irrigate or TaskId.Visit=>Plot,
            _=>Goal
        };
        bool AtGoal => Mathf.Abs(hero.position.y-Goal.y)<.48f && Flat(hero.position,Goal)<(Step switch
        {
            TaskId.Door=>.81f,TaskId.Sleep=>.63f,TaskId.Pickup=>1.08f,
            TaskId.Dig or TaskId.Place or TaskId.Cover or TaskId.Irrigate or TaskId.Fill or TaskId.Visit=>.62f,
            TaskId.Pump when story.waterPlan==1=>1.46f,
            TaskId.Pool or TaskId.Pump=>.52f,
            TaskId.Travel when story.ServiceRoute=>.45f,
            TaskId.Garden=>1.56f, _=>.94f
        }) && (Step==TaskId.Pump && story.waterPlan==1?
            ClearRequest():!Physics.Linecast(hero.position+Vector3.up*.8f,Goal+Vector3.up*.8f,1,QueryTriggerInteraction.Ignore));

        // Keep the last confirmed transition available to recovery even if the
        // platform rejects a write. Never serialize transient camera/gesture state.
        string pendingStory, pendingBackup;
        bool flushFailed;
        float retrySaveAt;

        static Restoration DecodeCheckpoint(string json)
        {
            if(string.IsNullOrWhiteSpace(json)) return null;
            // A partial object can deserialize to plausible defaults. Require
            // the original v1 core, but allow all later fields to be absent.
            foreach(string name in new[]{"version","task","sorted","delivered","carried","choice"})
                if(json.IndexOf("\""+name+"\"",System.StringComparison.Ordinal)<0) return null;
            try
            {
                var state=JsonUtility.FromJson<Restoration>(json);
                return state!=null && state.Valid()?state:null;
            }
            catch(System.ArgumentException) { return null; }
        }

        Restoration LoadStory()
        {
            return DecodeCheckpoint(pendingStory) ??
                DecodeCheckpoint(PlayerPrefs.GetString(StoryKey)) ??
                DecodeCheckpoint(PlayerPrefs.GetString(StoryKey+".previous")) ?? new Restoration();
        }

        void QueueStory(string before)
        {
            if(!story.Valid() || DecodeCheckpoint(before)==null)
                throw new System.InvalidOperationException("Invalid checkpoint transition");
            string next=JsonUtility.ToJson(story);
            if(DecodeCheckpoint(next)==null)
                throw new System.InvalidOperationException("Invalid checkpoint serialization");
            pendingBackup=before;
            pendingStory=next;
        }

        void FlushCheckpoint()
        {
            try
            {
                if(pendingStory!=null)
                {
                    PlayerPrefs.SetString(StoryKey+".previous",pendingBackup);
                    PlayerPrefs.SetString(StoryKey,pendingStory);
                    if(story.ReadyForNextLevel)
                    {
                        finishedStages=Mathf.Max(1,finishedStages);
                        PlayerPrefs.SetInt(CompletedKey,finishedStages);
                    }
                }
                PlayerPrefs.Save();
                pendingStory=pendingBackup=null;
                flushFailed=false;
            }
            catch(System.Exception error)
            {
                if(!flushFailed) Debug.LogException(error);
                flushFailed=true;
                retrySaveAt=Time.unscaledTime+2;
            }
        }

        void RetryCheckpoint(bool leaving)
        {
            if(flushFailed && (leaving || (Time.unscaledTime>=retrySaveAt && playback==null)))
                FlushCheckpoint();
        }

        void Checkpoint(TaskId step,int input=-1)
        {
            if(!onMission || Step!=step || !story.Valid()) return;
            // The disk primary may be the corrupt record we just recovered from.
            string before=JsonUtility.ToJson(story);
            if(!story.Advance(step,input)) return;
            PersistStory(before);
            SyncStory();
            if(!story.Complete) RouteToGoal(true);
        }

        void LaterVisit(bool lunch)
        {
            if(duel || onMission || !story.Complete) return;
            string before=JsonUtility.ToJson(story);
            if(!story.MarkLaterVisit(lunch)) return;
            // Save() flushes story and the legacy harvest/lunch keys together.
            QueueStory(before);
            ShowTree();
            ShowResults();
        }

        void PersistStory(string before)
        {
            QueueStory(before);
            FlushCheckpoint();
        }

        void SlideDoor(float amount)
        {
            bedroomDoor.localPosition=Bedroom.Origin+new Vector3(Bedroom.DoorTravel*amount,0,Bedroom.DoorTrack);
        }

        void SyncStory()
        {
            SlideDoor(Step==TaskId.Door?0:1);
            morning=0;
            SetDaylight(onMission && story.Night?.5f:0);
            SyncProps();
        }

        static readonly Vector3 GardenSpawn=new(0,.05f,2.08f);
        static readonly Vector3 MarketSpawn=new(0,.05f,-3.32f);
        // Preserve the v1 collection checkpoint. It belongs to the next
        // activity, so its empty delivery counter is not Day 1 progress.
        bool DayOneDone=>story!=null && story.drainLesson && Step==TaskId.Collection;
        static Vector3 GardenExit=>new(.31f,.055f,2.66f);
        void ReturnFromWeeks()
        {
            body.enabled=false;
            hero.SetPositionAndRotation(GardenExit,Quaternion.Euler(0,22,0));
            body.enabled=true;
            desiredYaw=yaw=22;
            desiredPitch=pitch=15;
            hamza.ResetSteps();
            ResetBoom();
            Physics.SyncTransforms();
            RouteToGoal(true);
        }
        float StoryYaw=>Step is TaskId.Door or TaskId.Visit?180:0;
        Vector3 StorySpawn=>Step switch
        {
            TaskId.Door or TaskId.Visit=>Bedroom.Wake,
            TaskId.Garden=>Bedroom.Door,
            TaskId.Home=>Plot+new Vector3(0,.045f,-.79f),
            TaskId.Sleep=>Bedroom.Origin+new Vector3(0,.04f,1.34f),
            TaskId.Pump=>Observer+Vector3.up*.035f,
            TaskId.Travel or TaskId.Choose or TaskId.Done=>Station+Vector3.up*.035f,
            _=>GardenSpawn
        };

        void StartStory()
        {
            framedGuide=-1;
            cartParked=cartMoving=returningAdult=false;
            adultSurvey=0;
            Tool? selected=lobbyChoice;
            StartGarden();
            ShowCrops(false);
            onMission=true;
            body.enabled=false;
            hero.position=StorySpawn;
            body.enabled=true;
            yaw=desiredYaw=StoryYaw;
            hero.rotation=Quaternion.Euler(0,yaw,0);
            Equip(selected.HasValue && CanEquip(selected.Value) ? selected.Value :
                Step is TaskId.Pickup or TaskId.Sort ? Tool.Grabber : Tool.Hand);
            SyncStory();
            if(DayOneDone) ReturnFromWeeks();
            RouteToGoal(true);
            if(story.pendingReview!=0) StartCoroutine(DecisionRun(ResumeReview()));
            else if(Guide==3) OpenInventory();
        }

        Transform destination;
        void UpdateDestination()
        {
            bool visible=!busy && mode==ScreenMode.Play && !Introducing && (Guide==0 || Guide>=4) &&
                (onMission ? !story.Complete : OnProjectRoute ? !AtProject : marketTrip ? !AtStand : !AtGardenPin && (!AtStand || !MarketReady));
            GroundRoute(visible);
            if(visible && onMission && Guide!=4 && AtGoal) visible=false;
            if(visible && !destination)
            {
                var arrow=new StreetMesh();
                // Extrude a single arrow. The broad face looks into the room.
                // A dark rim and solid sides keep the silhouette readable on turns.
                Vector2[] profile={ new(0,0),new(.19f,.203f),new(.078f,.203f),
                    new(.078f,.398f),new(-.078f,.398f),new(-.078f,.203f),new(-.19f,.203f) };
                Vector3 Vertex(int i,int side,bool inset)
                {
                    var pt=profile[i];
                    return new Vector3(pt.x*(inset?.81f:1),pt.y*(inset?.84f:1)+(inset?.032f:0),
                        side*(inset?.055f:.047f));
                }
                for(int i=0;i<7;i++)
                {
                    int j=(i+1)%7;
                    arrow.Panel(Vertex(i,-1,false),Vertex(j,-1,false),Vertex(j,1,false),Vertex(i,1,false),ColorOf("CF841D"));
                    for(int side=-1;side<=1;side+=2)
                    {
                        int a=side>0?i:j,b=side>0?j:i;
                        arrow.Panel(Vertex(a,side,false),Vertex(b,side,false),Vertex(b,side,true),Vertex(a,side,true),ColorOf("113F42"));
                    }
                }
                for(int s=-1;s<=1;s+=2)
                {
                    var face=ColorOf("FFDA63");
                    arrow.Triangle(Vertex(0,s,true),Vertex(s>0?1:6,s,true),Vertex(s>0?6:1,s,true),face);
                    arrow.Panel(Vertex(s>0?2:5,s,true),Vertex(s>0?3:4,s,true),
                        Vertex(s>0?4:3,s,true),Vertex(s>0?5:2,s,true),face);
                }
                destination=StreetMesh.Place(transform,arrow.Finish("Mission destination"),Vector3.zero);
                destination.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if(!destination) return;
            if(destination.gameObject.activeSelf!=visible) destination.gameObject.SetActive(visible);
            if(!visible) return;
            bool door=onMission && Step==TaskId.Door && (Guide==4 || hero.position.y<=.34f);
            if(onMission) destination.position=MarkerAnchor+Vector3.up*(door?2.06f:Step==TaskId.Pickup?.48f:
                Step==TaskId.Pump && story.waterPlan==1?1.86f:Step==TaskId.Door?.68f:1.17f);
            else if(marketTrip) destination.position=StreetDetails.Stand+Vector3.up*1.61f;
            else destination.position=GardenPin;
            float markerScale=door?1:Mathf.Clamp(Vector3.Distance(view.transform.position,destination.position)*.185f,.82f,1.4f);
            destination.localScale=Vector3.one*markerScale*(1+.023f*Mathf.Sin(Time.time*3.1f));
            // Face the current lens without moving the pin off the actual target.
            var sight=destination.position-view.transform.position;
            sight.y=0;
            if(sight.sqrMagnitude>.001f) destination.rotation=Quaternion.LookRotation(sight);
        }

        void StoryUpdate()
        {
            if(Step==TaskId.Pump && story.waterPlan==3) MoveAdult();
            if(Time.time>=surveyAt) RouteToGoal(false);
            else if(houseCount==0) startCell=route.Start(hero.position.x,hero.position.z);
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
            if(busy || mode!=ScreenMode.Play || Guide is >=1 and <=6 || Introducing) return;
            // Walking past another piece never retargets the pin. Picking it explicitly does.
            int nearby=NearbyScrap();
            if(nearby>=0) piece=nearby;
            if(!AtGoal) return;
            var action=StoryAction(Step);
            StartCoroutine(Step is TaskId.Pump or TaskId.Travel?DecisionRun(action):action);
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
        void Survey(PatioRoute grid,Transform except)
        {
            Physics.SyncTransforms();
            grid.Reset();
#if UNITY_6000_0_OR_NEWER
            fixtures??=Object.FindObjectsByType<Collider>(FindObjectsInactive.Include,FindObjectsSortMode.None);
#else
            fixtures??=Object.FindObjectsOfType<Collider>(true);
#endif
            foreach(var c in fixtures)
            {
                if(!c || !c.enabled || !c.gameObject.activeInHierarchy || c.isTrigger || c==body || (except && c.transform.IsChildOf(except)) ||
                   (Step==TaskId.Door && c.transform.IsChildOf(bedroomDoor)) ||
                   c.transform.IsChildOf(westLeft) || c.transform.IsChildOf(westRight) ||
                   c.transform.IsChildOf(gateLeft) || c.transform.IsChildOf(gateRight)) continue;
                Bounds b=c.bounds;
                if(b.max.y<.119f || b.min.y>1.51f) continue;
                grid.Block(b.center.x,b.center.z,b.extents.x,b.extents.z);
            }
            // Gate opens on approach. Reserve the full swing on both sides.
            for(int side=-1;side<=1;side+=2)
                grid.Block(-StreetDetails.EdgeX+.48f,PatioRoute.GateZ+side*GateSpan,.49f,.056f);
            grid.Block(-GateSpan,StreetDetails.GateZ-.48f,.056f,.49f);
            grid.Block(GateSpan,StreetDetails.GateZ-.48f,.056f,.49f);
        }

        void RouteToGoal(bool focus)
        {
            courseDirty=true;
            surveyAt=Time.time+.30f;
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
            Vector3 goal=Goal;
            UpdateHouseRoute();
            if(houseCount>0)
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
            Survey(route,null);
            if(Step==TaskId.Sleep) goal=hallExit;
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
        static readonly Vector3 hallExit=Bedroom.Origin+new Vector3(-2.56f,0,-.06f);
        static readonly Vector3[] HouseLinks={
            Bedroom.Upstairs+new Vector3(2.56f,0,-.38f),
            Bedroom.Upstairs+new Vector3(2.56f,0,Bedroom.FlightZ),
            Bedroom.Origin+new Vector3(-2.56f,0,Bedroom.FlightZ),
            hallExit
        };
        readonly Vector3[] housePath=new Vector3[14];
        int houseCount;

        void UpdateHouseRoute()
        {
            houseCount=0;
            var pos=hero.position-Bedroom.Origin;
            bool upstairs=pos.y>Bedroom.Rise*.5f;
            bool inStairwell=pos.z<Bedroom.FlightZ+.78f && pos.z>Bedroom.FlightZ-.78f && Mathf.Abs(pos.x)<3.96f;
            bool ascending=Step==TaskId.Sleep;
            void Upper(float x,float z)=>housePath[houseCount++]=Bedroom.Upstairs+new Vector3(x,0,z);
            if(upstairs && !inStairwell)
            {
                // Round the foot of the east-facing headboard along the
                // west aisle. Keep the first turn clear of the nightstands.
                if(pos.z>.18f && pos.x>0)
                {
                    if(pos.z>4.55f) Upper(1.98f,5.06f);
                    if(pos.z>3.32f)
                    {
                        if(pos.z>4.55f) Upper(1.98f,4.04f);
                        Upper(1.48f,4.04f);
                    }
                    if(pos.x>1.8f && pos.z<1.73f) Upper(1.98f,1.18f);
                    else if(pos.z>1.2f) Upper(1.48f,1.22f);
                    Upper(1.98f,.94f);
                    Upper(1.98f,-.38f);
                }
                if(ascending)
                {
                    if(pos.x>=0 || pos.z<.3f) Upper(-1.98f,-.38f);
                    else if(pos.z>4.55f) Upper(-1.98f,5.06f);
                    housePath[houseCount++]=Bedroom.Bedside;
                    return;
                }
                if(pos.z>.18f && pos.x<=0)
                {
                    if(pos.z>4.55f) Upper(-1.98f,5.06f);
                    Upper(-1.98f,-.38f);
                }
            }
            if(!upstairs && !inStairwell && !ascending) return;
            if(ascending && !inStairwell && !upstairs && Flat(hero.position,hallExit)>.51f &&
                !(Mathf.Abs(pos.x+2.56f)<.25f && pos.z<0))
                return;
            int begin=ascending?3:0;
            if(inStairwell)
            {
                if(ascending) begin=pos.x>2.09f?0:1;
                else begin=pos.x< -2.09f?3:2;
                // Round the railing before turning onto the flight.
                if(pos.z>Bedroom.FlightZ+.35f && Mathf.Abs(pos.x)>2 && ascending!=upstairs)
                    begin=ascending?2:1;
            }
            else if(Mathf.Abs(hero.position.x-HouseLinks[begin].x)<.21f && pos.z<.21f) begin+=ascending?-1:1;
            for(int i=begin;i>=0 && i<4;i+=ascending?-1:1)
                housePath[houseCount++]=HouseLinks[i];
            if(ascending) { Upper(-1.98f,-.38f); housePath[houseCount++]=Bedroom.Bedside; }
            else housePath[houseCount++]=Bedroom.Door;
        }

        Vector3 LeadPoint()
        {
            if(houseCount>0) return housePath[0];
            if(Step==TaskId.Door && startCell<0) return Bedroom.Door;
            int turn=route.FirstTurn(startCell,hero.position.x,hero.position.z);
            if(turn>=0 && Flat(hero.position,RoutePoint(turn))>.08f) return RoutePoint(turn);
            return Goal;
        }
    }
}
