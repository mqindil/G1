using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame : MonoBehaviour
    {
        enum ScreenMode { Language, Home, Map, Play, Inventory, Pass, Results, Journal, GardenMap, Pause }
        enum Tool { Trowel, Seed, Can, Hand }
        enum Act { Dig, Sow, Cover, Fill, Water, Harvest }
        static readonly Vector3[] Beds = { new(-2.7f, 0, 0), Vector3.zero, new(2.7f, 0, 0) };
        static readonly Vector3 Tap = new(-5.1f, 0, 1.6f);
        readonly Dictionary<string, Texture2D> labels = new();
        readonly Transform[] bedRoots = new Transform[3];
        Transform hero, arm, hand, held, scenery, rightForearm, rightPalm;
        Transform basket, basketGrip;
        BoxCollider basketCollider;
        bool carrying;
        static readonly Vector3 BasketHome = new(2.25f, 0, 2.05f);
        static readonly Vector3 GripOffset = new(.088f, -.405f, .126f);
        Vector3 previousMouse;
        Transform[] thighs, shins, boots, sleeves;
        float walkSpeed;
        float hintUntil;
        string visibleHint;
        CharacterController body;
        Camera view;
        bool gardenReady;
        ScreenMode mode;
        Tool tool;
        bool arabic, first, busy, duel;
        int chosen = 1, water, seeds = 3, day = 1, harvest, mistakes, player, timerStart;
        int[] beds = new int[3], scores = new int[2];
        string message = "start_hint";
        float yaw = 180, pitch = 16, desiredYaw=180, desiredPitch=16, stride;
        Vector3 velocity;
        Vector2 anchor, stick, move;
        int moveFinger = -1, lookFinger = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Courtyard") return;
            new GameObject("Growing Street Game").AddComponent<GardenGame>();
        }

        void Awake()
        {
            UnityEngine.Screen.orientation = ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate = 60;
            Input.simulateMouseWithTouches = false;
            view = new GameObject("Follow camera").AddComponent<Camera>();
            view.gameObject.AddComponent<AudioListener>();
            view.backgroundColor = ColorOf("A9C8D3");
            view.clearFlags = CameraClearFlags.SolidColor;
            view.fieldOfView = 57;
            view.allowHDR = false;
            view.allowMSAA = true;
            view.nearClipPlane = .065f;
            view.farClipPlane = 90;
            LoadAdventure();
        }

        void EnsureGarden()
        {
            if (gardenReady) return;
            scenery = new GameObject("Courtyard geometry").transform;
            CourtyardArt.Build(scenery);
            for (int i = 0; i < Beds.Length; i++)
            {
                var p = Beds[i];
                BuildPlanter(p);
                bedRoots[i] = Group(transform, "Bed contents", p);
            }
            BuildTap();
            BuildHerbShelf();
            BuildHero();
            BuildBasket();
            BuildFamily();

            gardenReady = true;
        }

        readonly GameObject[] herbPots = new GameObject[3];

        void BuildHerbShelf()
        {
            var shelf = Group(transform, "Family herb shelf", Tap + new Vector3(1.65f,0,-.8f));
            Box(shelf,"Cedar bench",0,.52f,0,1.34f,.09f,.43f,"95714F",true);
            foreach (int side in new[] {-1,1})
                Box(shelf,"Bench support",side*.54f,.25f,0,.11f,.50f,.34f,"816349",true);
            for (int i = 0; i < herbPots.Length; i++)
            {
                var pot = Group(shelf,"Harvest keepsake",new Vector3((i-1)*.40f,.57f,0));
                Shape(pot,"Tin planter",PrimitiveType.Cylinder,Vector3.up*.11f,new Vector3(.28f,.11f,.28f),"A9ABA1");
                Shape(pot,"Painted stripe",PrimitiveType.Cylinder,Vector3.up*.12f,new Vector3(.284f,.023f,.284f),"398C89");
                for (int leaf = 0; leaf < 8; leaf++)
                {
                    float angle = leaf * 137.5f;
                    var pivot = Group(pot,"Sprig",Vector3.up*(.24f + leaf*.012f));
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

        void BuildTap()
        {
            var root = Group(transform, "Garden tap", Tap);
            Box(root, "Limestone splashback", 0,.81f,-.24f,1.12f,1.62f,.16f,"D9C9A9",true);
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 5; col++)
                    Box(root,"Glazed tile",(col-2)*.204f,.61f+row*.202f,-.148f,
                        .197f,.196f,.027f,(row+col)%2 == 0 ? "38858E" : "327181");
            Box(root,"Basin back lip",0,.29f,-.13f,.81f,.12f,.075f,"CBBA99");
            foreach (int side in new[] {-1,1})
                Box(root,"Basin side lip",side*.38f,.29f,.10f,.07f,.12f,.48f,"CBBA99");
            Box(root,"Basin front lip",0,.29f,.32f,.81f,.12f,.07f,"CBBA99");
            Box(root, "Stone base", 0, .13f, 0, .78f, .24f, .68f, "C0B5A0", true);
            Shape(root, "Pipe", PrimitiveType.Cylinder, Vector3.up * .64f,
                new Vector3(.11f, .59f, .11f), "8B9D8B", true);
            Box(root, "Spout", 0, 1.21f, .13f, .12f, .10f, .39f, "B3A071", true);
            Box(root, "Valve", 0, 1.31f, 0, .28f, .05f, .075f, "AF674E");
        }

        AudioSource gardenAudio;
        AudioClip footfall, pour;
        float stepDistance;

        void BuildHero()
        {
            hero = Group(transform, "Hamza", new Vector3(0, .05f, 2.45f));
            gardenAudio = hero.gameObject.AddComponent<AudioSource>();
            footfall = Resources.Load<AudioClip>("Sound/step");
            pour = Resources.Load<AudioClip>("Sound/pour");
            hero.gameObject.layer = 2;
            body = hero.gameObject.AddComponent<CharacterController>();
            body.radius = .308f;
            body.skinWidth = .032f;
            body.height = 1.83f;
            body.center = new Vector3(0, .915f, 0);
            body.stepOffset = .12f;
            body.minMoveDistance = 0;
            BuildAmbience();
            CourtyardCharacter.Garment(hero, "Oxford overshirt", "DBA449",
                new(.19f,.81f,.14f), new(.224f,.84f,.161f), new(.205f,1.01f,.146f),
                new(.231f,1.16f,.165f), new(.261f,1.25f,.144f), new(.19f,1.30f,.126f), new(.091f,1.345f,.088f));
            heroHead=FamilyFaces.Create(hero,0,new Vector3(0,1.375f,.015f),1.04f);
            thighs = new Transform[2];
            shins = new Transform[2];
            boots = new Transform[2];
            sleeves = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float sign = i == 0 ? -1 : 1;
                thighs[i] = CourtyardCharacter.Garment(hero, "Trouser thigh", "454F59",
                    new(.45f,-.57f,.48f), new(.54f,-.34f,.54f), new(.50f,.18f,.50f), new(.42f,.54f,.43f));
                shins[i] = CourtyardCharacter.Garment(hero, "Trouser leg", "454F59",
                    new(.48f,-.54f,.49f), new(.52f,-.24f,.52f), new(.43f,.36f,.44f), new(.45f,.51f,.45f));
                boots[i] = Group(hero, "Boot", Vector3.zero);
                Box(boots[i], "Flat boot sole", 0, .023f, .061f, .184f, .046f, .286f, "432E22");
                Ball(boots[i], "Leather upper", new Vector3(0, .088f, .067f),
                    new Vector3(.182f, .142f, .285f), "785739");
                Ball(boots[i], "Ankle", new Vector3(0, .141f, -.008f),
                    new Vector3(.168f, .188f, .151f), "705039");
                var shoulder = Group(hero, "Shoulder pivot", new Vector3(sign * .28f, 1.25f, .025f));
                sleeves[i] = shoulder;
                CourtyardCharacter.Garment(shoulder,"Rolled sleeve","DBA449",
                    new(.074f,-.23f,.079f),new(.079f,-.195f,.085f),new(.072f,-.15f,.081f),
                    new(.084f,-.066f,.088f),new(.073f,.009f,.074f),new(.02f,.053f,.02f));
                Shape(shoulder,"Folded cuff",PrimitiveType.Cylinder,new Vector3(0,-.209f,0),new Vector3(.164f,.02f,.177f),"B67C35");
                var forearm = Ball(shoulder, "Forearm", new Vector3(0, -.275f, 0), new Vector3(.11f, .25f, .11f), "D79A70");
                var palm = Ball(shoulder, "Hand", new Vector3(0, -.405f, 0), new Vector3(.087f, .129f, .098f), "D79A70");
                Ball(palm, "Thumb", new Vector3(-sign * .40f, .08f, .20f),
                    new Vector3(.42f, .55f, .50f), "D79A70");
                if (i == 1) { rightForearm = forearm; rightPalm = palm; }
            }
            Ball(hero, "Trouser waist", new Vector3(0, .836f, 0), new Vector3(.40f, .33f, .31f), "454F59");
            Ball(hero, "Neck", new Vector3(0, 1.37f, .015f), new Vector3(.185f, .25f, .178f), "D79A70");
            basketGrip = Group(sleeves[0], "Basket grip", new Vector3(-.065f, -.416f, .055f));
            arm = sleeves[1];
            hand = Group(arm, "Tool grip", GripOffset);
            var sack=CourtyardCharacter.Garment(hero,"Waxed canvas rucksack","7B6545",
                new(.001f,.862f,.001f),new(.178f,.88f,.087f),new(.193f,.94f,.114f),
                new(.188f,1.201f,.108f),new(.161f,1.276f,.084f),new(.074f,1.306f,.051f),new(.001f,1.306f,.001f));
            sack.localPosition=Vector3.back*.206f;
            Box(hero,"Flap",0,1.189f,-.308f,.32f,.132f,.036f,"9D7648");
            Box(hero,"Leather patch",0,1.20f,-.332f,.091f,.055f,.016f,"6A3E27");
            Box(hero,"Stitched edge",0,1.134f,-.332f,.3f,.008f,.008f,"D6B879");
            for(int j=0;j<5;j++) Ball(hero,"Button",new Vector3(0,.908f+j*.075f,.182f),
                new Vector3(.018f,.018f,.008f),"805C33");
            var pocket = CourtyardCharacter.Garment(hero, "Canvas gusset pocket", "AF8153",
                new(.100f,.932f,.036f), new(.146f,.958f,.060f), new(.143f,1.052f,.061f),
                new(.120f,1.074f,.046f), new(.001f,1.081f,.001f));
            pocket.localPosition = new Vector3(0,0,-.287f);
            Box(hero, "Overshirt placket", 0, 1.08f, .161f, .047f, .34f, .025f, "F2D6AB");
            for (int side = -1; side <= 1; side += 2)
            {
                Box(hero, "Canvas shoulder strap", side * .146f, 1.16f, .153f, .056f, .29f, .045f, "606B4A")
                    .localRotation = Quaternion.Euler(-15, 0, side * 9);
                Box(hero, "Backpack leather strap", side * .082f, 1.08f, -.327f, .041f, .29f, .032f, "826043");
                Box(hero, "Brass strap buckle", side * .082f, 1.015f, -.351f, .05f, .055f, .019f, "D7A65B");
            }
        }

        void BuildBasket()
        {
            basket = Group(transform, "Harvest basket", BasketHome);
            basketCollider = basket.gameObject.AddComponent<BoxCollider>();
            basketCollider.center = new Vector3(0, .19f, 0);
            basketCollider.size = new Vector3(.64f, .38f, .49f);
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
                if (!Physics.Raycast(place + Vector3.up * .4f, Vector3.down, out RaycastHit hit,
                    .85f, 1, QueryTriggerInteraction.Ignore) || hit.point.y > .08f ||
                    Physics.CheckBox(hit.point + Vector3.up * .22f, new Vector3(.34f, .18f, .26f),
                        hero.rotation, 1, QueryTriggerInteraction.Ignore))
                {
                    message = "basket_space";
                    return;
                }
                place = hit.point;
            }
            StartCoroutine(AnimateBasket(place));
        }

        IEnumerator AnimateBasket(Vector3 place)
        {
            busy = true;
            ResetStick();
            lookFinger = -1;
            bool pickingUp = !carrying;
            basketCollider.enabled = false;
            basket.SetParent(transform, true);
            Vector3 origin = basket.position;
            Quaternion rotation = basket.rotation;
            for (float elapsed = 0; elapsed < .36f; elapsed += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0, 1, elapsed / .36f);
                sleeves[0].localRotation = Quaternion.Euler(-45 * Mathf.Sin(t * Mathf.PI), 0, 0);
                basket.SetPositionAndRotation(
                    Vector3.Lerp(origin, pickingUp ? basketGrip.TransformPoint(Vector3.down * .375f) : place, t)
                        + Vector3.up * (.26f * Mathf.Sin(t * Mathf.PI)),
                    Quaternion.Slerp(rotation, hero.rotation, t));
                yield return null;
            }
            carrying = pickingUp;
            sleeves[0].localRotation = Quaternion.Euler(carrying?-12:0,0,carrying?-32:0);
            basket.SetParent(carrying ? basketGrip : transform, false);
            basket.SetPositionAndRotation(carrying ? basketGrip.TransformPoint(Vector3.down * .375f) : place, hero.rotation);
            basketCollider.enabled = !carrying;
            UpdateHeroVisibility();
            message = carrying ? "basket_held" : "basket_down";
            busy = false;
        }

        readonly List<Transform> neighbours = new();

        void BuildFamily()
        {
            AddNeighbor("Omar", new Vector3(3.95f, 0, -1.18f), "294968", false, 1.046f);
            AddNeighbor("Grandma", new Vector3(5.9f, 0, 3.5f), "8D526B", true, 1.118f);
            AddNeighbor("Grandpa", new Vector3(-4.5f, 0, -1.7f), "A0885E", false, 1.168f);
        }

        void AddNeighbor(string name, Vector3 position, string clothing, bool scarf, float scale)
        {
            var model = Group(transform, name, position+Vector3.up*.009f);
            model.localScale = Vector3.one * scale;
            model.localRotation = Quaternion.Euler(0, name == "Grandma" ? -42 : 22, 0);
            var collider = model.gameObject.AddComponent<CapsuleCollider>();
            collider.radius = .22f; collider.height = 1.64f; collider.center = Vector3.up * .82f;
            float hem = scarf || name == "Grandpa" ? .27f : .76f;
            CourtyardCharacter.Garment(model, "Tailored garment", clothing,
                new(.239f,hem,.174f), new(.226f,hem+.08f,.16f), new(.188f,.91f,.139f),
                new(.215f,1.11f,.155f), new(.239f,1.20f,.138f), new(.090f,1.27f,.086f));
            neighbours.Add(model);
            int portrait = scarf ? 2 : name=="Omar" ? 1 : 3;
            Ball(model,"Neck",new Vector3(0,1.293f,.005f),new Vector3(.164f,.221f,.16f),"C78460");
            var face=FamilyFaces.Create(model,portrait,new Vector3(0,1.296f,.012f),portrait==1 ? .98f:.93f);
            familyHeads.Add(face);
            for(int j=0;j<4;j++)
                Ball(model,"Shirt button",new Vector3(0,1.185f-j*.064f,.155f),Vector3.one*.022f,"E2C699");
            foreach (int side in new[] { -1, 1 })
            {
                Ball(model, "Leg", new Vector3(side * .112f, .40f, 0), new Vector3(.17f, .69f, .21f), scarf ? clothing : "746650");
                Ball(model, "Shoe", new Vector3(side * .112f, .081f, .05f), new Vector3(.19f, .13f, .29f), "654839");
                Ball(model, "Arm", new Vector3(side * .247f, .96f, .015f), new Vector3(.12f, .45f, .13f), clothing);
                Ball(model, "Hand", new Vector3(side * .249f, .73f, .025f), Vector3.one * .11f, "D49B75");
                Box(model,"Shoe sole",side*.112f,.027f,.05f,.182f,.045f,.278f,"40342D");
            }
        }

        void Equip(Tool next)
        {
            tool = next;
            if (held) { held.gameObject.SetActive(false); Destroy(held.gameObject); }
            held = Group(hand, next.ToString(), Vector3.zero);
            if (tool == Tool.Trowel)
            {
                Box(held, "Handle", 0, 0, .10f, .064f, .064f, .22f, "A98155");
                Shape(held,"Ferrule",PrimitiveType.Cylinder,Vector3.forward*.19f,new Vector3(.068f,.034f,.068f),"D7A65B").localRotation=Quaternion.Euler(90,0,0);
                var blade=CourtyardCharacter.Garment(held,"Trowel scoop","398C89",
                    new(.023f,.19f,.012f),new(.079f,.258f,.021f),new(.072f,.326f,.017f),new(.01f,.432f,.005f));
                blade.localRotation=Quaternion.Euler(90,0,0);
            }
            if (tool == Tool.Seed)
                Ball(held, "Bean", Vector3.forward * .055f, new Vector3(.091f, .044f, .067f), "A56544");
            if (tool == Tool.Can)
            {
                var shell = CourtyardCharacter.Garment(held, "Enamel watering can", "398C89",
                    new(.12f,-.31f,.13f), new(.147f,-.29f,.146f), new(.141f,-.13f,.143f),
                    new(.118f,-.095f,.119f));
                shell.localPosition = Vector3.forward * .055f;
                Shape(held,"Can base",PrimitiveType.Cylinder,new Vector3(0,-.306f,.055f),new Vector3(.265f,.012f,.265f),"307571");
                Shape(held,"Can lip",PrimitiveType.Cylinder,new Vector3(0,-.097f,.055f),new Vector3(.251f,.008f,.251f),"7EC2AD");
                Shape(held,"Can opening",PrimitiveType.Cylinder,new Vector3(0,-.088f,.055f),new Vector3(.214f,.004f,.214f),"183C3F");
                for (int side = -1; side <= 1; side += 2)
                    Box(held, "Handle upright", 0, -.05f, .053f + side * .095f, .026f,.114f,.027f,"558981");
                Box(held, "Carry grip", 0,0,.053f,.032f,.032f,.215f,"B3A071");
                var spout = Box(held, "Pouring neck", 0,-.159f,.251f,.044f,.045f,.25f,"398C89");
                spout.localRotation = Quaternion.Euler(-30,0,0);
                Ball(held, "Brass sprinkler rose", new Vector3(0,-.09f,.368f),
                    new Vector3(.095f,.075f,.05f),"B3A071");
            }
        }

        void RefreshBeds()
        {
            for (int i = 0; i < beds.Length; i++)
            {
                var root = bedRoots[i];
                foreach (Transform item in root) { item.gameObject.SetActive(false); Destroy(item.gameObject); }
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

                if (stage < 5) continue;
                float height = stage == 5 ? .31f : .66f;
                Shape(root, "Stem", PrimitiveType.Cylinder, Vector3.up * (.31f + height / 2),
                    new Vector3(.035f, height / 2, .035f), "5E8A4E");
                for (int j = 0; j < (stage == 5 ? 3 : 6); j++)
                {
                    float sign = j % 2 == 0 ? 1 : -1;
                    Ball(root, "Bean leaf", new Vector3(sign * .12f, .42f + j * height / 8, 0),
                        new Vector3(.25f, .062f, .145f), j % 2 == 0 ? "82AB56" : "64934C")
                       .localRotation = Quaternion.Euler(0, j * 57, sign * 12);
                    if (stage == 6 && j % 2 == 0)
                        Ball(root, "Bean pod", new Vector3(sign * .09f, .39f + j * height / 8, .065f),
                            new Vector3(.066f, .22f, .065f), "8FB858");
                }
            }
        }

        void Update()
        {
            ReadButtons();
            if (mode == ScreenMode.Map) ReadMapGesture();
            if (Input.GetKeyDown(KeyCode.Escape) && !busy) NavigateBack();
            if (mode != ScreenMode.Play || busy) return;
            ReadInput();
            yaw = Mathf.LerpAngle(yaw, desiredYaw, 1-Mathf.Exp(-20f*Time.deltaTime));
            pitch = Mathf.Lerp(pitch, desiredPitch, 1-Mathf.Exp(-20f*Time.deltaTime));
            Nearby();
            if (Input.GetKeyDown(KeyCode.I)) { OpenInventory(); return; }
            if (Input.GetKeyDown(KeyCode.Tab)) SelectNextTarget();
            if (Input.GetKeyDown(KeyCode.E)) Interact();
            if (Input.GetKeyDown(KeyCode.F)) MoveBasket();
            if (busy) return;
            Vector3 motion = Quaternion.Euler(0, yaw, 0) * new Vector3(move.x, 0, move.y);
            if (first)
                hero.rotation = Quaternion.Euler(0, yaw, 0);
            else if (motion.sqrMagnitude > .0001f)
                hero.rotation = Quaternion.Slerp(hero.rotation, Quaternion.LookRotation(motion), 1 - Mathf.Exp(-16 * Time.deltaTime));
            Vector3 before = hero.position;
            velocity = Vector3.MoveTowards(velocity,motion*3.45f,Time.deltaTime*(motion.sqrMagnitude>.01f?16:24));
            body.Move((velocity + Vector3.down * 4f) * Time.deltaTime);
            Vector3 traveled = hero.position - before;
            traveled.y = 0;
            walkSpeed = Mathf.Clamp01(traveled.magnitude / Mathf.Max(.001f, Time.deltaTime * 3.45f));
            stepDistance += traveled.magnitude;
            if (stepDistance >= .47f && body.isGrounded)
            {
                stepDistance %= .47f;
                if (footfall) gardenAudio.PlayOneShot(footfall, .42f);
            }
            if (Vector3.Distance(hero.position,Site(chosen))<1.44f) focusUntil=0;
            if (Time.unscaledTime >= focusUntil && traveled.sqrMagnitude > .00001f)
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
            stride += traveled.magnitude / .94f;
            float swing = Mathf.Sin(stride * Mathf.PI * 2) * 30 * walkSpeed;
            sleeves[0].localRotation = Quaternion.Euler(carrying ? -12 : -swing * .65f, 0, carrying ? -32 : 0);
            arm.localRotation = Quaternion.Euler(first ? -56 : -29 + swing*.12f, 0, tool==Tool.Can?13:4);
        }

        void PoseFeet()
        {
            float speed = mode == ScreenMode.Play && !busy ? walkSpeed : 0;
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -.125f : .125f;
                float phase = Mathf.Repeat(stride + .5f * i, 1);
                const float stance = .60f;
                float progress = phase < stance ? phase / stance : (phase - stance) / (1 - stance);
                float forward = (phase < stance ? Mathf.Lerp(.29f, -.29f, progress)
                    : Mathf.Lerp(-.29f, .29f, Mathf.SmoothStep(0, 1, progress))) * speed;
                float lift = phase < stance ? 0 : Mathf.Sin(progress * Mathf.PI) * .15f * speed;
                Vector3 footprint = hero.TransformPoint(new Vector3(side, 0, forward));
                float floor = hero.position.y - body.skinWidth;
                if (Physics.Raycast(footprint + Vector3.up * .20f, Vector3.down, out RaycastHit hit,
                    .50f, 1 << 0, QueryTriggerInteraction.Ignore) && hit.normal.y > .65f)
                    floor = hit.point.y;
                Vector3 foot = hero.InverseTransformPoint(new Vector3(footprint.x, floor + lift, footprint.z));
                boots[i].localPosition = foot;
                Vector3 hip = new(side, .884f, 0);
                Vector3 ankle = foot + Vector3.up * .146f;
                Vector3 axis = ankle - hip;
                Vector3 bend = Vector3.ProjectOnPlane(Vector3.forward, axis).normalized;
                float bendDepth = Mathf.Sqrt(Mathf.Max(.0016f, .385f * .385f - axis.sqrMagnitude * .25f));
                Vector3 knee = (hip + ankle) * .5f + bend * bendDepth;
                PoseSegment(thighs[i], hip, knee, .218f, .025f);
                PoseSegment(shins[i], knee, ankle, .180f, .025f);
            }
        }

        static void PoseSegment(Transform part, Vector3 from, Vector3 to, float width, float overlap)
        {
            Vector3 segment = to - from;
            part.localPosition = (from + to) * .5f;
            part.localRotation = Quaternion.FromToRotation(Vector3.up, segment);
            part.localScale = new Vector3(width, segment.magnitude + overlap, width);
        }

        void LateUpdate()
        {
            if (!gardenReady || view.cullingMask == 0) return;
            UpdateWorldMood();
            PoseFeet();
            if (mode == ScreenMode.Play)
                foreach (var neighbour in neighbours)
                {
                    Vector3 toward = hero.position - neighbour.position;
                    toward.y = 0;
                    if (toward.sqrMagnitude > .2f && toward.sqrMagnitude < 8)
                        neighbour.rotation = Quaternion.RotateTowards(neighbour.rotation,
                            Quaternion.LookRotation(toward), 65 * Time.deltaTime);
                }
            var rotation = Quaternion.Euler(pitch, yaw, 0);

            Vector3 target = hero.position + Vector3.up * (first ? 1.63f : 1.28f);
            if (first) target += rotation * Vector3.forward * .15f;
            Vector3 offset = first ? Vector3.zero : rotation * new Vector3(.79f, .29f, -3.35f);
            if (offset.sqrMagnitude > 0 && Physics.SphereCast(target, .17f, offset.normalized,
                out RaycastHit hit, offset.magnitude, 1 << 0, QueryTriggerInteraction.Ignore))
                offset = offset.normalized * Mathf.Max(.22f, hit.distance - .08f);
            view.transform.SetPositionAndRotation(target + offset,
                first ? rotation : Quaternion.LookRotation(target + rotation * Vector3.right * .49f - (target + offset)));
            if (first)
            {
                var grip = view.transform.TransformPoint(new Vector3(.33f, -.34f, .62f));
                if (!busy) hand.position = grip;
            }
            else if (!busy) hand.localPosition = GripOffset;
            if (carrying && !first)
            {
                basket.rotation = hero.rotation;
                basket.position = basketGrip.position - Vector3.up*.375f;
            }
            if (!busy) hand.rotation=Quaternion.Euler(first?pitch-5:tool==Tool.Can?0:8,hero.eulerAngles.y,0);
            if (!first)
            {
                var wrist = hand.localPosition - Vector3.forward * .035f;
                var elbow = new Vector3(.015f, -.20f, -.02f);
                rightPalm.localPosition = wrist;
                PoseSegment(rightForearm, elbow, wrist, .101f, .065f);
            }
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
                    float radius = Mathf.Clamp(Screen.height * .105f, 26, 95);
                    Vector2 offset = p - anchor;
                    stick = Vector2.ClampMagnitude(offset, radius);
                    float amount = Mathf.Pow(Mathf.InverseLerp(.14f, 1, stick.magnitude / radius), 1.4f);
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
                Vector3 mouse = Input.mousePosition;
                if (Input.GetMouseButton(1) && !Input.GetMouseButtonDown(1)) Look(mouse - previousMouse);
                previousMouse = mouse;
            }
