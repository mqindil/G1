using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame : MonoBehaviour
    {
        enum ScreenMode { Language, Home, Map, Play, Inventory, Pass, Results, Journal, GardenMap, Pause, Lunch, Sorting, Decision, Challenge }
        enum Tool { Trowel, Seed, Can, Hand, Grabber, Sapling }
        enum Act { Dig, Sow, Cover, Fill, Water, Harvest }
        static readonly Vector3[] Beds = { new(-2.7f, 0, 0), Vector3.zero, new(2.7f, 0, 0) };
        static Vector3 Tap => StreetDetails.WaterPoint;
        Transform cropGarden;
        void ShowCrops(bool enabled)
        {
            cropGarden.gameObject.SetActive(enabled);
            hamza.RaisedBeds=enabled;
        }

        readonly Transform[] bedRoots = new Transform[3];
        Transform hero, hand, held, scenery;
        FamilyRig hamza;
        Transform basket, basketGrip;
        BoxCollider basketCollider;
        bool carrying;
        static readonly Vector3 BasketHome = new(2.25f, 0, 2.05f);
        readonly struct ToolGripConfig
        {
            public readonly Vector3 offset,brace;
            public readonly float scale;
            public readonly Quaternion wrist,closeWrist;
            public ToolGripConfig(Tool id)
            {
                offset=id switch
                {
                    Tool.Can=>new(.342f,.768f,.164f),
                    Tool.Seed=>new(.253f,.82f,.211f),
                    _=>new(.276f,.743f,.143f)
                };
                scale=id switch {Tool.Can=>.84f,Tool.Trowel=>GardenReach.ScoopScale,Tool.Seed=>.76f,_=>1};
                wrist=id==Tool.Grabber?GrabWrist:Quaternion.identity;
                closeWrist=id is Tool.Trowel or Tool.Can?Quaternion.Euler(0,0,-88):wrist;
                brace=id==Tool.Can?new(-.187f,-.088f,.068f):Vector3.zero;
            }
        }
        ToolGripConfig gripConfig;
        Vector3 GripOffset=>gripConfig.offset;
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        Vector3 previousMouse;
#endif
        float walkSpeed, turnRate, cameraLead, cameraReach;
        Vector3 travel, viewLead;
        float manualLookUntil;
        static float StickRadius => Mathf.Max(48,Screen.height*.192f);
        float hintUntil;
        string visibleHint;
        CharacterController body;
        Camera view;
        bool gardenReady,buildingGarden;
        Bedroom.HouseCues houseCues;
        ScreenMode mode;
        Tool tool;
        bool arabic, firstRequested, busy, duel;
        bool first
        {
            get=>firstRequested && !storyCamera && !busy && mode==ScreenMode.Play &&
                 !overhead && !showGrowth && !timeLapse && !inLobby;
            set=>firstRequested=value;
        }
        bool? renderedFirst;
        readonly GardenFocus gardenFocus=new();
        int chosen { get=>gardenFocus.Nearby; set=>gardenFocus.Nearby=value; }
        int water, seeds = 3, day = 1, harvest, mistakes, player, timerStart;
        int[] beds = new int[3], scores = new int[2];
        string message = "start_hint";
        float yaw = 180, pitch = 16, desiredYaw=180, desiredPitch=16;
        Vector3 velocity;
        Vector2 anchor, stick, move;
        int moveFinger = -1, lookFinger = -1;

        static GardenGame owner;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void WatchScene()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded-=SceneLoaded;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded+=SceneLoaded;
        }

        static void SceneLoaded(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode how)
        {
            if(how==UnityEngine.SceneManagement.LoadSceneMode.Single) Launch();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            if (owner || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Courtyard") return;
            new GameObject("Growing Street Game").AddComponent<GardenGame>();
        }

        bool isWhatIfPreview;

        // Inspection profiles stay memory-only. WebGL retains its existing browser store.
        static class PlayerPrefs
        {
            static SaveSystem store;
            static bool isolated;
            static GardenGame owner;
            static bool Preview()=>owner && owner.isWhatIfPreview;

            public static void Begin(bool inspection)
            {
                owner=null;
                isolated=inspection;
                store=inspection?new SaveSystem("",Preview):null;
            }

            public static void Attach(GardenGame game)
            {
                owner=game;
                if(isolated || Application.platform==RuntimePlatform.WebGLPlayer) return;
                var candidate=new SaveSystem(Application.persistentDataPath,Preview);
                try
                {
                    candidate.Open(UnityEngine.PlayerPrefs.HasKey,k=>UnityEngine.PlayerPrefs.GetInt(k),
                        k=>UnityEngine.PlayerPrefs.GetString(k));
                    store=candidate;
                    if(store.Recovered)
                    {
                        game.restoredUntil=Time.unscaledTime+8;
                        Debug.LogWarning("Zar3a restored a previous save.");
                    }
                }
                catch(System.Exception e)
                {
                    // Do not replace an unreadable save with an empty session.
                    Debug.LogWarning("Save storage unavailable: "+e.GetType().Name);
                }
            }

            public static bool HasKey(string k)=>store?.HasKey(k)??UnityEngine.PlayerPrefs.HasKey(k);
            public static int GetInt(string k,int fallback=0)=>store?.GetInt(k,fallback)??UnityEngine.PlayerPrefs.GetInt(k,fallback);
            public static string GetString(string k)=>store?.GetString(k)??UnityEngine.PlayerPrefs.GetString(k);
            public static void SetInt(string k,int n)
            {
                if(Preview()) return;
                if(store!=null) store.SetInt(k,n);
                else UnityEngine.PlayerPrefs.SetInt(k,n);
            }
            public static void SetString(string k,string s)
            {
                if(Preview()) return;
                if(store!=null) store.SetString(k,s);
                else UnityEngine.PlayerPrefs.SetString(k,s);
            }
            public static void Save()
            {
                if(isolated || Preview()) return;
                if(store==null) UnityEngine.PlayerPrefs.Save();
                else store.Save();
            }
        }

        void Awake()
        {
            if(owner && owner!=this)
            {
                enabled=false;
                Destroy(this);
                return;
            }
            owner=this;
            UnityEngine.Screen.orientation = ScreenOrientation.LandscapeLeft;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 30;
            Input.simulateMouseWithTouches = false;
            view = new GameObject("Follow camera").AddComponent<Camera>();
            view.gameObject.AddComponent<AudioListener>();
            view.backgroundColor = ColorOf("A9C8D3");
            view.clearFlags = CameraClearFlags.SolidColor;
            view.fieldOfView = 57;
            view.allowHDR = false;
            view.allowMSAA = true;
            view.nearClipPlane = .065f;
            view.farClipPlane = 125;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            PrepareInspection();
#else
            PlayerPrefs.Begin(false);
#endif
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            if(testStation>0 && inspect==Inspection.Off) TestSeed();
#endif
            PlayerPrefs.Attach(this);
            LoadAdventure();
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            if(inspect==Inspection.Off) InitTools();
#endif
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
#if UNITY_EDITOR
            if(inspect==Inspection.PlasticPreview) BeginPlasticPreview();
            else
#endif
            if(capturePending) StartCoroutine(RunInspection());
#endif
        }

        void EnsureGarden()
        {
            if (gardenReady || buildingGarden) return;
            buildingGarden=true;
            scenery = new GameObject("Courtyard geometry").transform;
            CourtyardArt.Build(scenery,PrepareMapBlock);
            BuildTraffic();
            BuildGate();
            cropGarden=Group(transform,"Later crops and challenge",Vector3.zero);
            cropGarden.gameObject.SetActive(false);
            for (int i = 0; i < Beds.Length; i++)
            {
                var p = Beds[i];
                BuildPlanter(p);
                bedRoots[i] = Group(cropGarden, "Bed contents", p);
            }
            BuildTap();
            BuildHerbShelf();
            BuildHero();
            BuildBasket();
            BuildFamily();
            bedroomDoor=Bedroom.Furnish(transform,out houseCues);
            BuildYard();
            BuildOrchard();
            BuildDestinations();
            SyncStory();

            PrepareSliceVisibility();
            gardenReady=true;
            buildingGarden=false;
        }

        readonly GameObject[] herbPots = new GameObject[3];

        void BuildHerbShelf()
        {
            var shelf = Group(transform, "Family herb shelf", Tap+new Vector3(-.29f,.024f,-1.80f));
            Box(shelf,"Cedar bench",0,.52f,0,1.34f,.09f,.43f,"95714F",true);
            foreach (int side in new[] {-1,1})
                Box(shelf,"Bench support",side*.54f,.25f,0,.11f,.50f,.34f,"816349",true);
            for (int i = 0; i < herbPots.Length; i++)
            {
                var pot = Group(shelf,"Harvest keepsake",new Vector3((i-1)*.40f,.565f,0));
                Shape(pot,"Tin planter",PrimitiveType.Cylinder,Vector3.up*.11f,new Vector3(.28f,.11f,.28f),"A9ABA1");
                Shape(pot,"Painted stripe",PrimitiveType.Cylinder,Vector3.up*.12f,new Vector3(.284f,.023f,.284f),"398C89");
                Shape(pot,"Mint stem",PrimitiveType.Cylinder,Vector3.up*.262f,new Vector3(.015f,.052f,.015f),"497B48");
                for (int leaf = 0; leaf < 8; leaf++)
                {
                    float angle = leaf * 137.5f;
                    var pivot = Group(pot,"Sprig",Vector3.up*(.226f + leaf*.012f));
                    pivot.localRotation = Quaternion.Euler(0,angle,0);
                    Ball(pivot,"Mint leaf",new Vector3(0,0,.058f),new Vector3(.089f,.041f,.16f),
                        leaf%2 == 0 ? "497B48" : "77A45C").localRotation = Quaternion.Euler(-24,0,0);
                }
                herbPots[i] = pot.gameObject;
            }
            ShowHarvest();
        }

        void ShowHarvest()
        {
            for (int i = 0; i < herbPots.Length; i++)
                herbPots[i].SetActive(!duel && harvest > i);
        }

        void MovePlayer(Vector3 displacement)
        {
            var start=hero.position;
            if(hamza.RaisedBeds && start.y<.54f && Mathf.Abs(start.z)<1.65f)
                foreach(var bed in Beds)
                {
                    var local=start-bed;
                    if(Mathf.Abs(local.x)<1.77f)
                        GardenReach.AlongRim(local.x,local.z,ref displacement.x,ref displacement.z);
                }
            if(start.x< -11.5f)
                PatioRoute.Crossing(start.x,start.z,ref displacement.x,ref displacement.z,CrossingClear());
            body.Move(displacement);
        }

        internal static Vector3 ClearPlanters(Vector3 sole,Vector3 forward,float scale,bool raisedBeds)
        {
            float pad=.19f*scale;
            if(raisedBeds) foreach(var bed in Beds)
            {
                float x=sole.x-bed.x, z=sole.z-bed.z;
                if(Mathf.Abs(z)>GardenReach.HalfDepth+pad || Mathf.Abs(x)>GardenReach.HalfWidth+pad) continue;
                GardenReach.ClearSole(ref x,ref z,forward.x,forward.z,scale);
                sole.x=x+bed.x;
                sole.z=z+bed.z;
            }
            sole=ClearFixture(sole,Tap,.416f,.355f,forward,scale);
            sole=ClearFixture(sole,Tap+new Vector3(0,0,-.235f),.67f,.144f,forward,scale);
            sole=ClearFixture(sole,Tap+new Vector3(-.29f,0,-1.80f),.67f,.215f,forward,scale);
            if(sole.z<StreetDetails.Stand.z+1)
                sole=ClearFixture(sole,StreetDetails.Stand,1.38f,.49f,forward,scale);
            return sole;
        }

        static Vector3 ClearFixture(Vector3 sole,Vector3 centre,float w,float d,Vector3 forward,float scale)
        {
            Vector3 local=sole-centre;
            GardenReach.ClearSole(ref local.x,ref local.z,forward.x,forward.z,scale,w,d);
            return centre+local;
        }

        void BuildTap()
        {
            var root = Group(transform, "Garden tap", Tap+Vector3.up*.024f);
            Boulevard.Put(root,"Fountain");
            Box(root,"Basin water",0,.251f,.095f,.685f,.008f,.37f,"66B8B7");
            Box(root, "Limestone splashback", 0,.81f,-.24f,1.12f,1.62f,.16f,"D9C9A9");
            var surround=root.gameObject.AddComponent<BoxCollider>();
            surround.center=new Vector3(0,.868f,-.23f);
            surround.size=new Vector3(1.335f,1.736f,.288f);
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 5; col++)
                    Box(root,"Glazed tile",(col-2)*.204f,.61f+row*.202f,-.148f,
                        .197f,.196f,.027f,(row+col)%2 == 0 ? "38858E" : "327181");
            Box(root,"Basin back lip",0,.29f,-.13f,.81f,.12f,.075f,"CBBA99");
            foreach (int side in new[] {-1,1})
                Box(root,"Basin side lip",side*.38f,.29f,.10f,.07f,.12f,.48f,"CBBA99");
            Box(root,"Basin front lip",0,.29f,.32f,.81f,.12f,.07f,"CBBA99");
            Box(root, "Stone base", 0, .125f, 0, .815f, .25f, .694f, "C0B5A0", true);
            Shape(root, "Pipe", PrimitiveType.Cylinder, Vector3.up * .64f,
                new Vector3(.11f, .59f, .11f), "8B9D8B", true);
            Shape(root,"Brass tube",PrimitiveType.Cylinder,new Vector3(0,1.21f,.143f),
                new Vector3(.105f,.157f,.105f),"B3A071").localRotation=Quaternion.Euler(90,0,0);
            Ball(root,"Tap elbow",new Vector3(0,1.21f,.292f),Vector3.one*.136f,"B3A071");
            BakeBlocks(root,painted:true);
            valve=Box(root, "Valve", 0, 1.31f, 0, .28f, .05f, .075f, "AF674E");
            Shape(root,"Brass spindle",PrimitiveType.Cylinder,new Vector3(0,1.304f,0),
                new Vector3(.071f,.045f,.071f),"D7A65B");
        }

        AudioSource gardenAudio, steps;
        bool leftFoot;
        AudioClip footfall, pour;

        int fittedGrade;
        float PupilHeight=>GardenReach.Crown(confirmedGrade);

        void FitPupil()
        {
            if(hamza==null || fittedGrade==confirmedGrade) return;
            fittedGrade=confirmedGrade;
            hamza.FitPupil(fittedGrade);
            float height=PupilHeight+.04f;
            body.height=height;
            body.stepOffset=Mathf.Min(.14f,height*.25f);
            body.center=Vector3.up*(height*.5f);
        }

        void BuildHero()
        {
            hero = Group(transform, "Hamza", new Vector3(0, .05f, 2.45f));
            gardenAudio = hero.gameObject.AddComponent<AudioSource>();
            steps = hero.gameObject.AddComponent<AudioSource>();
            steps.playOnAwake=false;
            footfall = Resources.Load<AudioClip>("Sound/step");
            pour = Resources.Load<AudioClip>("Sound/pour");
            hero.gameObject.layer = 2;
            body = hero.gameObject.AddComponent<CharacterController>();
            body.radius = GardenReach.ControllerRadius;
            body.skinWidth = .032f;
            body.stepOffset = .14f;
            body.slopeLimit = 45f;
            body.minMoveDistance = 0;
            BuildAmbience();
            hamza = new FamilyRig(hero, "Hamza");
            FitPupil();
            heroHead = hamza.Head;
            basketGrip = Group(hamza.LeftHand, "Basket grip", new Vector3(.012f,-.055f,.021f));
            gripConfig=new ToolGripConfig(tool);
            hand = Group(hero, "Tool grip", GripOffset);
        }

        void BuildBasket()
        {
            basket = Group(transform, "Harvest basket", BasketHome);
            basketCollider = basket.gameObject.AddComponent<BoxCollider>();
            basketCollider.center = new Vector3(0, .19f, 0);
            basketCollider.size = new Vector3(.64f, .38f, .49f);
            WeaveBasket(basket);
        }

        static void WeaveBasket(Transform basket)
        {
            Box(basket, "Woven base", 0, .074f, 0, .58f, .10f, .43f, "AD7847");
            foreach (int side in new[] { -1, 1 })
            {
                Box(basket, "Woven side", side * .27f, .171f, 0, .075f, .20f, .44f, "BE8E58");
                Box(basket, "Woven side", 0, .171f, side * .21f, .58f, .20f, .065f, "C8945C");
                Box(basket, "Rim", 0, .277f, side * .22f, .64f, .046f, .05f, "8D5A37");
                Box(basket, "Handle upright", side * .267f, .30f, 0, .052f, .16f, .055f, "8D5A37");
            }
            Box(basket, "Handle grip", 0, .375f, 0, .57f, .05f, .056f, "8D5A37");
        }

        bool BasketWithinReach()
            => carrying || Vector3.Distance(hero.position, basket.position) <= 1.45f;

        void MoveBasket()
        {
            if (busy || !BasketWithinReach()) return;
            Vector3 place = hero.position + (first ? Quaternion.Euler(0, yaw, 0) * Vector3.forward : hero.forward) * .95f;
            if (carrying)
            {
                if (BlocksGate(place) || Physics.Linecast(hero.position+Vector3.up*.48f,place+Vector3.up*.38f,
                        1,QueryTriggerInteraction.Ignore) ||
                    !Physics.Raycast(place + Vector3.up * .4f, Vector3.down, out RaycastHit hit,
                    .85f, 1, QueryTriggerInteraction.Ignore) || hit.point.y > .08f ||
                    Physics.CheckBox(hit.point + Vector3.up * .22f, new Vector3(.34f, .18f, .26f),
                        hero.rotation, 1, QueryTriggerInteraction.Ignore))
                {
                    message = "basket_space";
                    return;
                }
                // The basket pivot is 24 mm below its woven base.
                place = hit.point-Vector3.up*.024f;
            }
            else if(Physics.Linecast(hero.position+Vector3.up*.64f,basket.position+Vector3.up*.43f,
                1,QueryTriggerInteraction.Ignore))
            {
                message="basket_space";
                return;
            }
            StartCoroutine(AnimateBasket(place));
        }

        IEnumerator AnimateBasket(Vector3 place)
        {
            busy = true;
            StopMoving();
            touchButtons.Clear();
            lookFinger = -1;
            bool pickingUp = !carrying;
            basketCollider.enabled = false;
            basket.SetParent(transform, true);
            Vector3 origin = basket.position;
            Quaternion rotation = basket.rotation;
            for (float elapsed = 0; elapsed < .36f; elapsed += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0, 1, elapsed / .36f);
                float dip=Mathf.Sin(t*Mathf.PI);
                hamza.Crouch(dip);
                hamza.Chest.localRotation=Quaternion.Euler(33*dip,11*dip,0);
                hamza.LeftArm.localRotation=Quaternion.Euler(-33*dip,0,-36*(pickingUp?t:1-t));
                if(!first && tool!=Tool.Hand) FitTool();
                basket.SetPositionAndRotation(
                    Vector3.Lerp(origin, pickingUp ? basketGrip.TransformPoint(Vector3.down * .375f) : place, t)
                        + Vector3.up * (.26f * Mathf.Sin(t * Mathf.PI)),
                    Quaternion.Slerp(rotation, hero.rotation, t));
                yield return null;
            }
            hamza.Crouch(0);
            hamza.Chest.localRotation=Quaternion.identity;
            carrying = pickingUp;
            hamza.LeftArm.localRotation = Quaternion.Euler(carrying?-12:0,0,carrying?-39:-3);
            basket.SetParent(carrying ? basketGrip : transform, false);
            basket.SetPositionAndRotation(carrying ? basketGrip.TransformPoint(Vector3.down * .375f) : place, hero.rotation);
            basketCollider.enabled = !carrying;
            SyncHeroVisibility(true);
            message = carrying ? "basket_held" : "basket_down";
            busy = false;
        }

        readonly List<Transform> neighbours = new();

        readonly List<FamilyRig> residents = new();
        void BuildFamily()
        {
            AddNeighbor("Omar", new Vector3(3.95f, .024f, -1.18f), 1.025f, -52);
            AddNeighbor("Grandma", new Vector3(5.9f, .024f, 3.5f), 1.09f, -123);
            AddNeighbor("Grandpa", new Vector3(-4.5f, .024f, -1.7f), 1.15f, 53);
            BuildWalks();
        }

        void AddNeighbor(string name, Vector3 position, float scale, float angle)
        {
            Transform model=Resident(name,position,scale,angle);
            neighbours.Add(model);
            residents.Add(new FamilyRig(model,name));
        }

        Transform Resident(string name,Vector3 position,float scale,float angle)
        {
            var model = Group(transform, name, position);
            model.localScale = Vector3.one * scale;
            model.localRotation = Quaternion.Euler(0, angle, 0);
            var collider = model.gameObject.AddComponent<CapsuleCollider>();
            collider.radius = .26f;
            collider.height = 1.46f;
            collider.center = Vector3.up * .73f;
            return model;
        }

        readonly Transform[] equipment = new Transform[6];

        void DressHands()=>hamza.ProtectHands(tool==Tool.Grabber ||
            onMission && Step is TaskId.Pickup or TaskId.Sort);

        void Equip(Tool next)
        {
            tool = next;
            gripConfig=new ToolGripConfig(next);
            DressHands();
            wristFold=0;
            if(next==Tool.Can) ShowCan(CanLevel);
            if (held) held.gameObject.SetActive(false);
            held = equipment[(int)next];
            if (held)
            {
                held.gameObject.SetActive(true);
                foreach (var part in held.GetComponentsInChildren<Renderer>()) part.enabled = true;
                return;
            }
            held = Group(hand, next.ToString(), Vector3.zero);
            equipment[(int)next] = held;
            // All work endpoints and contact probes descend from this same socket.
            held.localScale=Vector3.one*gripConfig.scale;
            if(tool==Tool.Sapling)
            {
                var sapling=Group(held,"Sapling",Vector3.down*GardenReach.StemGrip);
                StreetMesh.Place(sapling,youngTree,Vector3.zero).localScale=Vector3.one*.334f;
                FigRoots(sapling,Vector3.up*(BulbHeight-FigHeight));
            }
            if (tool == Tool.Grabber) grabber=MakeGrabber(held,true);
            if (tool == Tool.Trowel) Boulevard.Put(held,"Scoop");
            if (tool == Tool.Seed)
                Ball(held, "Bean", Vector3.forward * .031f, new Vector3(.091f, .044f, .067f), "A56544");
            if (tool == Tool.Can)
            {
                var shell = CourtyardCharacter.Garment(held, "Enamel watering can", "398C89",
                    new(.12f,-.31f,.13f), new(.147f,-.29f,.146f), new(.141f,-.13f,.143f),
                    new(.118f,-.095f,.119f));
                shell.localPosition = Vector3.forward * .055f;
                Shape(held,"Can base",PrimitiveType.Cylinder,new Vector3(0,-.306f,.055f),new Vector3(.265f,.012f,.265f),"307571");
                Shape(held,"Can lip",PrimitiveType.Cylinder,new Vector3(0,-.097f,.055f),new Vector3(.251f,.008f,.251f),"7EC2AD");
                Shape(held,"Can opening",PrimitiveType.Cylinder,new Vector3(0,-.088f,.055f),new Vector3(.214f,.004f,.214f),"183C3F");
                waterSurface=Shape(held,"Water level",PrimitiveType.Cylinder,Vector3.zero,Vector3.one,"8DD5E3");
                ShowCan(CanLevel);
                for (int side = -1; side <= 1; side += 2)
                    Box(held, "Handle upright", 0, -.05f, .053f + side * .095f, .026f,.114f,.027f,"558981");
                Rod(held,new(0,0,-.055f),new(0,0,.161f),.015f,"B3A071");
                // Brace welded to the left side of the can, under the supporting palm.
                Rod(held,new(-.121f,-.164f,.015f),new(-.187f,-.088f,.015f),.017f,"558981");
                Rod(held,new(-.121f,-.164f,.121f),new(-.187f,-.088f,.121f),.017f,"558981");
                Rod(held,new(-.187f,-.088f,.015f),new(-.187f,-.088f,.121f),.024f,"B3A071");
                Boulevard.Put(held,"Can");
            }
        }

        readonly GardenBean[] shoots=new GardenBean[Beds.Length];
        readonly bool[] growing=new bool[Beds.Length];

        // A stage owns its soil, seed and shoot. Keep other plots intact on tool use.
        readonly int[] displayedStage=new int[Beds.Length];

        void RefreshBeds()
        {
            for (int i = 0; i < beds.Length; i++)
            {
                // Zero is reserved for a bed that has never been drawn.
                if(displayedStage[i]==beds[i]+1) continue;
                var root = bedRoots[i];
                foreach (Transform item in root) { item.gameObject.SetActive(false); Destroy(item.gameObject); }
                shoots[i]=null;
                int stage = beds[i];
                string soil = stage >= 4 ? "5D4939" : "87674D";
                if (stage is 1 or 2)
                {
                    Box(root, "Recess base", 0, .243f, 0, 1.53f, .045f, 1.09f, "584334");
                    foreach (int sign in new[] { -1, 1 })
                    {
                        Box(root, "Soil shoulder", sign * .52f, .282f, 0, .49f, .074f, 1.09f, soil);
                        Box(root, "Soil rim", 0, .282f, sign * .388f, .54f, .074f, .315f, soil);
                    }
                    if (stage == 2)
                        Ball(root, "Bean in hole", new Vector3(0, .269f, 0), new Vector3(.12f, .06f, .081f), "B97755");
                }
                else Box(root, "Soil", 0, .281f, 0, 1.53f, .075f, 1.09f, soil);

                if(stage>=5) shoots[i]=new GardenBean(root,i,stage==6);
                displayedStage[i]=stage+1;
            }
        }

        void Update()
        {
            FitPupil();
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            if(ToolInput()) return;
            SamplePhone();
#endif
#if UNITY_EDITOR
            if(inspect==Inspection.PlasticPreview) return;
#endif
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            if(inspect!=Inspection.Off && Input.GetKeyDown(KeyCode.F8))
            {
                ReportInspection();
                StartCoroutine(SaveFrame());
            }
            if(capturePending && !driveTest) return;
#endif
            RetryCheckpoint(false);
            if(ReadCompletion() || ReadProject()) return;
            if(ButtonsActive) ReadButtons();
            if(projectOpen) return;
            if (LiveMap || (mode==ScreenMode.Map && district)) ReadMapGesture();
            if (inLobby && (mode==ScreenMode.Inventory || (mode==ScreenMode.Home && page!=LobbyPage.Map))) ReadLobbyTurn();
            SlideGate();
            if(mode==ScreenMode.Play && !busy && onMission && GuideUpdate()) return;
            if (Input.GetKeyDown(KeyCode.Escape) && !busy) NavigateBack();
            if (mode != ScreenMode.Play || busy) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            if(driveTest) move=testStick;
            else
#endif
            ReadInput();
            yaw = Mathf.LerpAngle(yaw, desiredYaw, 1-Mathf.Exp(-20f*Time.deltaTime));
            pitch = Mathf.Lerp(pitch, desiredPitch, 1-Mathf.Exp(-20f*Time.deltaTime));
            if(onMission)
            {
                if(Guide!=1 && Input.GetKeyDown(KeyCode.I)) { OpenInventory(); return; }
                if(Input.GetKeyDown(KeyCode.E)) UseStory();
                if(!busy) StoryUpdate();
                if(busy || mode!=ScreenMode.Play) return;
            }
            else
            {
                if (!marketTrip && Input.GetKeyDown(KeyCode.I)) { OpenInventory(); return; }
                if (!marketTrip && Input.GetKeyDown(KeyCode.Tab)) SelectNextTarget();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if(AtStand && MarketReady) { OpenLunch(); return; }
                    if(!marketTrip) Interact();
                }
                if (!marketTrip && Input.GetKeyDown(KeyCode.F)) MoveBasket();
            }
            if (busy) return;
            float dt=Time.deltaTime;
            Vector3 motion=Quaternion.Euler(0,yaw,0)*new Vector3(move.x,0,move.y);
            float input=motion.magnitude;
            float angle=hero.eulerAngles.y;
            float speed=Stride.Speed(input,carrying);
            Vector3 heading=motion.normalized;
            Vector3 landing=hero.position-Bedroom.Origin;
            if(Bedroom.OnFlight(hero.position)) speed=Mathf.Min(speed,Stride.StairLimit(heading.x));
            else if(Mathf.Abs(landing.z-Bedroom.FlightZ)<.775f && landing.x*heading.x<0)
                speed=Mathf.Min(speed,Stride.ApproachLimit(Mathf.Abs(landing.x)-Bedroom.HalfRun-.21f,heading.x));
            if(first) hero.rotation=Quaternion.Euler(0,yaw,0);
            else if(input>.015f)
            {
                var turnGoal=Quaternion.LookRotation(motion);
                float remaining=Quaternion.Angle(hero.rotation,turnGoal);
                float ease=remaining*(1-Mathf.Exp(-16*dt));
                hero.rotation=Quaternion.RotateTowards(hero.rotation,turnGoal,
                    Mathf.Min(Mathf.Lerp(484,344,walkSpeed)*dt,ease));
                // Brake before reversing so the planted foot can release.
                float alignment=Vector3.Dot(hero.forward,heading);
                speed*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.38f,.84f,alignment));
                heading=Vector3.Slerp(hero.forward,heading,.42f).normalized;
            }
            turnRate=Mathf.DeltaAngle(angle,hero.eulerAngles.y)/Mathf.Max(.001f,dt);
            Vector3 before=hero.position;
            // Ease into the requested speed and still brake quickly on thumb-up.
            bool braking=speed<velocity.magnitude;
            bool reverse=Vector3.Dot(velocity,heading)<0;
            var requested=heading*speed;
            velocity=Vector3.MoveTowards(velocity,requested,
                Stride.SpeedStep((requested-velocity).magnitude,dt,braking,reverse));
            if(speed==0 && velocity.sqrMagnitude<.0004f) velocity=Vector3.zero;
            // Split a hitch into bounded sweeps without stepping over a rim.
            float span=Mathf.Min(dt,.12f);
            int sweeps=Mathf.Max(1,Mathf.CeilToInt(velocity.magnitude*span/.132f));
            var step=(velocity+Vector3.down*4)*(span/sweeps);
            for(int i=0;i<sweeps;i++) MovePlayer(step);
            travel=hero.position-before;
            travel.y=0;
            // PoseWalk consumes and clears this delta in LateUpdate. Observe
            // the controller here, before presentation, even at high frame rates.
            if(Guide==1 && travel.sqrMagnitude>0 && story.PracticedMove(input,Flat(hero.position,Bedroom.Wake)))
            {
                ResetStick();
                ForwardGuide();
            }
            // Drop blocked momentum instead of sliding sideways when clearing a wall.
            if(dt>.0001f && travel.sqrMagnitude<velocity.sqrMagnitude*dt*dt*.56f)
                velocity=Vector3.ClampMagnitude(travel/dt,speed);
            walkSpeed=Mathf.Lerp(walkSpeed,Mathf.Clamp01(travel.magnitude/Mathf.Max(.001f,dt*3.22f)),1-Mathf.Exp(-12*dt));
            if (Vector3.Distance(hero.position,Site(chosen))<1.44f) focusUntil=0;
            // Re-centre elevation on a sustained forward run. Do not rotate yaw
            // from the stick, which would continuously steer a diagonal input.
            if(!first && lookFinger<0 && Time.unscaledTime>Mathf.Max(manualLookUntil,focusUntil)
                && move.y>.70f && walkSpeed>.58f)
                desiredPitch=Mathf.Lerp(desiredPitch,13,1-Mathf.Exp(-dt*1.75f));
            if (Time.unscaledTime >= focusUntil && travel.sqrMagnitude > .00001f)
            {
                float nearest = 1.65f;
                for (int i = 0; i <= Beds.Length; i++)
                {
                    float distance = Vector3.Distance(hero.position, i == Beds.Length ? Tap : Beds[i]);
                    if (distance >= nearest) continue;
                    nearest = distance;
                    chosen = i;
                }
            }
        }

        void PoseWalk()
        {
            if(busy) return;
            if(mode!=ScreenMode.Play) { travel=Vector3.zero; turnRate=0; }
            if(hamza.Travel(travel,turnRate,carrying || InTransit) && body.isGrounded && footfall)
            {
                leftFoot=!leftFoot;
                steps.pitch=.94f+.10f*walkSpeed+(leftFoot?.024f:-.024f);
                steps.PlayOneShot(footfall,Mathf.Lerp(.052f,.172f,walkSpeed));
            }
            // Travel blends back to the idle pose without replacing the arms at a threshold.
            travel=Vector3.zero;
        }

        float wristFold;

        // Sweep to the tip, not just to the palm. Lift a scoop beside masonry
        // and pull a watering can in towards the shoulder. During a task the
        // stroke owns the wrist and the tool is allowed to enter the soil.
        void GuardTool()
        {
            bool can=tool==Tool.Can;
            var from=hero.position+Vector3.up*(first?1.16f:.92f);
            Vector3 tip=held.TransformPoint(can?CanRose:tool==Tool.Grabber?GrabContact:ScoopTip);
            Vector3 ray=tip-from;
            float length=ray.magnitude;
            float fold=0;
            if(length>.001f && Physics.SphereCast(from,can?.124f:.08f,ray/length,out var hit,
                length,1,QueryTriggerInteraction.Ignore))
                fold=Mathf.Clamp01((length-hit.distance+.055f)*2.1f);
            wristFold=Mathf.Max(fold,Mathf.MoveTowards(wristFold,0,Time.deltaTime*4.6f));
            if(wristFold<=0) return;
            if(first)
            {
                hand.position=FirstGrip(wristFold);
                hand.rotation=FirstAngle(wristFold);
                return;
            }
            hand.localPosition=Vector3.Lerp(hand.localPosition,new Vector3(.277f,1.006f,.128f),wristFold);
            hand.rotation=Quaternion.Slerp(hand.rotation,hero.rotation*Quaternion.Euler(
                can?-29:-68,-22,0),wristFold);
        }

        void FitTool()
        {
            var grip=hand.rotation*gripConfig.wrist;
            hand.position=hamza.Grip(hand.position,grip);
        }

        static readonly int SightLine=Shader.PropertyToID("_StreetSight");
        void LateUpdate()
        {
            SyncProfile();
            UpdateMenuMotion();
            // Covers interrupted actions, every coroutine finally and return from pause.
            SyncHeroVisibility();
            UpdateView();
            TrackCourtyard();
            if(hamza!=null && view)
            {
                float distance=(view.transform.position-hero.position).sqrMagnitude;
                int mood=mode==ScreenMode.Home?1:busy?2:message=="closer"?3:0;
                if(gateScene || weeksCue || lesson==9 || lesson==5) mood=1;
                hamza.PupilDetail(confirmedGrade,distance>324f,mood,tool==Tool.Hand && !busy);
                hamza.Emote(mood==1?.84f:.12f,mood==2?.45f:0,mood==3?.78f:0,0);
            }
            RenderControls();
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            if(free) view.transform.SetPositionAndRotation(freeEye,Quaternion.Euler(freePitch,freeYaw,0));
#endif
            UpdateSunsetGarden();
            ApplySliceVisibility();
            // When a branch crosses the third-person sight line, keep the
            // player readable. Restore the tree for story inserts and maps.
            if(plantedFig && view && hero)
            {
                var stem=plantedFig.GetComponent<Renderer>();
                bool blocked=false;
                if(onMission && story.Restored && !first && !busy && !storyCamera && mode==ScreenMode.Play)
                {
                    var a=view.transform.position;
                    var arm=hero.position+Vector3.up*1.16f-a;
                    float t=Vector3.Dot(Plot+Vector3.up*1.07f-a,arm)/Mathf.Max(.001f,arm.sqrMagnitude);
                    blocked=t>0 && t<1 && Flat(a+arm*t,Plot)<.69f;
                }
                if(stem.enabled==blocked) stem.enabled=!blocked;
            }
        }

        void UpdateView()
        {
            Shader.SetGlobalVector(SightLine,Vector4.zero);
            if(!gardenReady) return;
#if UNITY_EDITOR
            if(PlasticPreviewReady) { TickPlasticPreview(); return; }
#endif
            if(doubles.Count!=0) RestoreActors();
            SyncRepairBench();
            SyncCrossingSign();
            SyncCollection();
            SyncRestMarker();
            ObserveBank();
            SyncExchange();
            houseCues.Sync(project,hero.position,!inLobby && !duel && !busy && mode==ScreenMode.Play,arabic,gardenAudio,pour);
            if(residents.Count>2) residents[2].SettleCane();
            UpdateDestination();
            if(view.cullingMask==0) return;
            if(mode==ScreenMode.Map || mode==ScreenMode.GardenMap || MapPreview)
            {
                hamza.Skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
                PositionOverview();
                AlignStationPins();
                hamza.GroundShade();
                UpdateWorldMood();
                return;
            }
            if (inLobby)
            {
                PoseLobby();
                hamza.GroundShade();
                return;
            }
            UpdateWorldMood();
            PoseWalk();
            hamza.GroundShade();
            if(storyCamera) { CarryToken(); FrameStory(); AlignGuide(); return; }
            if(showGrowth)
            {
                hamza.Skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
                FrameGrowth();
                return;
            }
            cameraLead=Mathf.Lerp(cameraLead,busy?0:walkSpeed,1-Mathf.Exp(-Time.deltaTime*5));
            view.fieldOfView=57+cameraLead*(first?1.2f:2.5f);
            Vector3 lookAhead=!first && !busy && mode==ScreenMode.Play?
                velocity*(.145f*cameraLead):Vector3.zero;
            viewLead=Vector3.Lerp(viewLead,lookAhead,1-Mathf.Exp(-Time.deltaTime*6.4f));
            float skyView=timeLapse?Mathf.Clamp01(night+.55f*sunset):0;
            float shot=workCamera*workCamera*(3-2*workCamera);
            bool groundWork=onMission && (Step is TaskId.Dig or TaskId.Place or TaskId.Cover);
            float actionPitch=Mathf.Lerp(pitch,first?(chosen==3?24:groundWork?52:44):(chosen==3?14:26),shot);
            var rotation=Quaternion.Euler(Mathf.Lerp(actionPitch,first?-27:-9,skyView),yaw-(first?0:27*shot),0);

            Vector3 target = hero.position;
            if (first)
            {
                // Headroom and turns next to the door can put a fixed eye
                // offset through a thin wall, even with a clear controller.
                target.y=SmoothFloor(hero.position.y)+PupilHeight*.91f;
                Vector3 axis=rotation*Vector3.forward;
                float radius=Stride.LensRadius(view.nearClipPlane,view.fieldOfView,view.aspect);
                float reach=Physics.SphereCast(target,radius,axis,out var obstruction,.15f,1,
                    QueryTriggerInteraction.Ignore)?Mathf.Max(0,obstruction.distance-.005f):.15f;
                target+=axis*reach;
            }
            else
            {
                float groundY=SmoothFloor(hero.position.y);
                target.y=groundY+(PupilHeight-1.25f)*.72f*(1-shot)+Mathf.Lerp(.932f,1.018f,Mathf.Max(shot,skyView))+skyView*.45f-(chosen==3?.025f:.239f)*shot;
                // Frame the hands and the soil in profile during the stroke.
                target+=hero.forward*(shot*(chosen==3?.209f:.327f));
            }
            Vector3 offset = first ? Vector3.zero : rotation * new Vector3(
                Mathf.Lerp(.72f,.54f,Mathf.Max(shot,skyView)),.16f,
                -2.68f-.32f*cameraLead+.30f*skyView+.01f*shot);
            if(!first)
            {
                offset=InteriorCameraRig.StairArm(hero.position,offset,rotation,busy || timeLapse);
                offset=ClearBoom(target,offset);
                if(!busy && !timeLapse && cameraReach>1.5f)
                    Shader.SetGlobalVector(SightLine,new Vector4(target.x,target.y,target.z,1));
                // Preserve the shadow while the lens is inside the actor. The
                // second threshold prevents rapid switching along a wall.
                bool hidden=hamza.Skin.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                if(hidden ? cameraReach>1.47f : cameraReach<1.26f)
                    hamza.Skin.shadowCastingMode=hidden ? UnityEngine.Rendering.ShadowCastingMode.On
                        : UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
            float shoulder=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.35f,2.3f,cameraReach));
            Vector3 framing=rotation*Vector3.right*(Mathf.Lerp(.55f,.28f,skyView)*shoulder*(1-shot))+viewLead*shoulder;
            // A compressed boom previously aimed above the hands, behind the belt.
            if(!first) framing+=Vector3.up*(1-shoulder)*.15f*(1-skyView);
            view.transform.SetPositionAndRotation(target + offset,
                first ? rotation : Quaternion.LookRotation(target + framing + Vector3.up*(skyView*.86f) - (target + offset)));
            if (!busy || timeLapse) CarryTool();
            if (carrying && !first && basket.parent==basketGrip)
            {
                basket.rotation = hero.rotation;
                basket.position = basketGrip.position - Vector3.up*.375f;
            }
            if(!busy && mode==ScreenMode.Play && (tool==Tool.Can || tool==Tool.Trowel || tool==Tool.Grabber)) GuardTool();
            if (!first && (!busy || timeLapse) && tool != Tool.Hand) FitTool();
            CarryToken();
            FrameWrist();
            AlignGuide();
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            if(driveTest && (inspect==Inspection.PatioSide || inspect==Inspection.PatioFront))
            {
                var aim=hero.position+Vector3.up*.58f;
                var at=aim+(inspect==Inspection.PatioSide?Vector3.right*2.13f:Vector3.forward*2.36f)+Vector3.up*.58f;
                view.transform.SetPositionAndRotation(at,Quaternion.LookRotation(aim-at));
            }
