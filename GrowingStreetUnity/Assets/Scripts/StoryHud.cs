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
            if(!full && (Guide==1 || Guide==2 || Guide==4 || Introducing)) { DrawGuide(r); return; }
            bool teaching=!full && Guide is 5 or 6;
            if(!teaching) RoundButton(new Rect(r.x,r.y,d,d),1,full?Glyph.Back:Glyph.Menu,full?Resume:Pause);
            var title=Area(r,full?.67f:.355f,0,full?.33f:.357f,.139f);
            if(!teaching)
            {
            Plate(title,Panel,Edge,.035f*h);
            if(lastTask!=(int)Step || lastCount!=story.Deposits || lastPoints!=story.Points)
            {
                lastTask=(int)Step; lastCount=story.Deposits; lastPoints=story.Points;
                storyHeading=story.Restored?"Mission 02":"Mission 01";
                if(Step is TaskId.Pickup or TaskId.Sort) storyHeading+="    /    "+story.Deposits+" / 6";
                if(story.Restored) storyHeading+="    /    "+story.delivered+" / 4";
            }
            DrawText(Area(title,.04f,0,.92f,.425f),null,storyHeading,h*.041f,Mint,true);
            DrawText(Area(title,.03f,.395f,.94f,.53f),null,Guide==7 && hero.position.y>.31f?"Go downstairs":WaterChoice?WaterGoals[story.waterPlan]:Step==TaskId.Travel?Destinations[story.delivered*2+story.choice]:Goals[(int)(Step==TaskId.Choose && !AtGoal?TaskId.Collection:Step)],h*.046f,Ivory);
            if(!full)
            {
                var score=new Rect(r.xMax-.261f*h,r.y+.145f*h,.258f*h,.069f*h);
                Plate(score,Panel,Edge,h*.018f);
                DrawText(score,null,story.Points+" pts",h*.041f,Sand,true);
            }
            }
            Rect map=new(r.x+d*1.06f,r.y,h*.315f,h*.282f);
            bool indoors=!full && (Step==TaskId.Door || (houseCount>0 || Step==TaskId.Sleep) &&
                Mathf.Abs(hero.position.x-Bedroom.Origin.x)<3 && Mathf.Abs(hero.position.z-Bedroom.Origin.z)<5.9f);
            float scale=h*(indoors?.0315f:.0075f);
            Vector2 Radar(Vector3 p)
            {
                if(full) return ProjectMap(p);
                Vector2 point=map.center+(indoors?
                    new Vector2(p.x-Bedroom.Origin.x,Bedroom.Origin.z+1.85f-p.z):new Vector2(p.x,-p.z-3.3f))*scale;
                return new Vector2(Mathf.Clamp(point.x,map.x+.013f*h,map.xMax-.013f*h),
                    Mathf.Clamp(point.y,map.y+.013f*h,map.yMax-.013f*h));
            }
            if(!full)
            {
                Plate(map,Panel,Edge,.022f*h);
                if(!teaching) Hit(map,4,OpenPlan);
                void Block(float x,float z,float w,float depth,bool floor=false)=>
                    Fill(new Rect(Radar(new Vector3(x-w/2,0,z+depth/2)),new Vector2(w,depth)*scale),floor?new Color(.12f,.21f,.23f,.94f):Edge,h*.004f);
                if(indoors)
                {
                    var o=Bedroom.Origin;
                    Block(o.x,o.z+1.85f,5.6f,7.66f,true);
                    Block(o.x,o.z+Bedroom.FlightZ,3.6f,1.26f);
                    for(int i=0;i<Bedroom.Treads;i++)
                        Block(o.x-Bedroom.HalfRun+(i+.5f)*2*Bedroom.HalfRun/Bedroom.Treads,
                            o.z+Bedroom.FlightZ,.04f,1.26f);
                    if(hero.position.y>Bedroom.Rise*.5f)
                    {
                        Block(Bedroom.Bed.x,Bedroom.Bed.z,.84f,1.96f);
                        Block(o.x-.538f,o.z+2,.84f,1.96f);
                        Block(o.x+1.075f,o.z+2.59f,1.34f,1.96f);
                        Block(o.x,o.z+2.47f,.116f,4.16f);
                    }
                    else
                    {
                        Block(o.x+2.32f,o.z+.53f,.79f,1.86f);
                        Block(o.x-1.91f,o.z+1.47f,1.64f,.59f);
                        Block(o.x+1.473f,o.z+.525f,.739f,1.079f);
                        Block(o.x+.838f,o.z+.542f,.39f,.409f);
                    }
                }
                else
                {
                    Block(-6.68f,-9.16f,6,4.36f);
                    Block(6.68f,-9.16f,6,4.36f);
                    Block(-5.15f,8.83f,3.4f,3.65f);
                    Block(1.45f,-16.74f,2.76f,.92f);
                    Block(Plot.x,Plot.z,1.49f,1.49f);
                    if(Step<=TaskId.Pump) Block(Pool.x,Pool.z,1.46f,1.48f);
                    if(!story.Complete) Block(TankBase.x,TankBase.z,.76f,.75f);
                    foreach(var bed in Beds) Block(bed.x,0,1.74f,1.29f);
                    Block(-11.18f,0,.55f,24);
                    Block(11.18f,0,.55f,24);
                    Block(0,12.4f,22,.45f);
                    Block(-6,-12.54f,9,.3f);
                    Block(6,-12.54f,9,.3f);
                }
            }
            float dot=h*(full?.008f:.0048f);
            if(!indoors && !full)
                for(int i=0;i<neighbours.Count && (Guide==0 || Guide>8+i);i++)
                {
                    var person=Around(Radar(neighbours[i].position),h*.034f);
                    Fill(person,Mint,person.width/2);
                    DrawText(person,null,i==0?"O":i==1?"G":"P",h*.025f,Ink,true);
                }
            if(Guide!=5)
            {
            for(int n=startCell;n>=0 && route.Next(n)!=n;n=route.Next(n))
                Fill(Around(Radar(RoutePoint(n)),dot),Sand,dot/2);
            var previous=Radar(hero.position);
            for(int i=0;i<houseCount;i++)
            {
                var end=Radar(housePath[i]);
                int samples=Mathf.CeilToInt((end-previous).magnitude/(dot*1.3f));
                for(int j=1;j<=samples;j++)
                    Fill(Around(Vector2.Lerp(previous,end,j/(float)samples),dot),Sand,dot/2);
                previous=end;
            }
            }
            var p=Radar(hero.position);
            var target=Around(Radar(MarkerAnchor),dot*6.3f);
            Fill(target,Sand,target.width/2);
            DrawText(target,null,"X",target.height*.77f,Ink,true);
            if(!full) DrawText(Area(map,.81f,.02f,.17f,.18f),null,"N",.028f*h,Ivory,true);
            Fill(Around(p,dot*3.45f),Ivory,dot*2);
            Fill(Around(p+new Vector2(hero.forward.x,-hero.forward.z)*dot*3.2f,dot*2.1f),Mint,dot);
            if(full)
            {
                var hint=Area(r,.70f,.77f,.28f,.124f);
                Button(hint,6,"resume_adventure","Resume",Resume,true,Glyph.Play);
                return;
            }
            if(teaching) { DrawGuide(r); Pointer(new(map.center.x,map.yMax),h,1); return; }
            var gps=new Rect(map.x,map.yMax+h*.011f,map.width,h*.091f);
            Plate(gps,Panel,routeVisible?Mint:Edge,h*.022f);
            DrawText(gps,null,routeVisible?"GPS   ON":"GPS   OFF",.041f*h,Ivory,true);
            Hit(gps,885,TogglePath);
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Camera,ToggleCamera);
            RoundButton(new Rect(r.xMax-d*2.1f,r.y,d,d),3,Glyph.Bag,OpenInventory);
            Hit(title,5,PointRoute);
            if(Needed!=Tool.Hand && Needed!=tool)
            {
                Button(Area(r,.361f,.846f,.278f,.123f),7,null,"Open the bag",OpenInventory,true,Glyph.Bag);
            }
            int metres=Mathf.CeilToInt(Vector3.Distance(hero.position,Goal));
            if(metres!=lastMetres) { lastMetres=metres; rangeLabel=metres+" m"; }
            if(WaterChoice && story.waterPlan==3 && AtGoal && !AdultReady)
                DrawText(Area(r,.756f,.819f,.232f,.144f),null,"Wait for Grandpa",.046f*h,Sand,true);
            else if(AtGoal || NearbyScrap()>=0) Button(Area(r,.756f,.819f,.232f,.144f),8,null,WaterChoice?WaterActions[story.waterPlan]:Step==TaskId.Travel && !story.ServiceRoute?"Look":Step==TaskId.Travel && story.ServiceRoute?(story.delivered==3?"Call":"Deliver"):Actions[(int)Step],UseStory,true);
            else Button(Area(r,.776f,.84f,.214f,.117f),8,null,rangeLabel,PointRoute,false,Glyph.Map);
            if(Guide==7 && AtGoal) Pointer(Area(r,.872f,.81f,0,0).center,h);
            DrawStick();
        }

        void PointRoute()=>RouteToGoal(true);

        void DrawSort(Rect r)
        {
            float h=r.height;
            Plate(Area(r,.14f,.18f,.72f,.64f),Panel,Edge,.044f*h);
            ItemIcon(Area(r,.314f,.282f,0,0).center,story.carried%3,h*.108f);
            DrawText(Area(r,.36f,.23f,.32f,.12f),null,ScrapNames[story.carried%3],.066f*h,Ivory,true);
            for(int i=0;i<3;i++)
            {
                int bin=i;
                var slot=Area(r,.19f+i*.214f,.37f,.193f,.292f);
                bool hint=feedback && Time.unscaledTime<sortHintUntil && i==story.carried%3;
                Plate(slot,Ink,hint?Sand:Edge,h*.032f);
                if(hint) Pointer(new(slot.center.x,slot.y),h);
                ItemIcon(Area(slot,.5f,.36f,0,0).center,i,.145f*h);
                DrawText(Area(slot,.045f,.655f,.91f,.29f),null,TrayNames[i],.041f*h,Ivory);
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
            int count=0,index=0;
            foreach(var entry in StoryTools) if(CanEquip(entry)) count++;
            for(int i=0;i<StoryTools.Length;i++)
            {
                Tool entry=StoryTools[i];
                bool ready=CanEquip(entry);
                if(!ready) continue;
                var slot=Area(r,.5f-.076f*count+(index++)*.152f,.366f,.143f,.296f);
                if(Guide==3) Pointer(new(slot.center.x,slot.yMax),h,1);
                Plate(slot,Ink,entry==tool?Sand:entry==Needed?Mint:Edge,h*.02f);
                var icon=Area(slot,.13f,.05f,.74f,.58f);
                if(!ready) Icon(icon,Glyph.Lock,Edge);
                else if(entry==Tool.Sapling) Icon(icon,Glyph.Leaf,Mint);
                else if(entry==Tool.Grabber) DrawGrabber(icon.center+Vector2.up*(h*.073f),h*.143f,.42f);
                else DrawTool(icon,entry);
                DrawText(Area(slot,.04f,.63f,.92f,.315f),null,StoryNames[i],h*.039f,ready?Ivory:Edge);
                if(ready) Hit(slot,10+i,()=>{bagChoice=entry;EquipFromBag();});
            }
            if(Guide!=3) DrawText(Area(r,.15f,.693f,.7f,.098f),null,!story.HasGrabber?"Collect tools at the nursery":
                Step<=TaskId.Sort?"Gloves on":Step==TaskId.Irrigate?"Clean water   1 / 1":"Clean water   0 / 1",h*.043f,Mint);
        }
    }
}
