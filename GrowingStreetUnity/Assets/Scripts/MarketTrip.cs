using System.Collections;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        bool marketTrip;
        Transform gateLeft,gateRight,westLeft,westRight;
        float westOpen;
        const float GateSpan=.964f;
        float gateOpen;
        LunchRound lunch;
        Texture2D fruitArt,marketArabic;
        float breakTime;
        bool MarketReady => GardenComplete && !duel && !carrying;
        bool AtStand
        {
            get
            {
                Vector3 delta=hero.position-StreetDetails.Stand;
                return Mathf.Abs(delta.x)<1.68f && delta.z>.40f && delta.z<2.38f;
            }
        }

        // The two leaves swing out towards the market. The open passage is
        // maintained for the whole outside trip, including the return journey.
        void BuildGate()
        {
            var mesh=new StreetMesh();
            void Beam(float x,float y,float w,float h,string colour)
            {
                Color32 c=ColorOf(colour);
                Vector3 a=new(x-w/2,y-h/2,.033f), b=new(x+w/2,y-h/2,.033f);
                Vector3 u=Vector3.up*h, v=Vector3.back*.066f;
                mesh.Panel(a,b,b+u,a+u,c);
                mesh.Panel(b+v,a+v,a+v+u,b+v+u,c);
                mesh.Panel(a+v,a,a+u,a+u+v,c);
                mesh.Panel(b,b+v,b+u+v,b+u,c);
                mesh.Panel(a+u,b+u,b+u+v,a+u+v,c);
                mesh.Panel(a+v,b+v,b,a,c);
            }
            for(int j=-4;j<=4;j++)
            {
                float height=1.54f-.016f*j*j;
                Beam(.132f*j,.074f+height/2,.042f,height,"224441");
                Beam(.132f*j,.11f+height,.057f,.075f,"DDA554");
            }
            Beam(0,.22f,1.15f,.14f,"28564A");
            Beam(0,1.20f,1.15f,.09f,"28564A");
            Beam(0,.65f,1.15f,.045f,"AA8850");
            var gate=Group(transform,"Market gate",Vector3.forward*StreetDetails.GateZ);
            Mesh leaf=mesh.Finish("Brass tipped grille");
            Transform Hinge(Transform mount,int sign)
            {
                var pivot=Group(mount,"Gate hinge",Vector3.right*(sign*GateSpan));
                var grille=StreetMesh.Place(pivot,leaf,Vector3.left*(sign*GateSpan*.5f));
                grille.localScale=new Vector3(GateSpan/1.15f,1,1);
                var barrier=grille.gameObject.AddComponent<BoxCollider>();
                barrier.center=Vector3.up*.831f;
                barrier.size=new Vector3(1.15f,1.574f,.095f);
                return pivot;
            }
            foreach(int side in new[]{-1,1})
                for(int i=0;i<2;i++)
                    Box(gate,"Mounting strap",side*1.064f,.225f+.973f*i,0,.249f,.09f,.127f,"AA8850");
            gateLeft=Hinge(gate,-1);
            gateRight=Hinge(gate,1);
            var west=Group(transform,"River gate",new(-StreetDetails.EdgeX,0,PatioRoute.GateZ));
            west.localRotation=Quaternion.Euler(0,-90,0);
            foreach(int side in new[]{-1,1})
                for(int i=0;i<2;i++)
                    Box(west,"Hinge strap",side*1.057f,.225f+.973f*i,0,.214f,.09f,.127f,"AA8850");
            westLeft=Hinge(west,-1);
            westRight=Hinge(west,1);
        }

        Mesh repairMesh, caseMesh;
        Transform testedCase;
        int benchRevision=-1, benchState=-1;

        void SyncRepairBench()
        {
            // Test the loaded carrier along the tabletop. Local left is world
            // -Z. Keep the base supported and stop short of the sample rack.
            if(testedCase && showLoadUntil>0)
            {
                float t=Mathf.Clamp01((Time.unscaledTime-showLoadUntil+1.25f)/1.08f);
                float slide=Mathf.Sin(Mathf.PI*t);
                testedCase.localPosition=StreetDetails.RepairBase+Vector3.back*(.21f*slide*slide);
                if(t>=1) showLoadUntil=0;
            }
            if(benchRevision==project.Revision) return;
            benchRevision=project.Revision;
            int state=project.Fit + (project.PegSeated?2:0) + (project.PegChecked?4:0)
                + (project.Spare?8:0) + (project.BoxReady?16:0);
            if(benchState==state) return;
            if(!repairMesh)
            {
                var fittings=new StreetMesh();
                RepairJoinery(fittings,null);
                repairMesh=fittings.Finish("Market repair bench");
                caseMesh=new Mesh { name="Light load test" };
                var stand=StreetMesh.Place(scenery,repairMesh,StreetDetails.RepairBase);
                testedCase=StreetMesh.Place(scenery,caseMesh,StreetDetails.RepairBase);
                testedCase.localRotation=stand.localRotation=Quaternion.Euler(0,-90,0);
            }
            var mesh=new StreetMesh();
            RepairJoinery(mesh,project);
            mesh.WriteTo(caseMesh);
            benchState=state;
        }

        // Local +Z faces the child. Only the carrier changes with the activity.
        static void RepairJoinery(StreetMesh mesh,CornerProject model)
        {
            const string wood="A56B42", dark="74442F", trim="D29E63", iron="324B48", brass="E5B354";
            void Pin(float x,float y,float z,float r,float depth,string tint)
            {
                Color32 c=ColorOf(tint);
                Vector3 centre=new(x,y,z), axis=Vector3.back*depth;
                Vector3 Edge(int i)
                {
                    float angle=i*Mathf.PI/6;
                    return centre+new Vector3(Mathf.Cos(angle)*r,Mathf.Sin(angle)*r,0);
                }
                for(int i=0;i<12;i++)
                {
                    Vector3 a=Edge(i), b=Edge(i+1);
                    mesh.Triangle(centre,a,b,c);
                    mesh.Panel(a,a+axis,b+axis,b,c);
                }
            }

            if(model==null)
            {
                mesh.Board(0,.02f,0,1.84f,.04f,.54f,trim);
                for(int i=-1;i<=1;i++)
                {
                    mesh.Board(i*.59f,-.14f,.277f,.565f,.21f,.014f,dark);
                    mesh.Board(i*.59f,-.14f,.293f,.54f,.184f,.018f,wood);
                    mesh.Board(i*.59f,-.12f,.319f,.14f,.03f,.034f,iron);
                }
                // The solid board behind these tools is part of the market survey.
                for(int i=0;i<6;i++)
                {
                    float x=-.715f+.286f*i;
                    mesh.Board(x,.56f,-.211f,.278f,.93f,.014f,i%2==0?wood:"B5794D");
                    Pin(x,.854f,-.131f,.014f,.073f,brass);
                    mesh.Board(x,.83f,-.136f,.018f,.047f,.01f,iron);
                    mesh.Board(x,.809f,-.163f,.018f,.012f,.049f,iron);
                    mesh.Board(x,.635f,-.169f,.038f,.25f,.032f,i%2==0?trim:iron);
                    mesh.Board(x,.53f,-.169f,.047f,.05f,.041f,dark);
                    if(i%3==0)
                    {
                        mesh.Board(x,.789f,-.17f,.187f,.058f,.059f,iron);
                        mesh.Board(x-.087f,.789f,-.17f,.038f,.073f,.067f,"607876");
                    }
                    else if(i%3==1)
                    {
                        mesh.Board(x,.78f,-.17f,.147f,.039f,.048f,iron);
                        for(int side=-1;side<=1;side+=2)
                            mesh.Board(x+.052f*side,.814f,-.17f,.043f,.057f,.048f,iron);
                    }
                    else
                    {
                        mesh.Board(x,.78f,-.17f,.115f,.04f,.046f,trim);
                        mesh.Board(x,.666f,-.147f,.053f,.177f,.016f,brass);
                        for(int tick=0;tick<7;tick++)
                            mesh.Board(x-.012f,.594f+tick*.023f,-.137f,tick%2==0?.028f:.015f,.004f,.004f,dark);
                    }
                }
                mesh.Board(0,1.047f,-.202f,1.81f,.046f,.118f,dark);
                // Two spare blanks on a low rack. The tested box gains its pin
                // only on a correct fit, or when an adult supplies a sound spare.
                mesh.Board(-.43f,.144f,.025f,.625f,.208f,.05f,iron);
                mesh.Board(-.566f,.146f,.071f,.118f,.118f,.042f,brass);
                Pin(-.291f,.146f,.092f,.059f,.042f,brass);
                return;
            }
            string stain=model.Spare?"397D73":wood;
            mesh.Board(.42f,.056f,.058f,.568f,.032f,.278f,dark);
            for(int side=-1;side<=1;side+=2)
                for(int row=0;row<3;row++)
                    Pin(.42f+side*.238f,.101f+.062f*row,.198f,.007f,.004f,brass);
            for(int side=-1;side<=1;side+=2)
            {
                mesh.Board(.42f+side*.267f,.164f,.058f,.034f,.184f,.272f,stain);
                for(int row=0;row<3;row++)
                    mesh.Board(.42f,.101f+.062f*row,.058f+side*.121f,.5f,.058f,.03f,stain);
                mesh.Board(.42f+side*.211f,.258f,.214f,.04f,.26f,.034f,trim);
            }
            mesh.Board(.42f,.404f,.214f,.462f,.032f,.034f,dark);
            Pin(.209f,.166f,.242f,.024f,.011f,brass);
            string peg=model.PegChecked?"7BE0BE":model.PegSeated?brass:"33241B";
            if(model.Fit==0) mesh.Board(.631f,.166f,.24f,.064f,.064f,.018f,peg);
            else Pin(.631f,.166f,.249f,.032f,.018f,peg);
            if(model.BoxReady)
            {
                mesh.Board(.42f,.188f,.056f,.216f,.232f,.106f,"F6E4BB");
                mesh.Board(.42f,.188f,.111f,.043f,.23f,.004f,"448F68");
            }
        }

        static bool BlocksGate(Vector3 point)
        {
            float z=point.z-StreetDetails.GateZ;
            return Mathf.Abs(point.x)<GateSpan+.43f && z> -GateSpan-.43f && z<.43f;
        }

        void SlideGate()
        {
            bool approach=hero.position.x< -StreetDetails.EdgeX+3.05f &&
                (hero.position.x< -StreetDetails.EdgeX || Mathf.Abs(hero.position.z-PatioRoute.GateZ)<2.52f);
            westOpen=Mathf.MoveTowards(westOpen,(approach || EscortAtGate) && !inLobby?1:0,Time.deltaTime*1.85f);
            float swing=90*Mathf.SmoothStep(0,1,westOpen);
            westLeft.localRotation=Quaternion.Euler(0,swing,0);
            westRight.localRotation=Quaternion.Euler(0,-swing,0);
            bool outside=hero.position.z<StreetDetails.GateZ;
            bool near=hero.position.z<StreetDetails.GateZ+3.05f && Mathf.Abs(hero.position.x)<2.40f;
            float target=!inLobby && (outside || near)?1:0;
            if(gateOpen==target) return;
            gateOpen=Mathf.MoveTowards(gateOpen,target,Time.deltaTime*1.85f);
            float degrees=90*Mathf.SmoothStep(0,1,gateOpen);
            gateLeft.localRotation=Quaternion.Euler(0,degrees,0);
            gateRight.localRotation=Quaternion.Euler(0,-degrees,0);
        }

        void ContinueStory()
        {
            if(!story.ReadyForNextLevel) StartStory();
            else if(finishedStages==2) StartMarket();
            else if(project.Visiting) FreeGarden();
            else if(StreetProgress>=3) ContinueProject();
            else StartGarden();
        }

        // The lobby and map must start the same walk. Opening either screen
        // must never count as reaching the station or finishing an action.
        void ContinueProject()
        {
            StartGarden();
            project.ResumeFromMeal(true);
            StartProjectRoute();
        }

        void FreeGarden()
        {
            LeaveProjectRoute();
            StartGarden();
        }

        void StartMarket()
        {
            if(!GardenComplete) return;
            StartGarden();
            body.enabled=false;
            hero.position=MarketSpawn;
            body.enabled=true;
            GuideMarket();
        }

        void GuideMarket()
        {
            if(!MarketReady || busy) return;
            StopMoving();
            Resume();
            marketTrip=true;
            Equip(Tool.Hand);
            FocusMarket();
        }

        Vector3 MarketWaypoint()
        {
            // Use the same walkable turns as the ground ribbon, including when
            // the player has hidden it. The first frame may precede the survey.
            if(marketTrip && gardenRouteId==4 && !courseDirty && courseCell==startCell)
                foreach(var turn in course)
                    if(Flat(hero.position,turn)>.53f)
                        return turn+Vector3.up*1.15f;
            // If standing beside a villa, go round its front before aiming at the arch.
            if(hero.position.z<StreetDetails.GateZ-.36f && Mathf.Abs(hero.position.x)>3.54f)
                return new Vector3(hero.position.x,1,StreetDetails.GateZ+.28f);
            if(hero.position.z>StreetDetails.GateZ+.4f ||
               (hero.position.z>StreetDetails.GateZ && Mathf.Abs(hero.position.x)>1)) return new Vector3(0,1.37f,StreetDetails.GateZ);
            if(hero.position.z>-StreetDetails.EdgeZ+.65f) return new Vector3(0,1,-StreetDetails.EdgeZ);
            if(hero.position.z<StreetDetails.Stand.z+.48f)
                return StreetDetails.Stand+new Vector3(-2.48f,1,1.31f);
            return StreetDetails.Stand+new Vector3(0,1.61f,.56f);
        }

        void FocusMarket()
        {
            Vector3 to=MarketWaypoint()-hero.position;
            desiredYaw=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;
            desiredPitch=first?4:14;
            focusUntil=Time.unscaledTime+4;
        }

        const string WatchedLunch="street.watchLunch";
        readonly Transform[] oranges=new Transform[2];
        Transform lunchLid;

        void OpenLunch()
        {
            if(busy || mode!=ScreenMode.Play || !AtStand || !MarketReady) return;
            if(story.Complete && PlayerPrefs.GetInt(WatchedLunch)==0) { WatchLunch(); return; }
            StartPacking();
        }

        void WatchLunch()
        {
            if(busy || !MarketReady || !AtStand || mode!=ScreenMode.Play || !story.Complete) return;
            StartCoroutine(ShowLunchLesson());
        }

        IEnumerator ShowLunchLesson()
        {
            busy=true;
            StopMoving();
            try
            {
                yield return Demonstrate(TaskId.Done,Practice.Lunch);
                PlayerPrefs.SetInt(WatchedLunch,1);
                PlayerPrefs.Save();
            }
            finally { busy=false; }
            StartPacking();
        }

        void StartPacking()
        {
            marketTrip=true;
            Overlay(ScreenMode.Lunch);
            Equip(Tool.Hand);
            Vector3 to=StreetDetails.Stand-hero.position;
            to.y=0;
            hero.rotation=Quaternion.LookRotation(to);
            FocusMarket();
            if(!fruitArt) fruitArt=Resources.Load<Texture2D>("Maadi/Lunch");
            lunch=new LunchRound();
        }

        // Temporary packing board bridges the crate rails at the real stall.
        // No choice or score is recorded by this demonstration.
        void SetUpLunchDemo()
        {
            samples=Group(transform,"Packing board",StreetDetails.Stand+new Vector3(0,1.196f,.038f));
            Box(samples,"Board",0,-.017f,0,.907f,.034f,.547f,"E1B984");
            foreach(int sign in new[]{-1,1})
            {
                foreach(int edge in new[]{-1,1})
                    Box(samples,"Foot",sign*.438f,-.207f,edge*.211f,.016f,.348f,.047f,"8C6143");
            }
            var lunchbox=Group(samples,"Reusable box",new(.17f,0,.026f));
            Box(lunchbox,"Base",0,.012f,0,.352f,.024f,.225f,"356962");
            for(int s=-1;s<=1;s+=2)
            {
                Box(lunchbox,"Short side",s*.169f,.081f,0,.014f,.148f,.225f,"3A9186");
                Box(lunchbox,"Long side",0,.081f,s*.105f,.33f,.148f,.015f,"489E90");
            }
            lunchLid=Group(lunchbox,"Hinge",new(0,.16f,-.113f));
            Box(lunchLid,"Lid",0,.013f,.113f,.371f,.026f,.233f,"ECC17A");
            Box(lunchLid,"Seal",0,-.001f,.113f,.332f,.008f,.197f,"F9E6C3");
            Box(lunchLid,"Clip",0,.001f,.237f,.096f,.036f,.014f,"237469");
            for(int i=0;i<oranges.Length;i++)
            {
                var orange=Group(samples,"Orange",Vector3.zero);
                Ball(orange,"Peel",Vector3.zero,new(.117f,.106f,.114f),"F39822");
                Ball(orange,"Leaf",new(.017f,.052f,0),new(.045f,.011f,.022f),"528235")
                    .localRotation=Quaternion.Euler(0,0,16);
                oranges[i]=orange;
            }
        }

        void LunchShot(Clip clip,float t)
        {
            bool pack=clip==Clip.PackLunch, open=clip==Clip.Reopen;
            float angle=pack?Ease(t,.66f,.95f):open?1-Ease(t,.05f,.34f):0;
            lunchLid.localRotation=Quaternion.Euler(-110*(1-angle),0,0);
            for(int i=0;i<oranges.Length;i++)
            {
                float move=pack?Ease(t,.06f+i*.285f,.355f+i*.285f):open?1:0;
                float eaten=open?Ease(t,.36f+i*.25f,.61f+i*.25f):0;
                float pick=clip==Clip.Portion?Ease(t,.04f+i*.43f,.45f+i*.43f):1;
                var start=new Vector3(-.194f,.055f,.088f-i*.184f);
                var end=new Vector3(.09f+i*.159f,.078f,.026f);
                oranges[i].localPosition=Vector3.Lerp(start,end,move)+Vector3.up*(
                    .20f*Mathf.Sin(move*Mathf.PI)+.063f*Mathf.Sin(pick*Mathf.PI)+.23f*eaten);
                oranges[i].localScale=Vector3.one*(1-eaten);
            }
            Vector3 centre=samples.position+new Vector3(open?.12f:0,.09f,0);
            Shot(centre+new Vector3(-.09f,.63f,.72f),centre);
        }

        void LunchPreviewButton(Rect r)
        {
            if(MarketReady) Button(Area(r,.397f,.175f,.206f,.116f),27,null,"Watch",WatchLunch,false,Glyph.Play);
        }

        void DrawTrip(Rect r)
        {
            float h=r.height,d=Mathf.Min(h*.136f,r.width*.109f);
            RoundButton(new Rect(r.x,r.y,d,d),1,Glyph.Menu,Pause);
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Camera,ToggleCamera);
            Rect radar=new(r.x+1.1f*d,r.y,1.34f*d,d);
            DrawRadar(radar);
            Hit(radar,4,OpenPlan);
            Rect board=Area(r,.28f,0,.44f,.145f);
            Plate(board,Panel,Edge,.029f*h);
            MarketText(Area(board,.05f,.04f,.90f,.38f),3,"03   /   FRUIT MARKET",.036f*h,Mint);
            bool inside=hero.position.z>StreetDetails.GateZ;
            MarketText(Area(board,.04f,.41f,.92f,.52f),AtStand?2:inside?0:1,
                AtStand?"Pack your lunch":inside?"Walk through the gate":"Go to the fruit stall",.048f*h,Ivory);
            Hit(board,5,FocusMarket);
            if(AtStand) LunchPreviewButton(r);
            MarketButton(Area(r,.776f,.83f,.218f,.157f),25,AtStand?2:3,
                AtStand?"Pack lunch":"Find stall",AtStand?OpenLunch:FocusMarket,true);
            MarketButton(Area(r,.797f,.17f,.197f,.092f),26,4,"Garden tools",()=>marketTrip=false,false);
            if(!AtStand)
            {
                Vector3 p=view.WorldToScreenPoint(MarketWaypoint());
                Vector2 pt=new(p.x,Screen.height-p.y);
                if(p.z<=0 || !Area(r,.052f,.20f,.896f,.516f).Contains(pt))
                    pt=new Vector2(p.x<Screen.width*.5f?r.x+d*.55f:r.xMax-d*.55f,r.center.y);
                Rect pin=Around(pt,h*.115f);
                Plate(pin,Sand,Ivory,h*.06f);
                DrawText(pin,null,"3",h*.064f,Ink,true);
                Hit(pin,34,FocusMarket);
            }
            DrawStick();
        }

        // Pre-shaped Arabic atlas. The interface uses the existing Latin font for English.
        void MarketText(Rect rect,int row,string english,float size,Color color)
        {
            if(!arabic) { DrawLatin(rect,english,size,color,true,TextAnchor.MiddleCenter); return; }
            if(!marketArabic) marketArabic=Resources.Load<Texture2D>("Maadi/MarketAR");
            if(!marketArabic) { DrawText(rect,null,english,size,color); return; }
            float width=MarketWidth[row],em=64f/MarketSize[row],ratio=width/64;
            float height=Mathf.Min(Mathf.Min(size*1.06f*em,rect.height),rect.width/ratio);
            Rect uv=new(.5f*(row%2)+(512-width)/2048,1-(row/2+1)/16f,width/1024,1/16f);
            GUI.color=color;
            GUI.DrawTextureWithTexCoords(new Rect(rect.center.x-height*ratio*.5f,rect.center.y-height/2,height*ratio,height),marketArabic,uv);
            GUI.color=Color.white;
        }

        void MarketButton(Rect r,int id,int row,string title,System.Action action,bool hot)
        {
            Plate(r,hot?Sand:Panel,hot?Ivory:Edge,r.height*.25f);
            MarketText(Area(r,.036f,.055f,.928f,.89f),row,title,r.height*.39f,hot?Ink:Ivory);
            Hit(r,id,action);
        }

        void ShowBreak()
        {
            if(lunch.AtBreak || lunch.Selection<0) return;
            lunch.Open();
            breakTime=Time.unscaledTime;
            if(lunch.Complete)
            {
                finishedStages=Mathf.Max(3,finishedStages);
                LaterVisit(true);
                Save();
            }
        }

        void DrawMeal(Rect r,LunchRound.Plan plan,float eaten)
        {
            float width=Mathf.Min(r.width,r.height*1.42f);
            var box=Around(r.center,width);
            Sprite(box,fruitArt,plan.Bag?1:0,2,Color.white);
            for(int i=0;i<plan.Count;i++)
            {
                float t=i<lunch.Need?Mathf.SmoothStep(0,1,Mathf.Clamp01(1.65f*eaten-.53f*i)):0;
                if(t>=1) continue;
                var point=box.center+width*new Vector2((i-(plan.Count-1)*.5f)*.248f,.044f-.20f*t);
                Sprite(Around(point,width*.298f*(1-t)),fruitArt,2+lunch.Trip,2,Color.white);
            }
        }

        void DrawLunch(Rect r)
        {
            float h=r.height;
            Fill(Full,new Color(.016f,.067f,.079f,.77f));
            RoundButton(new Rect(r.x,r.y,h*.122f,h*.122f),1,Glyph.Back,Resume);
            var title=Area(r,.11f,.005f,.78f,.09f);
            if(!lunch.AtBreak)
            {
                MarketText(title,27,"03   /   NO-WASTE LUNCH      "+(lunch.Trip+1)+" / 2",h*.047f,Mint);
                var need=Area(r,.36f,.098f,.28f,.133f);
                for(int i=0;i<lunch.Need;i++)
                    Sprite(Around(need.center+Vector2.right*((i-.5f*(lunch.Need-1))*.117f*h),.119f*h),
                        fruitArt,2+lunch.Trip,2,Color.white);
                for(int i=0;i<3;i++)
                {
                    int choice=i;
                    var plan=lunch.Option(i);
                    var card=Area(r,.04f+.31f*i,.247f,.294f,.528f);
                    bool picked=i==lunch.Selection;
                    Plate(card,picked?Sand:Ivory,picked?Ivory:Edge,h*.037f);
                    DrawMeal(Area(card,.04f,.136f,.92f,.61f),plan,0);
                    DrawText(Area(card,.047f,.025f,.21f,.16f),null,"×"+plan.Count,h*.05f,Ink);
                    if(picked) Icon(Area(card,.798f,.028f,.17f,.149f),Glyph.Check,Ink);
                    MarketText(Area(card,.026f,.78f,.948f,.18f),plan.Bag?9:8,
                        plan.Bag?"Single-use bag":"Reusable box",h*.042f,Ink);
                    Hit(card,61+i,()=>lunch.Choose(choice));
                }
                Rect send=Area(r,.30f,.817f,.40f,.147f);
                if(lunch.Selection>=0) MarketButton(send,68,11,"Open at break",ShowBreak,true);
                else MarketText(send,10,"Choose a lunch",h*.044f,Ivory);
                return;
            }
            float elapsed=Time.unscaledTime-breakTime;
            MarketText(title,5,"BREAK TIME",h*.053f,Mint);
            DrawMeal(Area(r,.34f,.15f,.32f,.32f),lunch.Packed,elapsed*1.21f);
            if(elapsed<.85f) return;
            bool bag=lunch.Packed.Bag;
            int result=lunch.Clean?15:lunch.Left==0?14:bag?12:13;
            string why=result switch
            {
                12=>"One fruit left over and a bag to throw away.",
                13=>"One fruit left over. Take just what you need.",
                14=>"The bag goes in the bin. Try the reusable box.",
                _=>"All eaten! I can use my box again."
            };
            MarketText(Area(r,.055f,.502f,.89f,.10f),result,why,h*.056f,Ivory);
            if(lunch.Complete)
            {
                MarketText(Area(r,.09f,.626f,.82f,.074f),19,"CLASS CHALLENGE",h*.041f,Mint);
                MarketText(Area(r,.08f,.70f,.84f,.079f),20,"Tomorrow try a lunch with no leftovers or throwaway bags.",h*.043f,Ivory);
                MarketButton(Area(r,.18f,.821f,.30f,.146f),65,23,"Back to garden",StartGarden,false);
                MarketButton(Area(r,.52f,.821f,.30f,.146f),66,18,"Street map",()=>{ Home(); SelectPage(LobbyPage.Map); OpenMap(); },true);
            }
            else MarketButton(Area(r,.32f,.818f,.36f,.148f),67,lunch.Clean?17:16,
                lunch.Clean?"Tomorrow's lunch":"Try again",lunch.Next,true);
        }
    }
}
