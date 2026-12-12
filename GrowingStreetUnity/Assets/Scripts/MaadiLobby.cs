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

        void DrawGate()
        {
            float scale = Mathf.Max(Screen.width/(float)lobbyArt.width, Screen.height/(float)lobbyArt.height);
            float t = Time.unscaledTime;
            scale *= 1.02f + .008f*Mathf.Sin(t*.26f);
            float w = lobbyArt.width*scale, h = lobbyArt.height*scale;
            GUI.DrawTexture(new Rect((Screen.width-w)*.46f,(Screen.height-h)*.23f,w,h),lobbyArt);
            GUI.DrawTexture(Area(Full,.48f,0,.52f,1),shade);
        }

        void DrawLobby(Rect r)
        {
            DrawGate();
            float h = r.height;
            float w = Mathf.Min(.355f*r.width,h*.67f);
            Rect column = new(r.xMax-w-.022f*r.width,r.y,w,h);
            Rect journal = new(r.x,r.y,Mathf.Min(.27f*r.width,.48f*h),.142f*h);
            bool pressed = Hit(journal,1,Journal);
            Plate(journal,pressed ? Ink : Panel,Edge,h*.04f);
            Icon(Area(journal,.06f,.20f,.18f,.60f),Glyph.Leaf,Mint);
            DrawText(Area(journal,.26f,.06f,.41f,.6f),"hamza","Hamza",h*.047f,Ivory);
            DrawText(Area(journal,.68f,.06f,.27f,.6f),null,finishedStages+"/10",h*.041f,Sand);
            Rect track = Area(journal,.29f,.71f,.62f,.062f);
            Fill(track,Edge,h*.005f);
            if (finishedStages>0) Fill(Area(track,0,0,finishedStages/10f,1),Mint,h*.005f);
            RoundButton(new Rect(r.xMax-.123f*h,r.y,.123f*h,.123f*h),2,Glyph.Language,ChooseLanguage);

            DrawText(Area(column,0,.065f,1,.072f),null,"M A A D I     /     C A I R O",.031f*h,Sand,true);
            if (!arabic)
            {
                DrawText(Area(column,0,.132f,1,.15f),null,"OUR GROWING",.141f*h,Ivory,true);
                DrawText(Area(column,0,.258f,1,.17f),null,"STREET",.176f*h,Sand,true);
            }
            else DrawText(Area(column,.04f,.14f,.92f,.27f),"title","Our Growing Street",.14f*h,Ivory);
            Rect goal = Area(column,0,.454f,1,.078f);
            Fill(goal,new Color(.025f,.08f,.09f,.72f),goal.height*.5f);
            DrawText(Inset(goal,h*.004f), GardenComplete ? "garden_complete" : StageKeys[CurrentStage],
                GardenComplete ? "Garden complete" : "0"+(CurrentStage+1)+"   /   "+LevelNames[CurrentStage],.039f*h,Ivory);
            Button(Area(column,0,.55f,1,.154f),3,GardenComplete ? "free_garden" : finishedStages==0 ? "begin_adventure" : "resume_adventure",
                GardenComplete ? "FREE GARDEN" : finishedStages==0 ? "PLAY" : "CONTINUE",StartGarden,true,Glyph.Play);
            Button(Area(column,0,.725f,1,.12f),4,"level_map","Street map",OpenMap,false,Glyph.Map);
            Button(Area(column,0,.867f,1,.12f),5,"duel","Two players",StartDuel,false,Glyph.Duo);
            Button(new Rect(r.x,r.yMax-.13f*h,Mathf.Min(.49f*h,.29f*r.width),.13f*h),6,"collection",
                "My garden",Journal,false,Glyph.Basket);
        }

        void DrawJournal(Rect r)
        {
            DrawGate();
            Fill(Full,new Color(0,.05f,.06f,.48f));
            Rect box = Area(r,.21f,.065f,.58f,.87f);
            Plate(box,Panel,Edge,r.height*.05f);
            RoundButton(new Rect(r.x,r.y,.14f*r.height,.14f*r.height),1,Glyph.Back,Home);
            DrawText(Area(box,.1f,.035f,.80f,.14f),"collection","MY GARDEN",.096f*r.height,Ivory,true);
            DrawText(Area(box,.08f,.195f,.84f,.08f),null,"Day "+savedDay+"     /     "+finishedStages+" of 10 stations",r.height*.042f,Mint);
            for (int i=0;i<3;i++)
            {
                Rect cell = Area(box,.064f+i*.30f,.326f,.27f,.34f);
                Fill(cell,new Color(.32f,.49f,.44f,.29f),r.height*.03f);
                if(i==0) DrawTool(Area(cell,.07f,.04f,.86f,.57f),Tool.Seed);
                else Icon(Area(cell,.07f,.06f,.86f,.49f),i==1?Glyph.Basket:Glyph.Leaf,i==1?Sand:Mint);
                string value = i==0 ? savedSeeds+" seeds" : i==1 ? savedHarvest+" picked" : Mathf.Min(3,savedHarvest)+"/3 herbs";
                DrawText(Area(cell,.06f,.61f,.88f,.32f),null,value,.044f*r.height,Ivory);
            }
            DrawText(Area(box,.04f,.675f,.92f,.09f),null,savedHarvest<3 ? "Every harvest adds a pot to the herb shelf." : "Your herb shelf is full!",.038f*r.height,Ivory);
            Button(Area(box,.22f,.79f,.56f,.16f),2,"play_stage","TO THE GARDEN",StartGarden,true,Glyph.Play);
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
            if (mode!=ScreenMode.Pause) DrawGate();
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
                DrawText(detail,null,duel ? "The clock is running. Leaving ends this round." : "Day "+day+"   /   "+harvest+" harvested",h*.04f,Mint);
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