#endif
        }

        void Look(Vector2 delta)
        {
            desiredYaw = Mathf.Repeat(desiredYaw + delta.x * 125 / Mathf.Max(480, Screen.height), 360);
            desiredPitch = Mathf.Clamp(desiredPitch - delta.y * 100 / Mathf.Max(480, Screen.height), -25, 59);
        }

        void ResetStick() { moveFinger = -1; stick = move = Vector2.zero; velocity=Vector3.zero; }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) { ResetStick(); lookFinger = -1; touchButtons.Clear(); }
        }

        void ToggleCamera()
        {
            first = !first;
            UpdateHeroVisibility();
        }

        void UpdateHeroVisibility()
        {
            foreach (Renderer r in hero.GetComponentsInChildren<Renderer>())
                r.enabled = !first || r.transform.IsChildOf(hand);
            foreach (Renderer r in basket.GetComponentsInChildren<Renderer>())
                r.enabled = true;
            if (!carrying) return;
            basket.SetParent(first ? view.transform : basketGrip, false);
            basket.localPosition = first ? new Vector3(-.39f, -.61f, .78f) : Vector3.down * .375f;
            basket.localRotation = Quaternion.identity;
        }

        void StartTurn(bool challenge, bool second = false)
        {
            EnsureGarden();
            view.cullingMask = ~0;
            if(breeze) breeze.UnPause();
            duel = challenge;
            if (!second) { player = 0; scores = new int[2]; }
            if (first) ToggleCamera();
            sleeves[0].localRotation=Quaternion.identity;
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
            hero.position = new Vector3(0, .05f, 2.08f);
            body.enabled = true;
            carrying = false;
            basket.SetParent(transform, false);
            basket.SetPositionAndRotation(BasketHome, Quaternion.identity);
            basketCollider.enabled = true;
            UpdateHeroVisibility();
            desiredYaw=yaw=180; desiredPitch=pitch=15;
            velocity=Vector3.zero;
            helper=-1;
            walkSpeed = 0;
            hintUntil = Time.unscaledTime + 5;
            visibleHint = null;
            focusUntil = 0;
            hero.rotation = Quaternion.Euler(0, yaw, 0);
            timerStart = Mathf.FloorToInt(Time.time);
            RefreshBeds();
            Equip(beds[chosen] switch { 1 => Tool.Seed, 3 => Tool.Can, 6 => Tool.Hand, _ => Tool.Trowel });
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
            PlayerPrefs.Save();
        }

        void SelectNextTarget()
        {
            if (!busy) FocusSite((chosen + 1) % (Beds.Length + 1));
        }

        void Interact()
        {
            if (busy || mode != ScreenMode.Play) return;
            visibleHint=null;
            Vector3 p = chosen == 3 ? Tap : Beds[chosen];
            if (Vector3.Distance(hero.position, p) > 2.05f) { message = "closer"; return; }
            if (chosen == 3)
            {
                if (tool != Tool.Can) { Wrong("pick_can"); return; }
                if (water >= 3) { message = "full"; return; }
                StartCoroutine(Perform(Act.Fill, p));
                return;
            }
            int stage = beds[chosen];
            if (tool == Tool.Trowel && stage == 0) StartCoroutine(Perform(Act.Dig, p));
            else if (tool == Tool.Seed && stage == 1 && seeds > 0) StartCoroutine(Perform(Act.Sow, p));
            else if (tool == Tool.Trowel && stage == 2) StartCoroutine(Perform(Act.Cover, p));
            else if (tool == Tool.Can && stage == 3 && water > 0) StartCoroutine(Perform(Act.Water, p));
            else if (tool == Tool.Hand && stage == 6) StartCoroutine(Perform(Act.Harvest, p));
            else if (tool == Tool.Can && stage >= 4) Wrong("already_wet");
            else if (tool == Tool.Can && water == 0) Wrong("empty");
            else if (tool == Tool.Seed && stage == 0) Wrong("dig_first");
            else Wrong(stage == 1 ? "sow_hint" : stage == 2 ? "cover_hint" : "check_stage");
        }

        void Wrong(string key) { message = key; mistakes++; }

        IEnumerator Perform(Act action, Vector3 target)
        {
            busy = true;
            ResetStick();
            lookFinger = -1;
            int bedIndex = chosen;
            Vector3 direction = target - hero.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .02f) hero.rotation = Quaternion.LookRotation(direction);
            bool liquid = action is Act.Water or Act.Fill;
            if (liquid && pour) gardenAudio.PlayOneShot(pour, .55f);
            bool soil = action is Act.Dig or Act.Cover;
            var seedRenderer = action == Act.Sow ? held.GetComponentInChildren<Renderer>() : null;
            Transform[] particles = new Transform[liquid ? 16 : soil ? 7 : 1];
            for (int i = 0; i < particles.Length; i++)
                particles[i] = Ball(transform, liquid ? "Water drop" : soil ? "Soil fleck" : "Crop",
                    target, Vector3.one * (liquid ? .035f : .065f),
                    liquid ? "86CBD7" : soil ? "AE855B" : action == Act.Sow ? "A56544" : "8FB858");
            Vector3 soilCenter = target + Vector3.up * .32f;
            Vector3 spout = Tap + new Vector3(0, 1.16f, .31f);
            Vector3 facing = hero.forward;
            Vector3 aim = action == Act.Fill ? spout - Vector3.up * .27f :
                soilCenter + Vector3.up * (action == Act.Water ? .47f : action == Act.Harvest ? .28f : .10f)
                - facing * (action is Act.Dig or Act.Cover or Act.Water ? .28f : 0);
            if (first) desiredYaw = yaw = hero.eulerAngles.y;
            LineRenderer stream=null;
            if(liquid)
            {
                stream=Group(transform,"Water stream",Vector3.zero).gameObject.AddComponent<LineRenderer>();
                stream.sharedMaterial=Paint("8EDCEB");
                stream.positionCount=9;
                stream.widthMultiplier=action==Act.Fill ? .026f : .016f;
                stream.useWorldSpace=true;
                stream.enabled=false;
                stream.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            for (float elapsed = 0; elapsed < 1.14f; elapsed += Time.deltaTime)
            {
                float f = elapsed / 1.14f;
                if (seedRenderer) seedRenderer.enabled = f < .30f;
                float reach = Mathf.SmoothStep(0, 1, Mathf.Min(f / .26f, (1 - f) / .23f));
                arm.localRotation = Quaternion.Euler(-29 - reach * (liquid ? 51 : 64), 0, 0);
                hand.localPosition = GripOffset;
                Vector3 idle = first ? view.transform.TransformPoint(new Vector3(.33f, -.34f, .62f)) : hand.position;
                hand.SetPositionAndRotation(Vector3.Lerp(idle, first ? aim : arm.position + Vector3.ClampMagnitude(aim - arm.position, .46f), reach),
                    Quaternion.Euler(action == Act.Water ? 38 * reach : soil ? 24 * reach : 0, hero.eulerAngles.y, 0));
                for (int i = 0; i < particles.Length; i++)
                {
                    Transform particle = particles[i];
                    particle.gameObject.SetActive(f >= .30f && f <= .82f);
                    float q = Mathf.Repeat(elapsed * 2.65f + i / (float)particles.Length, 1);
                    if (liquid)
                    {
                        Vector3 from = action == Act.Fill ? spout : held.TransformPoint(new Vector3(0, -.09f, .39f));
                        Vector3 to = action == Act.Fill ? held.TransformPoint(new Vector3(0, -.095f, .055f)) :
                            soilCenter + new Vector3((i % 5 - 2) * .075f, 0, (i % 3 - 1) * .073f);
                        Vector3 fall=to-from;
                        particle.position=from+new Vector3(fall.x*q,fall.y*q*q,fall.z*q);
                        if (i==0)
                        {
                            stream.enabled=f>=.30f && f<=.82f;
                            for(int j=0;j<9;j++)
                            {
                                float u=j/8f;
                                stream.SetPosition(j,from+new Vector3(fall.x*u,fall.y*u*u,fall.z*u));
                            }
                        }
                    }
                    else if (soil)
                        particle.position = soilCenter + new Vector3((i - 3) * .087f * q, Mathf.Sin(q * Mathf.PI) * .19f, q * .17f);
                    else
                        particle.position = action == Act.Sow
                            ? Vector3.Lerp(aim, soilCenter, Mathf.InverseLerp(.32f, .55f, f))
                            : Vector3.Lerp(soilCenter + Vector3.up * .32f, hand.position, Mathf.InverseLerp(.32f, .72f, f));
                }
                yield return null;
            }
            if(stream) Destroy(stream.gameObject);
            foreach (Transform particle in particles) Destroy(particle.gameObject);
            hand.localPosition = GripOffset;
            hand.localRotation = Quaternion.identity;
            arm.localRotation = Quaternion.Euler(-30, 0, 0);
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
                    if (!duel) finishedStages = 2;
                    if (duel)
                    {
                        scores[player] = Mathf.Max(0, 120 - mistakes * 10 - (Mathf.FloorToInt(Time.time) - timerStart) / 4);
                        mode = player == 0 ? ScreenMode.Pass : ScreenMode.Results;
                    }
                    break;
            }
            RefreshBeds();
            Save();
            busy = false;
        }

        void AdvanceDay()
        {
            if (busy || !System.Array.Exists(beds, stage => stage is 4 or 5)) return;
            for (int i = 0; i < beds.Length; i++)
                if (beds[i] is 4 or 5) beds[i]++;
            day++;
            Celebrate();
            message = System.Array.Exists(beds, stage => stage == 6) ? "harvest_hint" : "wait";
            RefreshBeds();
            Save();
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
        GUIStyle label;

        void DrawStick()
        {
            float radius = Mathf.Clamp(Screen.height * .105f, 26, 95);
            if (moveFinger < 0) return;
            Vector2 p = anchor;
            GUI.color = new Color(.06f, .20f, .16f, .71f);
            GUI.DrawTexture(new Rect(p.x - radius, p.y - radius, radius * 2, radius * 2), Disc);
            p += stick;
            GUI.color = new Color(1, .92f, .73f, .85f);
            GUI.DrawTexture(new Rect(p.x - radius * .34f, p.y - radius * .34f, radius * .68f, radius * .68f), Disc);
            GUI.color = Color.white;
        }

        Texture2D disc;
        Texture2D Disc
        {
            get
            {
                if (disc) return disc;
                disc = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                for (int y = 0; y < 64; y++)
                    for (int x = 0; x < 64; x++)
                        disc.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((32 - Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f))) / 1.2f)));
                disc.Apply();
                return disc;
            }
        }

        void Home()
        {
            if (busy) return;
            ResetStick();
            lookFinger = -1;
            view.cullingMask = 0;
            if(breeze) breeze.Pause();
            savedSeeds = PlayerPrefs.GetInt("seeds",3);
            savedHarvest = PlayerPrefs.GetInt("harvest",0);
            savedDay = PlayerPrefs.GetInt("day",1);
            mode = ScreenMode.Home;
        }

        void SetArabic() => SetLanguage(true);
        void SetEnglish() => SetLanguage(false);
        void ChooseLanguage() => mode = ScreenMode.Language;
        void StartGarden() => StartTurn(false);
        void StartDuel() => StartTurn(true);
        void SecondTurn() { player = 1; StartTurn(true, true); }

        static string EnglishHint(string key) => key switch
        {
            "basket_space" => "Find a clear spot to put down the basket.",
            "basket_held" => "You're carrying the basket.",
            "basket_down" => "The basket is back on the ground.",
            "closer" => "Walk closer to the selected spot.",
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
