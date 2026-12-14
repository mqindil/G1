using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static readonly string[] Uses =
        {
            "Dig a hole or cover a planted bean.", "Place one bean in an open hole.",
            "Fill at the blue tap. Water the soil once.", "Pick ripe beans or carry the basket."
        };
        static readonly string[] StageKeys = { "stage1","stage2","stage3","stage4","stage5",
            "stage6","stage7","stage8","stage9","stage10" };

        bool inLobby;
        int turnFinger = -1;
        float turnX, turnSpeed, stageAngle = -17;
        Tool? lobbyChoice;
        int savedWater;

        void EnterLobby()
        {
            view.cullingMask = ~0;
            view.fieldOfView = 37;
            turnFinger = -1;
            turnSpeed = 0;
            if (inLobby) return;
            inLobby = true;
            duel = first = carrying = false;
            helper = -1;
            body.enabled = false;
            hamza.ResetPose();
            hamza.SetHipHeight(0);
            hero.position = new Vector3(-2.38f,.024f,1.94f);
            basket.SetParent(transform,false);
            basket.SetPositionAndRotation(BasketHome,Quaternion.identity);
            basketCollider.enabled = true;
            UpdateHeroVisibility();
            stageAngle = -17;
            water=savedWater = Mathf.Clamp(PlayerPrefs.GetInt("water"),0,3);
            harvest = savedHarvest;
            ShowHarvest();
            for (int i=0;i<beds.Length;i++)
                beds[i]=Mathf.Clamp(PlayerPrefs.GetInt("bed"+i),0,6);
            RefreshBeds();
            Equip(Tool.Hand);
            PoseLobby();
        }

        void PoseLobby()
        {
            float time = Time.unscaledTime;
            if (turnFinger == -1)
            {
                stageAngle += turnSpeed*Time.unscaledDeltaTime;
                turnSpeed *= Mathf.Exp(-7*Time.unscaledDeltaTime);
            }
            hero.rotation = Quaternion.Euler(0,stageAngle,0);
            UpdateWorldMood();
            hamza.Idle(time,0);
            // At the default three-quarter stance the camera is to Hamza's
            // left and below his eye line. Keep the gaze relaxed on rotation.
            float gaze=Mathf.Cos((stageAngle+17)*Mathf.Deg2Rad);
            heroHead.localRotation = Quaternion.Euler(6.5f+1.3f*Mathf.Sin(time*1.5f),
                4*gaze+3.4f*Mathf.Sin(time*.82f),-2.3f);
            if (tool != Tool.Hand)
            {
                hand.localPosition = new Vector3(.284f,.847f+.01f*Mathf.Sin(time*1.84f),.297f);
                hand.localRotation = Quaternion.Euler(tool==Tool.Trowel ? -28 : 0,24,0);
                FitTool();
            }

            // Fit the full standing silhouette to the safe area, including wide phones.
            var safe = Layout;
            float stageHeight = 1.76f*Screen.height/safe.height;
            float distance = .5f*stageHeight/Mathf.Tan(.5f*view.fieldOfView*Mathf.Deg2Rad);
            float offset = (.5f-(safe.x+safe.width*.385f)/Screen.width)*stageHeight*view.aspect;
            view.transform.SetPositionAndRotation(hero.position + new Vector3(-offset,.95f,distance),
                Quaternion.Euler(4.4f,180,0));
        }

        void Turn(int id, Vector2 p, TouchPhase phase)
        {
            if (phase == TouchPhase.Began && turnFinger == -1 && !OverUI(p) &&
                Area(Layout,.15f,0,.48f,1).Contains(p))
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
            stageAngle += angle;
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

        void TryTool(Tool item)
        {
            lobbyChoice = tool == item ? (Tool?)null : item;
            Equip(lobbyChoice ?? Tool.Hand);
        }

        void DrawLobby(Rect r)
        {
            float h=r.height;
            float w=Mathf.Min(.346f*r.width,.72f*h);
            Rect column=new(r.xMax-w-.023f*r.width,r.y,w,h);
            GUI.DrawTexture(Area(Full,.43f,0,.57f,1),shade);
            Rect top=Area(r,0,0,.274f,.125f);
            Plate(top,Panel,Edge,h*.032f);
            Icon(Area(top,.026f,.17f,.18f,.67f),Glyph.Leaf,Mint);
            DrawText(Area(top,.22f,.08f,.43f,.69f),"hamza","HAMZA",h*.056f,Ivory,true);
            DrawText(Area(top,.65f,.08f,.31f,.69f),null,StreetProgress+" / 10",h*.038f,Sand);
            Rect track=Area(top,.23f,.795f,.694f,.054f);
            Fill(track,Edge);
            if (StreetProgress>0) Fill(Area(track,0,0,StreetProgress/10f,1),Mint);
            Hit(top,1,Journal);
            RoundButton(new Rect(r.xMax-.11f*h,r.y,.11f*h,.11f*h),2,Glyph.Language,ChooseLanguage);
            DrawText(Area(column,.01f,.01f,.73f,.085f),null,"MAADI   /   DAY "+savedDay,h*.042f,Mint,true,TextAnchor.MiddleLeft);
            if (arabic)
                DrawText(Area(column,0,.135f,1,.235f),"title","Our Growing Street",h*.139f,Ivory);
            else
            {
                DrawText(Area(column,0,.113f,1,.126f),null,"OUR GROWING",.112f*h,Ivory,true,TextAnchor.MiddleLeft);
                DrawText(Area(column,0,.211f,1,.176f),null,"STREET",.169f*h,Sand,true,TextAnchor.MiddleLeft);
            }
            Fill(Area(column,0,.415f,1,.002f),Edge);
            if(story.Restored && !story.Complete)
                DrawText(Area(column,0,.44f,1,.077f),"story","Sort your waste",h*.043f,Ivory,false,TextAnchor.MiddleLeft);
            else DrawText(Area(column,0,.44f,1,.077f),StreetProgress>=3 ? "garden_complete" : StageKeys[CurrentStage],
                StreetProgress>=3 ? "Garden complete" : "0"+(CurrentStage+1)+"   /   "+LevelNames[CurrentStage],h*.043f,Ivory,false,TextAnchor.MiddleLeft);
            Button(Area(column,0,.547f,1,.163f),3,StreetProgress>=3 ? "free_garden" : Step==TaskId.Door ? "begin_adventure" : "resume_adventure",
                StreetProgress>=3 ? "FREE GARDEN" : Step==TaskId.Door ? "PLAY" : "CONTINUE",ContinueStory,true,Glyph.Play);
            Button(Area(column,0,.741f,1,.112f),4,"level_map","Street map",OpenMap,false,Glyph.Map);
            Button(Area(column,0,.875f,1,.112f),5,"duel","Two players",StartDuel,false,Glyph.Duo);

            Rect rail = new(r.x,r.y+h*.18f,h*.155f,h*.608f);
            Plate(rail,Panel,Edge,h*.039f);
            DrawText(Area(rail,0,.01f,1,.1f),null,"KIT",.042f*h,Mint,true);
            for (int i=0;i<3;i++)
            {
                Tool item=(Tool)i;
                Rect slot=Area(rail,.064f,.116f+.294f*i,.872f,.28f);
                bool down=Hit(slot,20+i,()=>TryTool(item));
                bool active=tool==item;
                Fill(slot,active ? Sand : down ? Edge : new Color(.32f,.49f,.44f,.22f),h*.023f);
                DrawTool(Area(slot,.06f,.024f,.88f,.72f),item);
                string value=i==0 ? "Dig" : i==1 ? savedSeeds+" left" : savedWater+"/3";
                DrawText(Area(slot,.02f,.694f,.96f,.285f),null,value,.031f*h,active ? Ink : Ivory);
            }
            Rect inventory = new(r.x,r.yMax-.129f*h,Mathf.Min(.42f*h,r.width*.229f),.129f*h);
            Plate(inventory,Panel,Edge,h*.032f);
            Hit(inventory,6,Journal);
            Icon(Area(inventory,.044f,.14f,.25f,.72f),Glyph.Basket,Sand);
            DrawText(Area(inventory,.31f,.05f,.65f,.48f),"collection","My garden",.034f*h,Ivory);
            DrawText(Area(inventory,.31f,.5f,.65f,.42f),null,story.Points+" pts",.032f*h,Mint);
            Rect spin=Area(r,.261f,.927f,.248f,.073f);
            Fill(spin,Panel,h*.036f);
            DrawText(spin,null,turnFinger==-1 ? "<   Swipe to turn   >" : "HAMZA",h*.032f,Ivory);
        }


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
            DrawText(Area(box,.1f,.018f,.80f,.107f),"collection","MY GARDEN",.096f*r.height,Ivory,true);
            DrawText(Area(box,.08f,.125f,.84f,.063f),null,"Day "+savedDay+"     /     "+StreetProgress+" of 10 stations",r.height*.042f,Mint);
            for (int i=0;i<3;i++)
            {
                Rect cell = Area(box,.064f+i*.30f,.198f,.27f,.236f);
                Fill(cell,new Color(.32f,.49f,.44f,.29f),r.height*.03f);
                if(i==0) DrawTool(Area(cell,.07f,.04f,.86f,.57f),Tool.Seed);
                else Icon(Area(cell,.07f,.06f,.86f,.49f),i==1?Glyph.Basket:Glyph.Leaf,i==1?Sand:Mint);
                string value = i==0 ? savedSeeds+" seeds" : i==1 ? savedHarvest+" picked" : Mathf.Min(3,savedHarvest)+"/3 herbs";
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
                "Check a real plant daily for a week. Tap each day you looked.",.038f*r.height,Mint);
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
            Button(Area(box,.22f,.799f,.56f,.147f),2,"play_stage","TO THE GARDEN",ContinueStory,true,Glyph.Play);
        }

        void DrawInventory(Rect r)
        {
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
            DrawText(Area(box,.06f,.685f,.88f,.085f),null,seeds+" beans    /    "+water+" of 3 water    /    "+harvest+" picked",r.height*.038f,Mint);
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
            if(mode==ScreenMode.Language)
            {
                DrawText(title,"language","LANGUAGE",.093f*h,Ivory,true);
                DrawText(detail,null,"Our Growing Street",.044f*h,Mint);
                Button(a,1,null,"English",SetEnglish,!arabic);
                Button(b,2,"arabic","Arabic",SetArabic,arabic);
                RoundButton(new Rect(r.x,r.y,h*.14f,h*.14f),3,Glyph.Back,Home);
            }
            else if(mode==ScreenMode.Pause)
            {
                DrawText(title,"menu",duel?"CHALLENGE":"GARDEN",.089f*h,Ivory,true);
                DrawText(detail,null,onMission?Goals[(int)Step]:duel ? "The clock is running. Leaving ends this round." : "Day "+day+"   /   "+harvest+" harvested",h*.04f,Mint);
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
