using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        float focusUntil;
        int helper = -1;
        static readonly string[] Family = { "Omar", "Grandma", "Grandpa" };
        static readonly string[] Advice = {
            "Try the blue tap by the herb shelf.",
            "Wait two mornings after watering.",
            "Cover each seed with the trowel."
        };
        static readonly string[] SoilState = { "Ready to dig", "Open hole", "Seed planted", "Needs water",
            "Watered", "Seedling", "Ready to pick" };
        static readonly string[] SoilKeys = { "bare","hole","sown","covered","wet","shoot","ripe" };
        static Vector3 Site(int i) => i==3 ? Tap : Beds[i];
        void FocusSite(int i)
        {
            chosen=i;
            focusUntil=Time.unscaledTime+7;
            Vector3 v=Site(i)-hero.position;
            if(v.sqrMagnitude>.01f) desiredYaw=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
            desiredPitch=first?Mathf.Clamp(58f/Mathf.Max(1,v.magnitude),10,51):18;
        }
        void Locate(int i) { Resume(); FocusSite(i); }

        void AskFamily()
        {
            if(helper<0) return;
            message="talk"+helper;
            visibleHint=null;
            hintUntil=Time.unscaledTime+5;
            Vector3 v=neighbours[helper].position-hero.position;
            desiredYaw=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
            desiredPitch=first?1:8;
        }
        void Nearby()
        {
            int nearby=-1;
            float distance=2.35f*2.35f;
            for(int i=0;i<neighbours.Count;i++)
            {
                float d=(neighbours[i].position-hero.position).sqrMagnitude;
                if (d>=distance) continue;
                distance=d;
                nearby=i;
            }
            helper=nearby;
        }

        void DrawGarden(Rect r)
        {
            float h=r.height, d=h*.138f;
            Rect menu=new(r.x,r.y,d,d);
            Rect camera=new(r.xMax-d,r.y,d,d);
            Rect radar=new(r.x+d*1.11f,r.y,d*1.35f,d);
            Rect bag=new(r.xMax-d*2.12f,r.y,d,d);
            var goal=GardenGoal();
            Rect objective=Area(r,.296f,0,.408f,.138f);
            Plate(objective,Panel,Edge,.036f*h);
            DrawText(Area(objective,.04f,.055f,.92f,.365f),null,
                duel ? "P"+(player+1)+"   /   "+(Mathf.FloorToInt(Time.time)-timerStart)+"s   /   "+mistakes+" misses"
                : "DAY "+day+"    /    "+(chosen==3?"WATER TAP":"BED "+Numbers[chosen]),
                h*.038f,Mint,true);
            DrawText(Area(objective,.032f,.405f,.936f,.53f),goal.key,goal.title,h*.051f,Ivory);

            if(!busy)
            {
                RoundButton(menu,1,Glyph.Menu,Pause);
                RoundButton(camera,2,Glyph.Camera,ToggleCamera);
                RoundButton(bag,3,Glyph.Bag,OpenInventory);
                DrawRadar(radar,false);
                Hit(radar,4,OpenPlan);
                Hit(objective,5,SelectNextTarget);
                if(BasketWithinReach())
                    Button(Area(r,0,.177f,.25f,.125f),6,carrying?"basket_put":"basket_pick",
                        carrying?"Put down":"Pick up",MoveBasket,false,Glyph.Basket);
                if(helper>=0)
                    Button(Area(r,.765f,.177f,.235f,.125f),7,null,Family[helper],AskFamily,false,Glyph.Duo);
                DrawDestination(r);
            }

            float gap=.011f*h;
            float width=Mathf.Min(h*.202f,r.width*.131f);
            float total=4*width+3*gap;
            for (int i=0;i<4;i++)
            {
                Tool item=(Tool)i;
                Rect tile=new(r.center.x-total*.5f+i*(width+gap),r.yMax-.203f*h,width,.203f*h);
                bool active=tool==item;
                bool pressed=!busy && Hit(tile,10+i,()=>Equip(item));
                if(active) Fill(Inset(tile,-h*.004f),Sand,h*.036f);
                Plate(tile,pressed ? Ink : Panel,active ? Sand : Edge,.032f*h);
                DrawTool(Area(tile,.085f,.045f,.83f,.656f),item);
                DrawText(Area(tile,.03f,.707f,.94f,.248f),ToolKeys[i],ToolNames[i],.037f*h,active?Sand:Ivory);
                if (item==Tool.Can || item==Tool.Seed)
                {
                    var counter=Area(tile,.58f,.015f,.419f,.252f);
                    Fill(counter,Ink,h*.016f);
                    DrawText(counter,null,item==Tool.Can ? water+"/3" : seeds.ToString(),h*.034f,Ivory);
                }
            }
            if(!busy)
            {
                bool grow=beds[0] is 4 or 5 || beds[1] is 4 or 5 || beds[2] is 4 or 5;
                bool close=Vector3.Distance(Site(chosen),hero.position)<=2.05f;
                Rect action=Area(r,.795f,.822f,.205f,.16f);
                if(close && !(chosen<3 && beds[chosen] is 4 or 5))
                {
                    var act=CurrentAction();
                    Button(action,20,act.key,act.title,Interact,true);
                }
                else if(!grow) Button(action,21,"level_map","Find",OpenPlan,false,Glyph.Map);
                if(grow)
                    Button(close && !(chosen<3 && beds[chosen] is 4 or 5) ? Shift(action,-.175f*h) : action,22,
                        "next_day","Next day",AdvanceDay,true,Glyph.Sun);
            }

            if(visibleHint!=message)
            {
                visibleHint=message;
                hintUntil=Time.unscaledTime+4.5f;
            }
            if(!busy && Time.unscaledTime<hintUntil)
            {
                Rect hint=Area(r,.213f,.67f,.574f,.096f);
                Fill(hint,Panel,h*.035f);
                int guide=message=="talk0"?0:message=="talk1"?1:message=="talk2"?2:-1;
                DrawText(Area(hint,.03f,0,.94f,1),guide<0?message:null,guide<0?EnglishHint(message):
                    Family[guide]+": "+Advice[guide],h*.039f,Ivory);
            }
            DrawStick();
        }

        void DrawDestination(Rect r)
        {
            bool needTap=chosen<3 && beds[chosen]==3 && water==0 && tool==Tool.Can;
            int site=needTap?3:chosen;
            Vector3 world=Site(site)+Vector3.up*(site==3?1.85f:beds[site]==6?1.25f:.82f);
            Vector3 location=view.WorldToScreenPoint(world);
            Vector2 pixel=new(location.x,Screen.height-location.y);
            float d=r.height*.098f;
            if(location.z<=0 || !Area(r,.053f,.169f,.894f,.455f).Contains(pixel))
            {
                Vector3 local=view.transform.InverseTransformPoint(world);
                pixel=new Vector2(local.x<0?r.x+d*.72f:r.xMax-d*.72f,r.y+r.height*.44f);
            }
            Rect pin=Around(pixel,d);
            Plate(pin,Sand,Ivory,d*.5f);
            if(site==3) DrawTool(Inset(pin,d*.11f),Tool.Can);
            else DrawText(pin,null,Numbers[site],d*.60f,Ink,true);
            Hit(Around(pixel,d*1.24f),30+site,()=>FocusSite(site));
        }

        // The small and large plans use the same world-space projection (north is +Z).
        void DrawRadar(Rect box,bool expanded)
        {
            Plate(box,Panel,Edge,box.height*.15f);
            var plot=Inset(box,box.height*.08f);
            float xRange=Mathf.Max(7,Mathf.Abs(hero.position.x)+1);
            float zRange=Mathf.Max(5,Mathf.Abs(hero.position.z)+1);
            Vector2 Project(Vector3 v) => new(plot.center.x+v.x*plot.width/(2*xRange),
                plot.center.y-v.z*plot.height/(2*zRange));
            float unit=box.height;
            Fill(Area(plot,0,.40f,1,.27f),new Color(.86f,.78f,.59f,.16f),unit*.03f);
            Fill(Area(plot,.456f,0,.09f,1),new Color(.86f,.78f,.59f,.16f),unit*.03f);
            for(int i=0;i<4;i++)
            {
                int index=i;
                Vector2 center=Project(Site(i));
                float mark=unit*(expanded ? .157f:.164f);
                mark=Mathf.Min(mark,plot.width*1.12f/xRange);
                var spot=Around(center,mark);
                Fill(spot,i==chosen?Sand:i==3?ColorOf("75DDEB"):Mint,mark*.28f);
                if(expanded)
                {
                    if(i==3) DrawTool(Inset(spot,mark*.085f),Tool.Can);
                    else DrawText(spot,null,Numbers[i],mark*.61f,Ink,true);
                    Hit(Inset(spot,-mark*.07f),40+i,()=>Locate(index));
                }
            }
            Vector2 me=Project(hero.position);
            if(!plot.Contains(me))
            {
                me.x=Mathf.Clamp(me.x,plot.x,plot.xMax);
                me.y=Mathf.Clamp(me.y,plot.y,plot.yMax);
            }
            float arrow=unit*(expanded ? .067f:.17f);
            Fill(Around(me,arrow),Ivory,arrow*.5f);
            float rad=yaw*Mathf.Deg2Rad;
            Fill(Around(me+new Vector2(Mathf.Sin(rad),-Mathf.Cos(rad))*arrow*.64f,arrow*.44f),Sand,arrow*.24f);
        }
        void DrawPlan(Rect r)
        {
            Fill(Full,new Color(0,.045f,.06f,.65f));
            Rect panelRect=Area(r,.035f,.04f,.93f,.92f);
            Plate(panelRect,Panel,Edge,r.height*.052f);
            RoundButton(Area(panelRect,.02f,.03f,.088f,.14f),1,Glyph.Back,Resume);
            DrawText(Area(panelRect,.12f,.023f,.47f,.14f),"level_map","GARDEN MAP",r.height*.079f,Ivory,true);
            DrawRadar(Area(panelRect,.03f,.21f,.548f,.695f),true);
            for(int i=0;i<4;i++)
            {
                int index=i;
                string name=i==3?"Tap   /   "+water+" of 3":Numbers[i]+"   "+SoilState[beds[i]];
                Button(Area(panelRect,.607f,.12f+i*.20f,.36f,.162f),50+i,
                    i==3?"tap":SoilKeys[beds[i]],name,()=>Locate(index),chosen==i);
            }
        }
    }
}