#endif
        }

        void ReadInput()
        {
            move = Vector2.zero;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch finger = Input.GetTouch(i);
                Vector2 p = new(finger.position.x, Screen.height - finger.position.y);
                if (finger.phase is TouchPhase.Ended or TouchPhase.Canceled)
                {
                    if (moveFinger == finger.fingerId) ResetStick();
                    if (lookFinger == finger.fingerId) lookFinger = -1;
                    continue;
                }
                if (finger.phase == TouchPhase.Began && !OverUI(p))
                {
                    if (p.x < Screen.width / 2f && moveFinger < 0)
                    {
                        moveFinger = finger.fingerId;
                        anchor = p;
                    }
                    else if (p.x >= Screen.width / 2f && lookFinger < 0) lookFinger = finger.fingerId;
                }
                if (finger.fingerId == moveFinger)
                {
                    float radius = StickRadius;
                    Vector2 offset = p - anchor;
                    // A dragged thumb can reverse without travelling all the way
                    // back to the initial contact point. Keep the base on the left.
                    if(offset.sqrMagnitude>radius*radius*1.44f)
                    {
                        anchor=p-offset.normalized*radius;
                        anchor.x=Mathf.Clamp(anchor.x,0,Screen.width*.5f);
                        anchor.y=Mathf.Clamp(anchor.y,0,Screen.height);
                    }
                    stick = Vector2.ClampMagnitude(p-anchor, radius);
                    float amount = Stride.Stick(stick.magnitude/radius);
                    move = new Vector2(stick.x, -stick.y).normalized * amount;
                }
                if (finger.fingerId == lookFinger && finger.phase == TouchPhase.Moved)
                    Look(finger.deltaPosition);
            }
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
            if (moveFinger < 0)
            {
                move = Vector2.ClampMagnitude(new Vector2(
                    (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0),
                    (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0)), 1);
                if(!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
                    move*=.68f;
                Vector3 mouse = Input.mousePosition;
                if (Input.GetMouseButton(1) && !Input.GetMouseButtonDown(1)) Look(mouse - previousMouse);
                previousMouse = mouse;
            }
#endif
        }

        void Look(Vector2 delta)
        {
            manualLookUntil=Time.unscaledTime+1.65f;
            desiredYaw = Mathf.Repeat(desiredYaw + delta.x * 125 / Mathf.Max(480, Screen.height), 360);
            desiredPitch = Mathf.Clamp(desiredPitch - delta.y * 100 / Mathf.Max(480, Screen.height), -25, 59);
        }

        void StopMoving()
        {
            ResetStick();
            lookFinger=-1;
            velocity=travel=viewLead=Vector3.zero;
            walkSpeed=turnRate=0;
            hamza.ResetSteps();
            hamza.Crouch(0);
        }
        void ResetStick() { moveFinger = -1; stick = move = Vector2.zero; }

        void OnApplicationFocus(bool focused)
        {
            if(focused) return;
            if(demonstration!=null && !demonstration.Paused) demonstration.TogglePause();
            velocity=viewLead=travel=Vector3.zero;
            cardFinger=turnFinger=mapFinger=lookFinger=-1;
            turnSpeed=pinchDistance=0;
            ResetStick();
            touchButtons.Clear();
        }

        void ToggleCamera()
        {
            first = !firstRequested;
            ResetBoom();
            SyncHeroVisibility(true);
        }

        void SyncHeroVisibility(bool force=false)
        {
            if(!hero || hamza==null || !basket || (!force && renderedFirst==first)) return;
            renderedFirst=first;
            if(nearHand) nearHand.gameObject.SetActive(false);
            hamza.Skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
            foreach (Renderer r in hero.GetComponentsInChildren<Renderer>())
                r.enabled = !first || r.transform.IsChildOf(hand);
            foreach (Renderer r in basket.GetComponentsInChildren<Renderer>())
                r.enabled = true;
            if(parcel && InTransit)
                foreach(var r in parcel.GetComponentsInChildren<Renderer>()) r.enabled=true;
            if (!carrying) return;
            basket.SetParent(first ? view.transform : basketGrip, false);
            basket.localPosition = first ? new Vector3(-.49f, -.48f, .92f) : Vector3.down * .375f;
            basket.localRotation = Quaternion.identity;
        }

        void StartTurn(bool challenge, bool second = false)
        {
            LeaveOverview();
            EnsureGarden();
            RestoreResidents();
            inLobby = false;
            view.fieldOfView = 57;
            view.cullingMask = ~0;
            if(breeze) breeze.UnPause();
            marketTrip=false;
            duel = challenge;
            onMission=false;
            gardenRouteId=-1;
            SyncStory();
            if (!second) { player = 0; scores = new int[2]; }
            if (firstRequested) ToggleCamera();
            hamza.ResetPose();
            hamza.SetHipHeight(0);
            mode = ScreenMode.Play;
            beds = new int[3];
            chosen = 1;
            water = 0; seeds = 3; day = 1; harvest = mistakes = 0;
            if (!duel)
            {
                for (int i = 0; i < beds.Length; i++) beds[i] = Mathf.Clamp(PlayerPrefs.GetInt("bed" + i), 0, 6);
                water = Mathf.Clamp(PlayerPrefs.GetInt("water"), 0, 3);
                seeds = Mathf.Max(0, PlayerPrefs.GetInt("seeds", 3));
                day = Mathf.Max(1, PlayerPrefs.GetInt("day", 1));
                harvest = Mathf.Max(0, PlayerPrefs.GetInt("harvest"));
                for (int i = 0; i < beds.Length; i++)
                    if (beds[i] > beds[chosen]) chosen = i;
            }
            ShowHarvest();
            body.enabled = false;
            hero.position = GardenSpawn;
            body.enabled = true;
            carrying = false;
            basket.SetParent(transform, false);
            basket.SetPositionAndRotation(BasketHome, Quaternion.identity);
            basketCollider.enabled = true;
            SyncHeroVisibility(true);
            desiredYaw=yaw=180; desiredPitch=pitch=13;
            velocity=viewLead=Vector3.zero;
            cameraReach=cameraLead=walkSpeed=turnRate=0;
            ResetBoom(); hamza.ResetSteps();
            travel=Vector3.zero;
            hintUntil = Time.unscaledTime + 5;
            visibleHint = null;
            focusUntil = 0;
            hero.rotation = Quaternion.Euler(0, yaw, 0);
            timerStart = Mathf.FloorToInt(Time.time);
            ShowCrops(true);
            RefreshBeds();
            gardenFocus.Select(chosen);
            Tool suggested = beds[chosen] switch { 1 => Tool.Seed, 3 => Tool.Can, 6 => Tool.Hand, _ => Tool.Trowel };
            Equip(!challenge && lobbyChoice.HasValue ? lobbyChoice.Value : suggested);
            lobbyChoice = null;
            message = "start_hint";
        }

        void Save()
        {
            if (duel) return;
            for (int i = 0; i < beds.Length; i++) PlayerPrefs.SetInt("bed" + i, beds[i]);
            PlayerPrefs.SetInt("water", water);
            PlayerPrefs.SetInt("seeds", seeds);
            PlayerPrefs.SetInt("day", day);
            PlayerPrefs.SetInt("harvest", harvest);
            PlayerPrefs.SetInt(CompletedKey, finishedStages);
            FlushCheckpoint();
        }

        void SelectNextTarget()
        {
            if (!busy) FocusSite((chosen + 1) % (Beds.Length + 1));
        }

        void Interact()
        {
            if (busy || mode != ScreenMode.Play) return;
            visibleHint=null;
            if(!duel && !carrying && story.Complete && PlayerPrefs.GetInt(BedLessonKey)==0)
            {
                WatchBed();
                return;
            }
            Vector3 p = chosen == 3 ? Tap : Beds[chosen];
            if (Vector3.Distance(hero.position, p) > 2.05f) { message = "closer"; return; }
            if (chosen == 3)
            {
                if (tool != Tool.Can) { Wrong("pick_can"); return; }
                if (water >= 3) { message = "full"; return; }
                if(hero.position.z<Tap.z+.385f)
                {
                    message="tap_front";
                    visibleHint=null;
                    FocusSite(3);
                    return;
                }
                StartCoroutine(Perform(Act.Fill, p));
                return;
            }
            int stage = beds[chosen];
            if (tool == Tool.Trowel && stage == 0) StartCoroutine(Perform(Act.Dig, p));
            else if (tool == Tool.Seed && stage == 1 && seeds > 0) StartCoroutine(Perform(Act.Sow, p));
            else if (tool == Tool.Trowel && stage == 2) StartCoroutine(Perform(Act.Cover, p));
            else if (tool == Tool.Can && stage == 3 && water > 0) StartCoroutine(Perform(Act.Water, p));
            else if (tool == Tool.Hand && stage == 6) StartCoroutine(Perform(Act.Harvest, p));
            else if (tool == Tool.Can && stage >= 4)
            {
                if(duel) Wrong("already_wet");
                else message="already_wet";
            }
            else if (tool == Tool.Can && water == 0) Wrong("empty");
            else if (tool == Tool.Seed && stage == 0) Wrong("dig_first");
            else Wrong(stage == 1 ? "sow_hint" : stage == 2 ? "cover_hint" : "check_stage");
        }

        void Wrong(string key) { message = key; mistakes++; }

        IEnumerator Perform(Act action, Vector3 target)
        {
            busy = true;
            StopMoving();
            int bedIndex=chosen;
            var stepText=GardenGoal();
            gardenFocus.Select(bedIndex);
            touchButtons.Clear();
            bool fill=action==Act.Fill;
            yield return SettleAt(target,fill);
            // Never spend a seed, water or a challenge point when a bystander,
            // basket or planter prevented the short automatic approach.
            if(!ClearToWork(target,fill))
            {
                message=fill?"tap_front":"clear_path";
                visibleHint=null;
                hamza.Crouch(0);
                busy=false;
                yield break;
            }
            yield return ActOut(action,target);
            switch (action)
            {
                case Act.Dig: beds[bedIndex] = 1; message = "sow_hint"; break;
                case Act.Sow:
                    beds[bedIndex] = 2;
                    seeds--;
                    Equip(seeds > 0 ? Tool.Seed : Tool.Hand);
                    message = "cover_hint";
                    break;
                case Act.Cover:
                    beds[bedIndex] = 3;
                    if (!duel) finishedStages = Mathf.Max(finishedStages, 1);
                    message = "water_hint";
                    if(water==0) FocusSite(3);
                    break;
                case Act.Fill:
                    water = 3;
                    message = "filled";
                    for(int i=0;i<beds.Length;i++)
                        if(beds[i]==3) { FocusSite(i); break; }
                    break;
                case Act.Water: water--; beds[bedIndex] = 4; message = "wait"; break;
                case Act.Harvest:
                    Celebrate();
                    beds[bedIndex] = 0; seeds += 2; harvest++; ShowHarvest(); message = "picked";
                    if (!duel)
                    {
                        finishedStages = Mathf.Max(finishedStages, 2);
                        LaterVisit(false);
                    }
                    if (duel)
                    {
                        scores[player] = Mathf.Max(0, 120 - mistakes * 10 - (Mathf.FloorToInt(Time.time) - timerStart) / 4);
                        mode = player == 0 ? ScreenMode.Pass : ScreenMode.Results;
                    }
                    break;
            }
            if(!duel && story.ReadyForNextLevel) project.BedAction(stepText,action==Act.Harvest);
            ShowCan(CanLevel);
            RefreshBeds();
            Save();
            busy = false;
        }

        void AdvanceDay()
        {
            if (busy || !System.Array.Exists(beds, stage => stage is 4 or 5)) return;
            StartCoroutine(NightToMorning());
        }

        static Rect Layout
        {
            get
            {
                var safe = Screen.safeArea;
                float pad = Mathf.Clamp(Screen.height * .027f, 8, 24);
                return new Rect(safe.x + pad, Screen.height - safe.yMax + pad, safe.width - 2 * pad, safe.height - 2 * pad);
            }
        }

        struct HitArea
        {
            public Rect Rect;
            public System.Action Action;
            public int Target;
        }
        readonly List<HitArea> buttons = new();
        readonly Dictionary<int, HitArea> touchButtons = new();

        void DrawStick()
        {
            float radius = StickRadius;
            if (moveFinger < 0) return;
            bool running=stick.sqrMagnitude>radius*radius*Stride.WalkRing*Stride.WalkRing && !carrying;
            var accent=running?Sand:Mint;
            var old=Hud.tint;
            Hud.tint=new Color(.022f,.093f,.096f,.48f);
            Hud.Picture(Around(anchor,radius*2),Disc);
            Hud.tint=new Color(1,.98f,.86f,.57f);
            Hud.Picture(Around(anchor,radius*2),stickRing);
            Hud.tint=accent;
            Hud.Picture(Around(anchor,radius*2*Stride.WalkRing),stickRing);
            // Centre mark and a contrasting rim remain legible over sunlit stone.
            Hud.Picture(Around(anchor,.085f*radius),Disc);
            // Direction ticks also give the thumb a visual speed scale.
            Vector2 pointer=stick.normalized;
            for(int tick=1;tick<=6;tick++)
            {
                float t=tick/7f;
                if(stick.sqrMagnitude<=t*t*radius*radius) break;
                Hud.Picture(Around(anchor+pointer*(radius*t),.045f*radius),Disc);
            }
            Hud.tint=Ink;
            Hud.Picture(Around(anchor+stick,.658f*radius),Disc);
            Hud.tint=accent;
            Hud.Picture(Around(anchor+stick,.592f*radius),Disc);
            Hud.tint=old;
        }

        Texture2D disc, stickRing;
        Texture2D Disc
        {
            get
            {
                if (disc) return disc;
                const int n=160;
                disc=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                stickRing=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                var center=Vector2.one*((n-1)*.5f);
                for(int y=0;y<n;y++)
                    for(int x=0;x<n;x++)
                    {
                        float d=n*.5f-Vector2.Distance(new Vector2(x,y),center);
                        float outer=Mathf.Clamp01(d);
                        disc.SetPixel(x,y,new Color(1,1,1,outer));
                        stickRing.SetPixel(x,y,new Color(1,1,1,outer*Mathf.Clamp01(2.55f-d)));
                    }
                disc.Apply(false,true);
                stickRing.Apply(false,true);
                return disc;
            }
        }

        void Home()
        {
            if (busy) return;
            ResetStick();
            lookFinger = -1;
            LeaveOverview();
            EnsureGarden();
            ShowCrops(false);
            savedSeeds = PlayerPrefs.GetInt("seeds",3);
            savedHarvest = PlayerPrefs.GetInt("harvest",0);
            savedDay = PlayerPrefs.GetInt("day",1);
            marketTrip=false;
            mode = ScreenMode.Home;
            onMission=false;
            SyncStory();
            EnterLobby();
        }

        void StartGarden() => StartTurn(false);
        void StartDuel() => StartTurn(true);
        void SecondTurn() { player = 1; StartTurn(true, true); }

        static string EnglishHint(string key) => key switch
        {
            "basket_space" => "Find a clear spot to put down the basket.",
            "basket_held" => "You're carrying the basket.",
            "basket_down" => "The basket is back on the ground.",
            "clear_path" => "Walk to a clear side of the bed and try again.",
            "closer" => "Walk closer to the selected spot.",
            "tap_front" => "Walk around to the blue tiles in front of the tap.",
            "pick_can" => "Choose the watering can at the tap.",
            "full" => "The can is full.",
            "sow_hint" => "Put a seed in the hole.",
            "cover_hint" => "Cover the bean with the trowel.",
            "water_hint" => "Fill your can at the tap, then water the soil.",
            "filled" => "The can is full. Go back to your planted bed.",
            "wait" => "Tap Next day to watch it grow.",
            "picked" => "Harvested. You saved two beans for replanting.",
            "harvest_hint" => "The pods are ready. Pick them by hand.",
            "already_wet" => "The soil is already moist. Give the plant time.",
            "empty" => "The can is empty. Fill it at the tap.",
            "dig_first" => "Dig a small hole first.",
            "check_stage" => "Check the bed and choose a tool for its current stage.",
            _ => "Left thumb to walk. Right thumb to look."
        };
    }
}
