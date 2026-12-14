using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static readonly string[] Goals={
            "Go to the Garden","Go to the Garden","Take gloves and grabber","Collect litter","Sort at the station",
            "Inspect standing water","Use the supervised pump","Get the planting kit","Dig in the marked soil",
            "Set the sapling","Cover the roots","Fill at the clean tap","Water the sapling","Return Home","Go to bed",
            "Visit your tree","Return to the station","Choose a destination","Follow your route","Level 1 complete"
        };
        static readonly string[] Actions={
            "Open door","Explore","Take kit","Pick up","Sort","Inspect","Start pump","Take kit","Dig","Plant","Cover",
            "Fill","Water","Return","Sleep","Look","Inspect","Choose","Interact","Continue"
        };
        int lastTask=-1,lastCount=-1,lastPoints=-1,lastMetres=-1;
        string storyHeading,rangeLabel;
        void DrawStory(Rect r)
        {
            float h=r.height,d=h*.128f;
            if(mode==ScreenMode.Inventory) { StoryBag(r); return; }
            if(mode==ScreenMode.Sorting) { DrawSort(r); return; }
            if(mode==ScreenMode.Decision) { DrawDecision(r); return; }
            bool full=mode==ScreenMode.GardenMap;
            if(busy) { DrawFilm(r); return; }
            RoundButton(new Rect(r.x,r.y,d,d),1,full?Glyph.Back:Glyph.Menu,full?Resume:Pause);
            var title=Area(r,full?.67f:.295f,0,full?.33f:.41f,.139f);
            Plate(title,Panel,Edge,.035f*h);
            if(lastTask!=(int)Step || lastCount!=story.Deposits || lastPoints!=story.Points)
            {
                lastTask=(int)Step; lastCount=story.Deposits; lastPoints=story.Points;
                storyHeading=(story.Restored?"02":"01")+"    /    "+story.Points+" pts";
                if(Step is TaskId.Pickup or TaskId.Sort) storyHeading+="    /    "+story.Deposits+" / 6";
                if(story.Restored) storyHeading+="    /    "+story.delivered+" / 4";
            }
            DrawText(Area(title,.04f,0,.92f,.425f),null,storyHeading,h*.041f,Mint,true);
            DrawText(Area(title,.03f,.395f,.94f,.53f),null,Step==TaskId.Travel?Destinations[story.delivered*2+story.choice]:Goals[(int)(Step==TaskId.Choose && !AtGoal?TaskId.Collection:Step)],h*.046f,Ivory);
            Rect map=new(r.x+d*1.08f,r.y,h*.27f,h*.232f);
            float scale=h*.00645f;
            Vector2 Radar(Vector3 p)=>full?ProjectMap(p):map.center+new Vector2(p.x,-p.z-3.3f)*scale;
            if(!full)
            {
                Plate(map,Panel,Edge,.022f*h);
                Hit(map,4,OpenPlan);
                void Block(float x,float z,float w,float depth)=>
                    Fill(new Rect(Radar(new Vector3(x-w/2,0,z+depth/2)),new Vector2(w,depth)*scale),Edge,h*.004f);
                Block(-6.68f,-9.16f,6,4.36f);
                Block(6.68f,-9.16f,6,4.36f);
                Block(-5.15f,8.83f,3.4f,3.65f);
                Block(1.45f,-16.74f,2.76f,.92f);
                foreach(var bed in Beds) Block(bed.x,0,1.74f,1.29f);
                Block(-11.18f,0,.55f,24);
                Block(11.18f,0,.55f,24);
                Block(0,12.4f,22,.45f);
                Block(-6,-12.54f,9,.3f);
                Block(6,-12.54f,9,.3f);
            }
            float dot=h*(full?.008f:.0048f);
            for(int n=startCell;n>=0 && route.Next(n)!=n;n=route.Next(n))
                Fill(Around(Radar(RoutePoint(n)),dot),Sand,dot/2);
            var p=Radar(hero.position);
            Fill(Around(Radar(MapGoal),dot*3.65f),Sand,dot*2);
            Fill(Around(p,dot*3.45f),Ivory,dot*2);
            Fill(Around(p+new Vector2(Mathf.Sin(yaw*Mathf.Deg2Rad),-Mathf.Cos(yaw*Mathf.Deg2Rad))*dot*2.5f,dot*1.64f),Mint,dot);
            if(full)
            {
                var hint=Area(r,.70f,.77f,.28f,.124f);
                Button(hint,6,"resume_adventure","Resume",Resume,true,Glyph.Play);
                return;
            }
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Camera,ToggleCamera);
            RoundButton(new Rect(r.xMax-d*2.1f,r.y,d,d),3,Glyph.Bag,OpenInventory);
            Hit(title,5,PointRoute);
            if(startCell>=0 || AtGoal) DrawRoutePin(r,h);
            if(Needed!=Tool.Hand && Needed!=tool)
            {
                Button(Area(r,.361f,.846f,.278f,.123f),7,null,"Open the bag",OpenInventory,true,Glyph.Bag);
            }
            int metres=Mathf.CeilToInt(Flat(hero.position,Goal));
            if(metres!=lastMetres) { lastMetres=metres; rangeLabel=metres+" m"; }
            if(AtGoal) Button(Area(r,.756f,.819f,.232f,.144f),8,null,Step==TaskId.Travel && story.ServiceRoute?(story.delivered==3?"Call":"Deliver"):Actions[(int)Step],UseStory,true);
            else Button(Area(r,.776f,.84f,.214f,.117f),8,null,rangeLabel,PointRoute,false,Glyph.Map);
            DrawStick();
        }

        void DrawRoutePin(Rect r,float h)
        {
            Vector3 aim=LeadPoint()+Vector3.up*(.62f+.075f*Mathf.Sin(Time.time*3));
            Vector3 screen=view.WorldToScreenPoint(aim);
            Vector2 arrow=new(screen.x,Screen.height-screen.y);
            if(screen.z<=0 || !r.Contains(arrow))
            {
                var relative=view.transform.InverseTransformPoint(aim);
                arrow=new Vector2(relative.x>0?r.xMax-h*.058f:r.x+h*.058f,r.center.y);
            }
            arrow.y=Mathf.Clamp(arrow.y,r.y+h*.284f,r.yMax-h*.325f);
            Rect pin=Around(arrow,h*.074f);
            Plate(pin,Sand,Ivory,pin.width/2);
            DrawText(pin,null,screen.z<=0?(arrow.x>r.center.x?">":"<"):"V",h*.051f,Ink,true);
        }

        void PointRoute()=>RouteToGoal(true);

        void DrawSort(Rect r)
        {
            float h=r.height;
            Plate(Area(r,.14f,.18f,.72f,.64f),Panel,Edge,.044f*h);
            DrawText(Area(r,.22f,.23f,.56f,.12f),null,Materials[story.carried%3],.066f*h,Ivory,true);
            for(int i=0;i<3;i++)
            {
                int bin=i;
                var slot=Area(r,.19f+i*.214f,.37f,.193f,.292f);
                Plate(slot,Ink,Edge,h*.032f);
                ItemIcon(Area(slot,.5f,.36f,0,0).center,i,.145f*h);
                DrawText(Area(slot,.045f,.655f,.91f,.29f),null,Materials[i],.041f*h,Ivory);
                Hit(slot,20+i,()=>SortInto(bin));
            }
            DrawText(Area(r,.21f,.68f,.58f,.092f),null,feedback?"Try another tray":"Pick a tray",.044f*h,Sand);
        }
        static readonly Tool[] StoryTools={Tool.Hand,Tool.Grabber,Tool.Trowel,Tool.Sapling,Tool.Can};
        static readonly string[] StoryNames={"Hand","Grabber","Trowel","Sapling","Can"};
        void StoryBag(Rect r)
        {
            float h=r.height;
            Plate(Area(r,.09f,.16f,.82f,.68f),Panel,Edge,h*.045f);
            RoundButton(new Rect(r.x,r.y,h*.13f,h*.13f),1,Glyph.Back,CloseInventory);
            DrawText(Area(r,.22f,.198f,.56f,.13f),"inventory","BACKPACK",h*.066f,Ivory,true);
            for(int i=0;i<StoryTools.Length;i++)
            {
                Tool entry=StoryTools[i];
                bool ready=i==0 || i==1 && story.HasGrabber || i>1 && story.HasKit && (i!=3 || Step<=TaskId.Place);
                if(Step==TaskId.Sort && entry!=Tool.Grabber) ready=false;
                var slot=Area(r,.125f+i*.152f,.366f,.143f,.296f);
                Plate(slot,Ink,entry==tool?Sand:entry==Needed?Mint:Edge,h*.02f);
                var icon=Area(slot,.13f,.05f,.74f,.58f);
                if(!ready) Icon(icon,Glyph.Lock,Edge);
                else if(entry==Tool.Sapling) Icon(icon,Glyph.Leaf,Mint);
                else if(entry==Tool.Grabber) DrawGrabber(icon.center+Vector2.up*(h*.073f),h*.143f,.42f);
                else DrawTool(icon,entry);
                DrawText(Area(slot,.04f,.63f,.92f,.315f),null,StoryNames[i],h*.039f,ready?Ivory:Edge);
                if(ready) Hit(slot,10+i,()=>{bagChoice=entry;EquipFromBag();SyncProps();});
            }
            DrawText(Area(r,.15f,.693f,.7f,.098f),null,!story.HasGrabber?"Collect tools at the nursery":
                Step<=TaskId.Sort?"Gloves on":Step==TaskId.Irrigate?"Clean water   1 / 1":"Clean water   0 / 1",h*.043f,Mint);
        }
    }
}
