using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static readonly string[] Uses =
        {
            "Use the trowel", "Sow one bean",
            "Fill the watering can", "Pick ripe beans"
        };
        bool inLobby;
        int turnFinger = -1;
        float turnX, turnSpeed, stageAngle = 9;
        enum LobbyPage { Play, Map, Inventory, Progress, Challenge }
        static readonly string[] PageNames = { "Play", "Map", "Inventory", "Progress", "Challenge" };
        static readonly Glyph[] PageIcons = { Glyph.Play, Glyph.Map, Glyph.Bag, Glyph.Leaf, Glyph.Duo };
        static readonly string[] PageKeys = { "begin_adventure", "level_map", "inventory", "collection", "duel" };
        static readonly Color Pine = CourtyardArt.ColorOf("2E7D7B");
        static readonly Color Glass = CourtyardArt.ColorOf("0E2B2EE0"), Rim = new(.85f,.96f,1,.26f);
        float itemAngle;
        bool Inspecting => inLobby && page==LobbyPage.Inventory && tool!=Tool.Hand;
        float TurnAngle
        {
            get=>Inspecting?itemAngle:stageAngle;
            set { if(Inspecting) itemAngle=value; else stageAngle=value; }
        }
        LobbyPage page;
        int cardFinger = -1;
        Vector2 cardDown;
        float selectionTime;
        Tool inspected = Tool.Trowel;
        bool cardDragged;
        static Rect CardStrip(Rect r) => Area(r,.078f,.831f,.844f,.151f);
        Rect LobbyCard(Rect strip, int index) =>
            Area(strip,.2015f*(arabic?StreetNavigation.Cards-1-index:index),0,.194f,1);

        void SelectPage(LobbyPage next)
        {
            turnFinger=cardFinger=-1;
            turnSpeed=0;
            page=next;
            selectionTime=Time.unscaledTime;
            touchButtons.Clear();
            buttons.Clear();
            if(page==LobbyPage.Inventory && story.ReadyForNextLevel && inspected>Tool.Hand) inspected=Tool.Trowel;
            if(page==LobbyPage.Inventory && !story.ReadyForNextLevel && !CanEquip(inspected))
                inspected=CanEquip(Needed)?Needed:Tool.Hand;
            if(page!=LobbyPage.Map) LeaveOverview();
            else { ResetMap(); selectedStage=CurrentStation; }
            if(page==LobbyPage.Map && !mapArt) mapArt=Resources.Load<Texture2D>("Maadi/District");
            if(page==LobbyPage.Inventory) InspectTool(inspected);
            else
            {
                Equip(lobbyChoice ?? Tool.Hand);
                SyncHeroVisibility(true);
            }
        }

        bool CarouselInput(int id, Vector2 p, TouchPhase phase)
        {
            Rect strip=CardStrip(Layout);
            if(phase==TouchPhase.Began && strip.Contains(p))
            {
                if(cardFinger==-1)
                {
                    cardFinger=id;
                    cardDown=p;
                    cardDragged=false;
                    touchButtons.Clear();
                }
                return true;
            }
            if(cardFinger==-1 || cardFinger!=id) return cardFinger!=-1;
            var drag=p-cardDown;
            float threshold=.064f*Layout.height;
            cardDragged |= drag.magnitude>threshold*.55f;
            if(phase!=TouchPhase.Ended && phase!=TouchPhase.Canceled) return true;
            cardFinger=-1;
            int CardAt(Vector2 point)
            {
                for(int i=0;i<StreetNavigation.Cards;i++)
                    if(LobbyCard(strip,i).Contains(point)) return i;
                return -1;
            }
            int start=CardAt(cardDown), end=CardAt(p);
            if(StreetNavigation.Opens((int)page,start,end,cardDragged,phase==TouchPhase.Canceled))
            {
                if(tick) uiAudio.PlayOneShot(tick,.38f);
                buttons.Clear();
                touchButtons.Clear();
                OpenCategory();
                return true;
            }
            int index=StreetNavigation.Preview((int)page,start,end,
                arabic?-drag.x:drag.x,drag.y,threshold,cardDragged,phase==TouchPhase.Canceled);
            if(index!=(int)page)
            {
                SelectPage((LobbyPage)index);
                if(tick) uiAudio.PlayOneShot(tick,.38f);
            }
            return true;
        }
        Tool? lobbyChoice;
        int savedWater;

        // Suppress only renderers that were previously visible. Keep the
        // resident rigs, walk phases, physics and story references intact.
        readonly System.Collections.Generic.List<Renderer> backstage=new();
        void RestoreResidents()
        {
            foreach(var part in backstage) if(part) part.forceRenderingOff=false;
            backstage.Clear();
        }

        static readonly Vector3 LobbyStand=new(-2.38f,.024f,1.94f);

        void EnterLobby()
        {
            showDecisionRecovery=false;
            view.cullingMask = ~0;
            view.fieldOfView = 43;
            // Soft front-quarter light across Hamza and the shared family facade.
            // StartTurn restores the normal day/night arc through SyncStory.
            SetLightingPreset(MaadiTimeOfDay.Morning,0);
            cardFinger = turnFinger = -1;
            turnSpeed = 0;
            // The wheeled collection system is next to the stage camera.
            // Only suppress this presentation. StartTurn rebuilds visibility from SyncStory.
            riverToken.gameObject.SetActive(false);
            parcel.gameObject.SetActive(false);
            tank.gameObject.SetActive(false);
            pipe.gameObject.SetActive(false);
            attendant.gameObject.SetActive(false);
            if (inLobby) { PoseLobby(); return; }
            foreach(var relative in neighbours)
                foreach(var part in relative.GetComponentsInChildren<Renderer>(true))
                {
                    if(part.forceRenderingOff) continue;
                    part.forceRenderingOff=true;
                    backstage.Add(part);
                }
            inLobby = true;
            duel = first = carrying = false;
            body.enabled = false;
            hamza.ResetPose();
            hamza.SetHipHeight(0);
            hero.position = LobbyStand;
            basket.SetParent(transform,false);
            basket.SetPositionAndRotation(BasketHome,Quaternion.identity);
            basketCollider.enabled = true;
            SyncHeroVisibility(true);

            water=savedWater = Mathf.Clamp(PlayerPrefs.GetInt("water"),0,3);
            harvest = savedHarvest;
            ShowHarvest();
            for (int i=0;i<beds.Length;i++)
                beds[i]=Mathf.Clamp(PlayerPrefs.GetInt("bed"+i),0,6);
            RefreshBeds();
            SelectPage(page);
            PoseLobby();
        }

        void PoseLobby()
        {
            float time = Time.unscaledTime;
            if (turnFinger == -1)
            {
                TurnAngle += turnSpeed*Time.unscaledDeltaTime;
                turnSpeed *= Mathf.Exp(-7*Time.unscaledDeltaTime);
            }
            hero.rotation = Quaternion.Euler(0,stageAngle+(InCourtyard?32:0),0);
            UpdateWorldMood();
            hamza.Present(time);
            // At the default three-quarter stance the camera is to Hamza's
            // left and below his eye line. Keep the gaze relaxed on rotation.
            float gaze=Mathf.Cos((stageAngle-9)*Mathf.Deg2Rad);
            heroHead.localRotation = Quaternion.Euler(6.5f+1.3f*Mathf.Sin(time*1.5f),
                4*gaze+3.4f*Mathf.Sin(time*.82f),-2.3f);
            if (!Inspecting && tool != Tool.Hand)
            {
                hand.localPosition = new Vector3(.293f,.87f+.013f*Mathf.Sin(time*1.84f),.267f+.018f*Mathf.Sin(time*.93f));
                hand.localRotation = Quaternion.Euler(tool==Tool.Trowel ? -28 : tool==Tool.Grabber ? 32 : 0,24,0);
                FitTool();
            }

            // Fit the full standing silhouette to the safe area, including wide phones.
            var safe = Layout;
            float stageHeight=2.245f*Screen.height/safe.height;
            if(InCourtyard) stageHeight=Mathf.Max(stageHeight,3.58f*Screen.width/(safe.width*view.aspect));
            float distance=.5f*stageHeight/Mathf.Tan(.5f*view.fieldOfView*Mathf.Deg2Rad);
            var aim=hero.position+Vector3.up*.77f;
            var orbit=Quaternion.Euler(2.8f,205,0);
            float dx=(safe.center.x/Screen.width-.5f)*stageHeight*view.aspect;
            float dy=((safe.y+.419f*safe.height)/Screen.height-.5f)*stageHeight;
            if(InCourtyard)
            {
                dx+=1.08f;
                dy=(safe.center.y/Screen.height-.5f)*stageHeight;
                if(!reduceMotion) distance+=.08f*Mathf.Sin(time*2*Mathf.PI/9);
            }
            view.transform.SetPositionAndRotation(aim+orbit*new Vector3(-dx,dy,-distance),orbit);
            if(!Inspecting) return;
            // Keep the gameplay socket rigid. Vary projection distance, never tool scale.
            Vector3 centre=tool switch
            {
                Tool.Grabber=>new(0,.018f,.363f), Tool.Trowel=>new(0,0,.155f),
                Tool.Can=>new(0,-.12f,.126f), Tool.Seed=>new(0,0,.024f),
                _=>new(0,.12f,0)
            };
            float span=tool switch { Tool.Grabber=>.88f,Tool.Trowel=>.49f,Tool.Can=>.59f,Tool.Seed=>.080f,_=>.74f };
            bool full=mode==ScreenMode.Inventory;
            float occupancy=Mathf.Min(full?.62f:.49f,.35f*safe.width/safe.height);
            float window=span*Screen.height/(occupancy*safe.height);
            float depth=.5f*window/Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f);
            Vector2 focus=Area(safe,0,0,1,full?1:.795f).center;
            Vector3 target=view.ViewportToWorldPoint(new(focus.x/Screen.width,1-focus.y/Screen.height,depth));
            bool longTool=tool is Tool.Grabber or Tool.Trowel;
            var orientation=orbit*Quaternion.Euler(0,itemAngle,0)*Quaternion.Euler(longTool?46:14,longTool?90:62,0);
            hand.SetPositionAndRotation(target-orientation*centre,orientation);
        }

        void Turn(int id, Vector2 p, TouchPhase phase)
        {
            if (phase == TouchPhase.Began && cardFinger==-1 && turnFinger == -1 && !OverUI(p) &&
                Area(Layout,InCourtyard?.58f:.30f,0,.38f,mode==ScreenMode.Inventory?1:.79f).Contains(p))
            {
                turnFinger = id;
                turnX = p.x;
                turnSpeed = 0;
            }
            if (id != turnFinger) return;
            if (phase is TouchPhase.Ended or TouchPhase.Canceled)
            {
                turnFinger = -1;
                if (phase == TouchPhase.Canceled) turnSpeed = 0;
                return;
            }
            float angle = (turnX-p.x)*310f/Layout.height;
            TurnAngle += angle;
            turnSpeed = Mathf.Clamp(angle/Mathf.Max(.008f,Time.unscaledDeltaTime),-320,320);
            turnX = p.x;
        }

        void ReadLobbyTurn()
        {
            for (int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i);
                Turn(t.fingerId,new Vector2(t.position.x,Screen.height-t.position.y),t.phase);
            }
            if (Input.touchCount>0) return;
            Vector2 p = new(Input.mousePosition.x,Screen.height-Input.mousePosition.y);
            if (Input.GetMouseButtonDown(0)) Turn(MousePointer,p,TouchPhase.Began);
            else if (Input.GetMouseButton(0)) Turn(MousePointer,p,TouchPhase.Moved);
            else if (Input.GetMouseButtonUp(0)) Turn(MousePointer,p,TouchPhase.Ended);
        }

        bool CanEquip(Tool item)
        {
            if(story.ReadyForNextLevel) return item<=Tool.Hand;
            if(Step==TaskId.Sort) return item==Tool.Grabber;
            return item switch
            {
                Tool.Hand => true,
                Tool.Grabber => story.HasGrabber,
                Tool.Trowel => story.HasKit,
                Tool.Can => story.HasKit && (story.guide==0 || Step>=TaskId.Fill),
                Tool.Sapling => story.HasKit && Step<=TaskId.Place && (story.guide==0 || Step==TaskId.Place),
                _ => false
            };
        }

        void InspectTool(Tool item)
        {
            turnFinger=-1;
            turnSpeed=itemAngle=0;
            inspected=item;
            Equip(item);
            // Use the existing live tool, without the player or grip proxy.
            foreach(var renderer in hero.GetComponentsInChildren<Renderer>())
                renderer.enabled=item==Tool.Hand || renderer.transform.IsChildOf(hand);
        }

        void ConfirmTool()
        {
            if(!CanEquip(inspected)) return;
            mode=ScreenMode.Home;
            lobbyChoice=inspected;
            SelectPage(LobbyPage.Play);
        }

        void OpenCategory()
        {
            turnFinger=cardFinger=-1;
            turnSpeed=0;
            switch(page)
            {
                case LobbyPage.Play: ContinueStory(); break;
                case LobbyPage.Map: OpenMap(); break;
                case LobbyPage.Inventory: mode=ScreenMode.Inventory; break;
                case LobbyPage.Progress: Journal(); break;
                case LobbyPage.Challenge: mode=ScreenMode.Challenge; break;
            }
        }

        // Build Automation bypasses the local export entry points. Read only
        // public identifiers from its optional manifest, once per session.
        string buildLabel;
        [System.Serializable]
        sealed class CloudStamp
        {
            public int buildNumber=0;
            public string scmCommitId=null;
        }

        static string FormatBuildLabel(string manifest,string fallback)
        {
            if(string.IsNullOrEmpty(manifest)) return fallback;
            try
            {
                var stamp=JsonUtility.FromJson<CloudStamp>(manifest);
                string sha=stamp?.scmCommitId;
                if(sha==null || sha.Length!=40 || stamp.buildNumber<1) return fallback;
                foreach(char ch in sha) if(!System.Uri.IsHexDigit(ch)) return fallback;
                return "#"+stamp.buildNumber+"  "+sha.Substring(0,12);
            }
            catch(System.ArgumentException) { return fallback; }
        }

        string BuildLabel()
        {
            if(buildLabel!=null) return buildLabel;
            const string key="UnityCloudBuildManifest.json";
            var asset=Resources.Load<TextAsset>(key) ?? Resources.Load<TextAsset>(key+".txt");
            buildLabel=FormatBuildLabel(asset?asset.text:null,Application.version);
            return buildLabel;
        }

        // Non-interactive. The map owns destination selection.
        void StopStrip(Rect bounds,int completed)
        {
            float unit=bounds.width/LevelNames.Length;
            for(int i=0;i<LevelNames.Length;i++)
            {
                float x=bounds.x+unit*(arabic?LevelNames.Length-1-i:i);
                bool next=i==completed;
                float height=bounds.height*(next?1:.56f);
                Fill(new Rect(x+unit*.07f,bounds.center.y-height*.5f,unit*.86f,height),
                    next?Sand:i<completed?Mint:Rim,height*.42f);
            }
        }

        void DrawProfile(Rect card)
        {
            float h=card.height;
            DrawText(Area(card,.06f,.035f,.88f,.102f),"language","LANGUAGE",.072f*h,Ivory,true);
            Button(Area(card,arabic?.515f:.07f,.16f,.415f,.155f),961,null,"English",()=>arabic=false,!arabic);
            Button(Area(card,arabic?.07f:.515f,.16f,.415f,.155f),962,"arabic","Arabic",()=>arabic=true,arabic);
            DrawText(Area(card,.06f,.357f,.88f,.096f),null,"Your grade",.070f*h,Mint,true);
            for(int i=0;i<6;i++)
            {
                int grade=i+1;
                Button(Area(card,.058f+(arabic?5-i:i)*.15f,.48f,.134f,.176f),
                    962+grade,null,Numbers[i],()=>pendingGrade=grade,pendingGrade==grade);
            }
            if(pendingGrade!=0)
                Button(Area(card,.18f,.751f,.64f,.173f),969,null,"Continue",ConfirmProfile,true,Glyph.Next);
            if(!profileRequired)
                RoundButton(new Rect(card.x-.19f*h,card.y,.155f*h,.155f*h),970,Glyph.Back,CancelProfile);
        }

        void LobbyContent(bool journey,out string title,out string detail,out string stat,out string action)
        {
            if(page==LobbyPage.Play)
            {
                title=story.pendingReview!=0?"What if?":LevelNames[CurrentStation];
                // A cold save restores the meal before the first station tick.
                if(journey) detail=project.Number==2?"Serve one per guest":project.Prompt;
                else if(project.Visiting) detail="Our corner";
                else detail=story.pendingReview!=0 ? "Compare outcomes" : story.ReadyForNextLevel ? (StreetProgress==2?"Visit the fruit market":"Grow and harvest beans") :
                    Step==TaskId.Pump ? WaterGoals[story.waterPlan] : Step==TaskId.Travel ? Destinations[story.delivered*2+story.choice] : Goals[(int)Step];
                stat=journey?("@Seeds="+savedSeeds+"|@Picked="+savedHarvest):story.ReadyForNextLevel ? ("@Picked="+savedHarvest) : story.Restored ?
                    ("@DELIVERED="+story.delivered+"/4") : ("@Sort="+story.Deposits+"/"+story.LitterCount);
                action=journey?"Continue":project.Visiting?"Free garden":Step==TaskId.Door && story.guide<=1?"Play":"Continue";
                if(DayOneDone && !journey)
                {
                    title="DayOneDone";
                    detail="AfterGarden";
                    stat="GreenKeyStamp";
                }
                if(showDecisionRecovery) detail="Interrupted. Tap Continue";
            }
            else if(page==LobbyPage.Progress)
            {
                title=story.pendingReview!=0?"What if?":LevelNames[CurrentStation];
                if(DayOneDone) title="DayOneDone";
                detail=("@Points="+story.Points);
                stat=story.GreenKey && !story.NurseryResults && !story.StreetResults?"GreenKeyStamp":"@Seeds="+savedSeeds+"|@Picked="+savedHarvest;
                action="Open journal";
            }
            else
            {
                title="Local challenge";
                detail="Two players on this phone";
                stat="Take turns growing beans";
                action="How to play";
            }
        }

        void DrawLobby(Rect r)
        {
            float h=r.height;
            float ease=Mathf.SmoothStep(0,1,(Time.unscaledTime-selectionTime)/.23f);
            if(page==LobbyPage.Map)
            {
                DrawVillage(r);
                var tag=Area(r,.017f,.022f,.304f,.105f);
                Plate(tag,Glass,Rim,.021f*h);
                DrawText(Inset(tag,.01f*h),null,("@MAADI="+StationProgress+"/12"),.041f*h,Ivory);
                Button(Area(r,.755f,.02f,.23f,.118f),4,"level_map","Open map",OpenCategory,true,Glyph.Map);
            }
            else if(page==LobbyPage.Inventory) DrawKit(r,false);
            else
            {
                Rect header=Area(r,.012f,.018f,.344f,.188f);
                Plate(header,Glass,Rim,h*.023f);
                Icon(Area(header,.036f,.068f,.14f,.45f),Glyph.Leaf,Mint);
                DrawText(Area(header,.195f,.025f,.79f,.56f),"title","OUR GROWING STREET",h*.054f,Ivory,true,TextAnchor.MiddleLeft);
                DrawText(Area(header,.026f,.615f,.95f,.35f),null,("@Day="+savedDay+"|@Points="+story.Points),h*.035f,Mint,false,TextAnchor.MiddleLeft);
                RoundButton(new Rect(r.xMax-.135f*h,r.y+.021f*h,.115f*h,.115f*h),2,Glyph.Language,ChooseLanguage);
                Rect panel=Area(r,.648f,.198f+.016f*(1-ease),.339f,.489f);
                Plate(panel,Glass,Rim,h*.022f);
                bool journey=StreetProgress>=3 && !project.Visiting;
                if(page==LobbyPage.Play || page==LobbyPage.Progress)
                {
                    var steps=Area(r,.648f,.025f,.339f,.145f);
                    steps.xMax=r.xMax-.155f*h;
                    Plate(steps,Glass,Rim,h*.022f);
                    DrawText(Area(steps,.04f,.04f,.92f,.54f),null,"@Stops="+StationProgress+"/12",.042f*h,Ivory,true);
                    StopStrip(Area(steps,.055f,.647f,.89f,.20f),StationProgress);
                }
                LobbyContent(journey,out var title,out var detail,out var stat,out var action);
                DrawText(Area(panel,.034f,.014f,.932f,.265f),null,title,h*.049f,Ivory,true);
                bool recovering=page==LobbyPage.Play && showDecisionRecovery;
                DrawText(Area(panel,.04f,.29f,.92f,.19f),recovering?"resume_adventure":"story",detail,.042f*h,recovering?Sand:Ivory);
                DrawText(Area(panel,.035f,.489f,.93f,.132f),null,stat,.037f*h,Mint);
                string key=page!=LobbyPage.Play?PageKeys[(int)page]:project.Visiting?"free_garden":
                    Step==TaskId.Door?"begin_adventure":"resume_adventure";
                Button(Area(panel,.05f,.643f,.90f,.306f),3,key,action,OpenCategory,true,PageIcons[(int)page]);
                if(page==LobbyPage.Play && journey)
                    Button(Area(r,.665f,.699f,.305f,.12f),979,"free_garden","Free garden",FreeGarden,false,Glyph.Leaf);
            }

            Rect strip=CardStrip(r);
            for(int i=0;i<PageNames.Length;i++)
            {
                bool active=i==(int)page;
                Rect card=LobbyCard(strip,i);
                bool pressed=cardFinger!=-1 && !cardDragged && card.Contains(cardDown);
                Plate(card,pressed?Ink:active?Pine:Glass,active?Mint:Rim,h*.016f);
                if(active) Fill(Inset(card,.004f*h),new Color(.37f,.9f,.59f,.08f*ease),.014f*h);
                bool wide=card.width>=h*.27f;
                Icon(wide?Area(card,arabic?.691f:.044f,.243f,.265f,.486f):Area(card,.31f,.068f,.38f,.38f),
                    PageIcons[i],active?Sand:Ivory);
                DrawText(wide?Area(card,arabic?.034f:.324f,.134f,.642f,.674f):Area(card,.04f,.465f,.92f,.403f),
                    PageKeys[i],PageNames[i],.041f*h,active?Color.white:Ivory,true);
                if(active) Fill(Area(card,.5f-.27f*ease,.908f,.54f*ease,.028f),Mint,.004f*h);
            }
            for(int i=0;i<2;i++)
            {
                int move=(i==0)!=arabic?StreetNavigation.Cards-1:1;
                var arrow=Around(new Vector2(r.x+r.width*(i==0?.038f:.962f),strip.center.y),Mathf.Min(h*.126f,r.width*.074f));
                var matrix=Hud.matrix;
                if(i==1) Hud.Rotate(180,arrow.center);
                RoundButton(arrow,10+i,Glyph.Back,()=>SelectPage((LobbyPage)(((int)page+move)%StreetNavigation.Cards)));
                Hud.matrix=matrix;
            }
        }

        static string EquipmentName(Tool item)=>item switch {
            Tool.Grabber=>"Grabber",Tool.Sapling=>"Fig sapling",Tool.Can=>"Watering can",
            Tool.Hand=>"Free hands",_=>ToolNames[(int)item]
        };

        string KitHint()=>inspected switch
            {
                Tool.Grabber=>"Collect safe litter",Tool.Sapling=>"Place the root ball",Tool.Can=>story.ReadyForNextLevel?("@Water left="+savedWater+"/3"):Step==TaskId.Irrigate?"One clean dose":"Fill at the clean tap",
                Tool.Seed=>("@Seeds="+savedSeeds),Tool.Trowel=>"Dig and cover",_=>"Carry or harvest"
            };

        void DrawKit(Rect r,bool full)
        {
            float h=r.height;
            if(full) RoundButton(new Rect(r.x,r.y,h*.12f,h*.12f),1,Glyph.Back,Home);
            var title=Area(r,full?.107f:.015f,.019f,full?.185f:.266f,.106f);
            Plate(title,Glass,Rim,h*.021f);
            DrawText(title,"inventory","INVENTORY",h*.056f,Ivory,true);
            Tool[] slots=story.ReadyForNextLevel?GardenTools:StoryTools;
            var list=Area(r,.015f,.15f,.26f,full?.817f:.63f);
            for(int i=0;i<slots.Length;i++)
            {
                Tool item=slots[i];
                Rect cell=Area(list,0,i/(float)slots.Length,1,.94f/slots.Length);
                bool down=CanEquip(item) && Hit(cell,20+i,()=>InspectTool(item));
                Plate(cell,down?Ink:item==inspected?Pine:Glass,item==inspected?Mint:Rim,.017f*h);
                var icon=Area(cell,.017f,.105f,.235f,.79f);
                if(item==Tool.Grabber) DrawGrabber(icon.center+Vector2.up*icon.height*.41f,icon.height*.81f,.35f);
                else if(item==Tool.Sapling) Icon(icon,Glyph.Leaf,Mint);
                else DrawTool(icon,item);
                DrawText(Area(cell,.263f,0,.554f,1),null,EquipmentName(item),.039f*h,Ivory);
                if(!CanEquip(item)) Icon(Area(cell,.848f,.18f,.122f,.64f),Glyph.Lock,Ivory);
            }
            bool ready=CanEquip(inspected);
            Rect panel=Area(r,.71f,full?.27f:.20f,.275f,full?.525f:.439f);
            Plate(panel,Glass,Rim,h*.022f);
            DrawText(Area(panel,.05f,.05f,.9f,.24f),null,EquipmentName(inspected),.059f*h,Ivory,true);
            string info=KitHint();
            DrawText(Area(panel,.05f,.32f,.9f,.167f),null,info,.039f*h,Mint);
            var action=Area(panel,.05f,.596f,.90f,.324f);
            if(!full) Button(action,5,"inventory","Open inventory",OpenCategory,true,Glyph.Bag);
            else if(ready) Button(action,5,"equip_tool","Equip",ConfirmTool,true,Glyph.Check);
            else DrawText(action,null,"Locked for this task",.037f*h,Sand);
            if(inspected==Tool.Hand) return;
            var hint=Area(r,.39f,full?.865f:.684f,.22f,.092f);
            Plate(hint,Glass,Rim,.024f*h);
            DrawText(hint,null,"Drag to rotate",.036f*h,Ivory);
        }
        static readonly Tool[] GardenTools={ Tool.Trowel,Tool.Seed,Tool.Can,Tool.Hand };

        // A private, optional field notebook, separate from simulated mornings
        // and from the saved adventure. A tick records a child's observation only.
        const string CareKey="street.plantObservations";
        int careChecks;
        void ToggleObservation(int index)
        {
            if(index<0 || index>=7) return;
            careChecks^=1<<index;
            PlayerPrefs.SetInt(CareKey,careChecks);
            PlayerPrefs.Save();
        }

        void DrawJournal(Rect r)
        {
            Fill(Full,new Color(0,.05f,.06f,.48f));
            Rect box = Area(r,.19f,.04f,.62f,.92f);
            Plate(box,Panel,Edge,r.height*.05f);
            RoundButton(new Rect(r.x,r.y,.14f*r.height,.14f*r.height),1,Glyph.Back,Home);
            DrawText(Area(box,.1f,.018f,.80f,.107f),null,LevelNames[CurrentStation],.057f*r.height,Ivory,true);
            DrawText(Area(box,.08f,.125f,.84f,.063f),null,("@Day="+savedDay+"|@Stops="+StationProgress+"/12"),r.height*.042f,Mint);
            for (int i=0;i<3;i++)
            {
                Rect cell = Area(box,.064f+i*.30f,.198f,.27f,.236f);
                Fill(cell,new Color(.32f,.49f,.44f,.29f),r.height*.03f);
                if(i==0) DrawTool(Area(cell,.07f,.04f,.86f,.57f),Tool.Seed);
                else Icon(Area(cell,.07f,.06f,.86f,.49f),i==1?Glyph.Basket:Glyph.Leaf,i==1?Sand:Mint);
                string value = i==0 ? ("@Seeds="+savedSeeds) : i==1 ? ("@Picked="+savedHarvest) : ("@Herbs="+Mathf.Min(3,savedHarvest)+"/3");
                DrawText(Area(cell,.06f,.61f,.88f,.32f),null,value,.044f*r.height,Ivory);
            }
            var result=Area(box,.04f,.438f,.92f,.072f);
            if(story.NurseryResults || story.StreetResults)
            {
                bool both=story.NurseryResults && story.StreetResults;
                if(story.NurseryResults)
                    DrawText(both?Area(result,0,0,.49f,1):result,"story","Recycled notebooks and pots at the nursery",.036f*r.height,Ivory);
                if(story.StreetResults)
                    DrawText(both?Area(result,.51f,0,.49f,1):result,"story","Clear drain. Tank collected safely.",.036f*r.height,Ivory);
            }
            else DrawText(result,null,savedHarvest<3 ? "Every harvest adds a pot to the herb shelf." : "Your herb shelf is full!",.038f*r.height,Ivory);
            MarketText(Area(box,.04f,.511f,.92f,.104f),29,
                "Check a plant each day",.038f*r.height,Mint);
            for(int i=0;i<7;i++)
            {
                int index=i;
                bool logged=(careChecks & (1<<i))!=0;
                var mark=Area(box,.073f+(arabic?6-i:i)*.124f,.622f,.111f,.136f);
                Plate(mark,logged?Mint:Ink,logged?Mint:Edge,.028f*r.height);
                DrawText(Area(mark,.02f,0,logged?.50f:.96f,1),null,(i+1).ToString(),r.height*.041f,logged?Ink:Ivory,true);
                if(logged) Icon(Area(mark,.47f,.28f,.47f,.44f),Glyph.Check,Ink);
                Hit(mark,81+i,()=>ToggleObservation(index));
            }
            Button(Area(box,.22f,.799f,.56f,.147f),2,"play_stage","TO THE GARDEN",StreetProgress>=3?FreeGarden:ContinueStory,true,Glyph.Play);
        }

        void DrawInventory(Rect r)
        {
            if(inLobby) { DrawKit(r,true); return; }
            Fill(Full,new Color(0,.05f,.06f,.58f));
            RoundButton(new Rect(r.x,r.y,.14f*r.height,.14f*r.height),1,Glyph.Back,CloseInventory);
            Rect box=Area(r,.12f,.03f,.76f,.94f);
            Plate(box,Panel,Edge,r.height*.055f);
            DrawText(Area(box,.1f,.01f,.8f,.145f),"inventory","BACKPACK",r.height*.091f,Ivory,true);
            for(int i=0;i<4;i++)
            {
                Tool item=(Tool)i;
                Rect cell=Area(box,.035f+.235f*i,.186f,.22f,.395f);
                bool selected=bagChoice==item;
                bool heldDown=Hit(cell,10+i,()=>bagChoice=item);
                Plate(cell,heldDown?Ink:new Color(.11f,.23f,.23f,.98f),selected?Sand:Edge,cell.width*.11f);
                DrawTool(Area(cell,.09f,.052f,.82f,.66f),item);
                DrawText(Area(cell,.03f,.725f,.94f,.235f),ToolKeys[i],ToolNames[i],r.height*.049f,selected?Sand:Ivory);
                if (selected) Icon(Area(cell,.78f,.04f,.18f,.19f),Glyph.Check,Sand);
            }
            int choice=(int)bagChoice;
            DrawText(Area(box,.06f,.60f,.88f,.09f),null,Uses[choice],r.height*.043f,Ivory);
            DrawText(Area(box,.06f,.685f,.88f,.085f),null,("@Seeds="+seeds+"|@Water left="+water+"/3|@Picked="+harvest),r.height*.038f,Mint);
            Button(Area(box,.275f,.79f,.45f,.16f),2,"equip_tool","EQUIP",EquipFromBag,true,Glyph.Check);
        }

        void DrawMenu(Rect r)
        {
            Fill(Full,new Color(.005f,.03f,.05f,.49f));
            Rect card=Area(r,.265f,.116f,.47f,.768f);
            Plate(card,Panel,Edge,r.height*.05f);
            Rect title=Area(card,.05f,.05f,.90f,.18f), detail=Area(card,.06f,.24f,.88f,.155f);
            Rect a=Area(card,.12f,.452f,.76f,.20f), b=Area(card,.12f,.70f,.76f,.19f);
            float h=r.height;
            if(mode==ScreenMode.Challenge)
            {
                DrawText(title,"duel","LOCAL CHALLENGE",.075f*h,Ivory,true);
                DrawText(detail,null,"Two players   /   One phone",.047f*h,Mint);
                DrawText(a,null,"Grow a bean each",.042f*h,Ivory);
                Button(b,2,null,"Player 1 ready",StartDuel,true,Glyph.Duo);
                RoundButton(new Rect(r.x,r.y,h*.14f,h*.14f),3,Glyph.Back,Home);
            }
            else if(mode==ScreenMode.Language)
            {
                DrawProfile(card);
            }
            else if(mode==ScreenMode.Pause)
            {
                DrawText(title,"menu",duel?"CHALLENGE":"GARDEN",.089f*h,Ivory,true);
                DrawText(detail,null,onMission?Goals[(int)Step]:duel ? "The clock is running. Leaving ends this round." : ("@Day="+day+"|@Picked="+harvest),h*.04f,Mint);
                Button(a,1,"resume_adventure","RESUME",Resume,true,Glyph.Play);
                Button(b,2,"menu",duel?"Leave round":"Home",Home,false,Glyph.Home);
            }
            else if(mode==ScreenMode.Pass)
            {
                DrawText(title,"pass","PLAYER TWO",.088f*h,Ivory,true);
                DrawText(detail,"pass_hint","Pass the phone to the next player.",h*.041f,Mint);
                Button(a,1,"ready","READY",SecondTurn,true,Glyph.Play);
                Button(b,2,"menu","Home",Home,false,Glyph.Home);
            }
            else
            {
                int winner=scores[0].CompareTo(scores[1]);
                DrawText(title,winner==0?"tie":winner>0?"win1":"win2",winner==0?"DRAW":winner>0?"PLAYER 1 WINS":"PLAYER 2 WINS",h*.085f,Ivory,true);
                DrawText(detail,null,scores[0]+"   /   "+scores[1],h*.075f,Sand,true);
                Button(a,1,"duel","PLAY AGAIN",StartDuel,true,Glyph.Duo);
                Button(b,2,"menu","Home",Home,false,Glyph.Home);
            }
        }
    }
}
