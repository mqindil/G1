using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        readonly CornerProject project=new();
        bool projectOpen, choosingHelp;

        bool projectTrip;
        bool OnProjectRoute=>projectTrip && project.Stop>=0 && !onMission && !marketTrip &&
            !inLobby && !duel && !carrying && StreetProgress>=3;
        Vector3 ProjectPoint
        {
            get
            {
                var stop=CornerProject.Stops[project.Stop];
                return new Vector3(stop.x,.04f,stop.z);
            }
        }
        bool AtProject=>OnProjectRoute && project.InRange(hero.position.x,hero.position.y,hero.position.z) &&
            !Physics.Linecast(hero.position+Vector3.up*.8f,ProjectPoint+Vector3.up*.8f,1,QueryTriggerInteraction.Ignore);

        void StartProjectRoute()
        {
            if(project.Stop<0 || busy || duel || carrying || StreetProgress<3) return;
            projectTrip=true;
            ClearProjectInput();
        }

        void LeaveProjectRoute()
        {
            projectTrip=false;
            ClearProjectInput();
        }

        void DrawProjectRoute(Rect r)
        {
            float h=r.height;
            RoundButton(Around(Area(r,.05f,.08f,0,0).center,.137f*h),1,Glyph.Menu,Pause);
            RoundButton(Around(Area(r,.95f,.08f,0,0).center,.137f*h),2,Glyph.Camera,ToggleCamera);
            Button(Area(r,.112f,0,.17f,.144f),948,null,"Close",LeaveProjectRoute,false,Glyph.Back);
            var goal=Area(r,.30f,0,.48f,.144f);
            Plate(goal,Panel,Edge,h*.024f);
            DrawText(Area(goal,.034f,0,.932f,1),null,project.Prompt,h*.048f,Ivory,true);
            GuidanceSwitch(Around(Area(r,.05f,.247f,0,0).center,.137f*h));
            if(project.Finished && (project.Number==7 || project.Number==9 || project.Number==10 || project.Number==12))
            {
                var read=Area(r,.28f,.18f,.44f,.13f);
                Plate(read,Panel,Edge,.018f*h);
                Icon(Around(Area(read,arabic?.88f:.12f,.5f,0,0).center,.083f*h),project.Number==7?Glyph.Duo:project.Number==10?Glyph.Sun:project.Number==12?Glyph.Leaf:project.Booked?Glyph.Phone:Glyph.Check,Mint);
                DrawText(Area(read,arabic?.02f:.22f,0,.76f,1),null,project.Result,.045f*h,Ivory,true);
            }
            if(project.Number==8 && project.SignPlaced)
            {
                var pair=Area(r,.292f,.178f,.493f,.125f);
                Plate(pair,Panel,Edge,h*.02f);
                Icon(Around(Area(pair,.12f,.5f,0,0).center,h*.088f),Glyph.Duo,Mint);
                DrawText(Area(pair,.227f,0,.741f,1),null,
                    (hero.position.x>=PatioRoute.NearCurb && !CrossingClear()) || Flat(hero.position,neighbours[2].position)>2.7f?"Wait with Grandpa":"Walk with Grandpa",.042f*h,Ivory,true);
            }
            if(project.Number==11 && project.Phase==0)
                Button(Area(r,.338f,.177f,.324f,.145f),951,null,project.OtherView?"Previous":"Next",project.ChangeView,false,Glyph.Center);
            if(project.CanReorder)
                Button(Area(r,.332f,.18f,.336f,.145f),950,null,project.AtLight?"Find the drip":"Empty room",project.OtherRoom);
            if(project.Number==5)
            {
                Drop(Area(r,.817f,.19f,.12f,.18f));
                if(project.Reported) Icon(Around(Area(r,.93f,.25f,0,0).center,h*.066f),Glyph.Check,Mint);
            }
            if(AtProject)
            {
                if(project.Number==4 && project.PegChecked)
                {
                    var status=Area(r,.35f,.168f,.38f,.112f);
                    Plate(status,Panel,Edge,h*.024f);
                    DrawText(status,null,project.BoxReady?"Box ready":"Adult checked",h*.044f,Mint,true);
                }
                if(project.LiveObservation) DrawBankTarget(r);
                else if(!project.Finished)
                    Button(Area(r,.61f,.811f,.363f,.166f),949,null,project.Prompt,OpenProject,true);
            }
            else
            {
                WalkRangeForProject(r);
                Vector3 local=view.transform.InverseTransformPoint(ProjectPoint);
                if(local.z<0 || Mathf.Abs(local.x)>local.z*.74f)
                    Icon(Around(Area(r,local.x<0?.07f:.93f,.46f,0,0).center,.118f*h),
                        local.x<0?Glyph.Back:Glyph.Next,Sand);
            }
            DrawStick();
        }

        void WalkRangeForProject(Rect r)
        {
            var box=Area(r,.769f,.836f,.206f,.127f);
            Plate(box,Panel,Edge,.025f*r.height);
            DrawText(box,null,Flat(hero.position,ProjectPoint)<5?"Near":"Far",.043f*r.height,Mint,true);
        }

        void ProjectEntry(Rect r)
        {
            if(project.Stop>=0 && StreetProgress>=3)
                Button(Area(r,.325f,.31f,.35f,.145f),910,null,project.Prompt,StartProjectRoute,false,Glyph.Map);
            else if(project.Number==2 && chosen>=0 && chosen<Beds.Length &&
                Vector3.Distance(hero.position,Beds[chosen])<=2.05f)
            {
                if(!project.SoilDone)
                    Button(Area(r,.334f,.31f,.332f,.145f),911,null,"Check the soil",OpenSoil,false,Glyph.Leaf);
                else if(project.BedCondition(beds[chosen]) is string condition)
                {
                    var tag=Area(r,.36f,.158f,.28f,.084f);
                    Plate(tag,Panel,Edge,.022f*r.height);
                    DrawText(tag,null,condition,.042f*r.height,beds[chosen]==3?Sand:Mint,true);
                }
            }
        }

        void OpenSoil()
        {
            if(chosen<0 || chosen>=Beds.Length || Vector3.Distance(hero.position,Beds[chosen])>2.05f) return;
            project.StartSoil(chosen,day);
            OpenProject();
        }

        void OpenProject()
        {
            if(project.Finished || duel || busy || mode!=ScreenMode.Play || carrying || !story.ReadyForNextLevel) return;
            if(project.Number>=3 && !AtProject) return;
            StopMoving();
            // The final test is a world action at the actual bench. The
            // child can move, turn or leave after the adult's safety check.
            if(project.Number==4 && project.PegChecked && !project.Finished)
            {
                project.Act(4,project.Revision);
                if(project.BoxReady) showLoadUntil=Time.unscaledTime+1.25f;
                ClearProjectInput();
                return;
            }
            if(project.Visiting && project.WalkingHome)
            {
                project.Visit(false);
                LeaveProjectRoute();
                return;
            }
            choosingHelp=false;
            project.SampleLight(night>.4f);
            projectOpen=true;
            ClearProjectInput();
        }

        void ClearProjectInput()
        {
            buttons.Clear();
            touchButtons.Clear();
        }

        void CloseProject()
        {
            choosingHelp=projectOpen=false;
            ClearProjectInput();
        }

        float showLoadUntil, showOutcomeUntil;
        bool ReadProject()
        {
            if(!onMission && !duel && !busy) project.ResumeFromMeal(StreetProgress>=3);
            if(!projectOpen && project.Finished && !busy && mode==ScreenMode.Play && !duel && !onMission)
            {
                if(project.Number==4 && Time.unscaledTime<showLoadUntil) return true;
                if(Time.unscaledTime<showOutcomeUntil) return true;
                project.CopyTo(recap);
                return recap.Showing!=0;
            }
            if(!projectOpen)
            {
                if(project.LiveObservation && !busy && mode==ScreenMode.Play && AtProject &&
                    BankPixel(Layout,out _)) project.Watch(Time.unscaledDeltaTime);
                return false;
            }
            if(!choosingHelp) project.Watch(Time.unscaledDeltaTime);
            if(Input.GetKeyDown(KeyCode.Escape)) CloseProject();
            else ReadButtons();
            return true;
        }

        void ChooseSupport(int grade)
        {
            project.Support(grade);
            confirmedGrade=project.Grade;
            PlayerPrefs.SetInt(GradeKey,confirmedGrade);
            PlayerPrefs.Save();
            choosingHelp=false;
            ClearProjectInput();
        }

        void ProjectTap(int slot,int revision)
        {
            if(!projectOpen || choosingHelp || busy || mode!=ScreenMode.Play) return;
            if(project.Number>=3 && !AtProject) { CloseProject(); return; }
            int before=project.Stop;
            project.Act(slot,revision);
            if(project.Finished && (project.Number>=5 && project.Number<=10 && project.Number!=8))
                showOutcomeUntil=Time.unscaledTime+(project.Number==6?2f:1.25f);
            ClearProjectInput();
            // Show the table once the plan is ready and once after delivery.
            // Re-entry paints the next action from the current revision.
            if(project.Number==3 && project.Finished) showOutcomeUntil=Time.unscaledTime+2f;
            if(project.Number==12 && project.Finished) showOutcomeUntil=Time.unscaledTime+2.2f;
            if(project.LiveObservation || project.Finished || project.Stop!=before ||
                (project.Number==4 && project.PegChecked) ||
                (project.Number==12 && (project.Phase==6 || project.Phase==7))) CloseProject();
        }

        void ObjectTap(Rect area,int slot)
        {
            int revision=project.Revision;
            bool down=Hit(area,920+slot,()=>ProjectTap(slot,revision));
            Plate(area,down?Pine:Ink,Edge,.08f*area.height);
        }

        void ObjectName(Rect area,string title)
            =>DrawText(Area(area,.035f,.68f,.93f,.295f),null,title,.043f*Layout.height,Ivory,true);

        void DrawProject(Rect r)
        {
            float h=r.height;
            Plate(Area(r,.02f,.02f,.96f,.96f),Panel,Edge,h*.036f);
            RoundButton(Around(Area(r,.095f,.125f,0,0).center,.145f*h),912,Glyph.Back,CloseProject);
            Button(Area(r,.805f,.052f,.15f,.144f),913,null,"Help",()=>{choosingHelp=!choosingHelp; ClearProjectInput();});
            DrawText(Area(r,.17f,.049f,.62f,.148f),null,
                choosingHelp?"Your grade":project.Prompt,h*.058f,Ivory,true);
            if(choosingHelp)
            {
                for(int i=0;i<6;i++)
                {
                    int grade=i+1;
                    Button(Area(r,.092f+.139f*(arabic?5-i:i),.34f,.12f,.216f),940+i,null,Numbers[i],()=>ChooseSupport(grade));
                }
                Button(Area(r,.25f,.689f,.50f,.165f),946,null,"Start with help",()=>ChooseSupport(1),true);
                return;
            }
            switch(project.Number)
            {
                case 4: DrawRepair(r); break;
                case 5: DrawLeak(r); break;
                case 6: DrawPacking(r); break;
                case 7: DrawSign(r); break;
                case 8: DrawCrossing(r); break;
                case 9: DrawAir(r); break;
                case 10: DrawRest(r); break;
                case 11: DrawWildlife(r); break;
                case 12: DrawExchange(r); break;
                case 2: DrawMoisture(r); break;
                case 3: DrawPortions(r); break;
            }
            if(project.Feedback!=null)
                DrawText(project.Number is 7 or 11?Area(r,.06f,.792f,.518f,.121f):Area(r,.14f,.82f,.72f,.125f),null,project.Feedback,h*.051f,Sand,true);
        }

        Rect Tile(Rect r,int at,int count)=>Area(r,.07f+at*.87f/count,.339f,.85f/count,.407f);

        void Piece(Rect r,int at,int count,int slot,string title,Glyph glyph,bool placed=false)
        {
            var tile=Tile(r,at,count);
            ObjectTap(tile,slot);
            Icon(Around(Area(tile,.50f,.345f,0,0).center,r.height*.17f),glyph,placed?Mint:Ivory);
            ObjectName(tile,title);
            if(placed) Icon(Around(Area(tile,.85f,.19f,0,0).center,.074f*r.height),Glyph.Check,Mint);
        }

        void DrawPortions(Rect r)
        {
            float h=r.height;
            if(project.Phase==0)
            {
                for(int i=0;i<3;i++)
                {
                    Rect seat=Tile(r,i,3);
                    ObjectTap(seat,i);
                    if(i<project.Guests) Icon(Around(Area(seat,.5f,.135f,0,0).center,.09f*h),Glyph.Duo,Mint);
                    Vector2 dish=Area(seat,.5f,.62f,0,0).center;
                    Fill(Around(dish,.235f*h),Ivory,.118f*h);
                    Fill(Around(dish,.19f*h),Edge,.095f*h);
                    if((project.Served&(1<<i))!=0) Fill(Around(dish,.135f*h),Sand,.068f*h);
                }
            }
            else if(project.Phase<3)
            {
                if(project.Phase==1) Piece(r,0,2,3,"Food",Glyph.Basket);
                else Piece(r,0,2,6,"Save food",Glyph.Check,true);
                Piece(r,1,2,4,"Peel",Glyph.Leaf);
                Icon(Around(Area(r,.5f,.27f,0,0).center,h*.116f),project.Phase==1?Glyph.Bag:Glyph.Basket,Mint);
            }
            else
            {
                Piece(r,0,2,5,"Dry leaves",Glyph.Leaf);
                var compost=Tile(r,1,2);
                Plate(compost,Ink,Edge,h*.024f);
                DrawGrabber(compost.center+h*.04f*Vector2.up,.13f*h,.65f);
                ObjectName(compost,"Compost");
            }
        }

        void DrawRepair(Rect r)
        {
            float h=r.height;
            int rev=project.Revision;
            Rect box=Area(r,.305f,.24f,.39f,.25f);
            if(project.Phase==0) ObjectTap(box,0);
            DrawCrate(box,project.Phase>=2,project.Fit);
            if(project.Phase==0)
                Icon(Around(Area(r,.5f,.61f,0,0).center,.14f*h),Glyph.Center,Sand);
            if(project.Phase==1)
                for(int i=0;i<2;i++)
                {
                    Rect part=Area(r,.092f+.246f*i,.56f,.225f,.187f);
                    ObjectTap(part,i);
                    Fill(Around(part.center,.112f*h),Sand,i==0?0:.056f*h);
                    if(i==project.Rejected)
                        Stroke(part.min,new Vector2(part.xMax,part.yMax),.009f*h,Ivory);
                }
            if(project.Phase==2)
                Button(Area(r,.104f,.56f,.365f,.187f),923,null,"Ask for repair",()=>ProjectTap(3,rev),false,Glyph.Duo);
            if(project.Phase is 1 or 2)
                Button(Area(r,.61f,.56f,.308f,.187f),922,null,"Use a spare",()=>ProjectTap(2,rev));
        }

        void DrawCrate(Rect box,bool fitted,int fit)
        {
            float h=box.height;
            Fill(Area(box,.04f,.28f,.92f,.72f),Sand,.057f*h);
            for(int i=0;i<2;i++) Fill(Area(box,.04f,.46f+.25f*i,.92f,.047f),Ink);
            Fill(Area(box,.14f,.09f,.72f,.092f),Ivory);
            for(int side=0;side<2;side++) Fill(Area(box,.14f+side*.66f,.09f,.06f,.45f),Ivory);
            var hole=Area(box,.83f,.416f,0,0).center;
            Fill(Around(hole,.355f*h),Ink,fit==0?0:.18f*h);
            if(fitted) Fill(Around(hole,.26f*h),Mint,fit==0?0:.13f*h);
        }

        void Drop(Rect r)
        {
            float t=Mathf.Repeat(Time.unscaledTime,1);
            float d=r.height;
            Vector2 pos=Area(r,.5f,.20f+.51f*t*t,0,0).center;
            Fill(Around(pos,d*.24f),Mint,d*.12f);
            var ring=Area(r,.5f,.75f,0,0).center;
            Plate(Around(ring,d*(.21f+.26f*t)),Ink,Mint,d*.31f);
        }

        void DrawLeak(Rect r)
        {
            bool lamp=project.AtLight;
            var item=Tile(r,0,2);
            ObjectTap(item,lamp?2:project.Phase);
            if(lamp) Icon(Around(Area(item,.5f,.35f,0,0).center,.18f*r.height),Glyph.Sun,Sand);
            else Drop(Area(item,.15f,0,.70f,.68f));
            ObjectName(item,lamp?"Switch off":project.Prompt);
            Piece(r,1,2,3,"Ask for both",Glyph.Duo);
            if(project.Feedback==null)
            {
                DrawText(Area(r,.1f,.77f,.38f,.12f),null,project.Reported?"Reported":"Still dripping",.041f*r.height,Mint,true);
                if(project.LightOff) Icon(Around(Area(r,.64f,.83f,0,0).center,.096f*r.height),Glyph.Check,Mint);
            }
        }

        void DrawPacking(Rect r)
        {
            if(project.Phase==0)
            {
                Piece(r,0,2,0,"Use your bag",Glyph.Bag);
                Piece(r,1,2,1,"Borrow a case",Glyph.Basket);
                return;
            }
            float h=r.height;
            Rect PackArea(float x,float y,float w,float d)=>Area(r,arabic?1-x-w:x,y,w,d);
            Icon(Around(PackArea(.143f,.325f,0,0).center,h*.122f),
                project.Borrowed?Glyph.Basket:Glyph.Bag,Mint);
            for(int i=0;i<3;i++)
            {
                var space=PackArea(.219f+i*.192f,.22f,.174f,.19f);
                ObjectTap(space,4+i);
                int item=project.AtSlot(i);
                if(item>=0)
                {
                    PackPicture(space,item);
                    // Early grades can spot the duplicate by shape, even before reading.
                    if(project.Guided && project.ExtraPencil(i))
                        Icon(Around(Area(space,.83f,.25f,0,0).center,h*.061f),Glyph.Back,Sand);
                }
                else DrawText(space,null,Numbers[i],.053f*h,Mint,true);
            }
            for(int i=0;i<4;i++)
            {
                var piece=PackArea(.055f+i*.154f,.47f,.144f,.275f);
                ObjectTap(piece,i);
                if(project.AtSlot(0)==i || project.AtSlot(1)==i || project.AtSlot(2)==i)
                    Icon(Around(piece.center,h*.093f),Glyph.Check,Mint);
                else
                {
                    PackPicture(Area(piece,0,0,1,.62f),i);
                    ObjectName(piece,CornerProject.Items[i]);
                }
            }
            int rev=project.Revision;
            Button(PackArea(.69f,.503f,.254f,.193f),927,null,"Check the list",()=>ProjectTap(7,rev),false,Glyph.Check);
        }

        void PackPicture(Rect tile,int item)
        {
            if(item==0) Envelope(Area(tile,.19f,.18f,.62f,.64f),true);
            else if(item==2) ItemIcon(tile.center,1,tile.height*.79f);
            else
            {
                Stroke(Area(tile,.34f,.81f,0,0).center,Area(tile,.68f,.16f,0,0).center,.125f*tile.height,Sand);
                Fill(Around(Area(tile,.68f,.16f,0,0).center,tile.height*.148f),Ivory);
            }
        }

        void DrawSign(Rect r)
        {
            float h=r.height;
            DrawText(Area(r,.32f,.203f,.36f,.108f),null,project.Evening?"Evening":"Daylight",.05f*h,Mint,true);
            for(int i=0;i<2;i++)
            {
                var place=Area(r,arabic?.654f-.293f*i:.066f+.293f*i,.332f,.28f,.377f);
                ObjectTap(place,i);
                if((i==1)==project.SignAtWindow)
                {
                    var sign=Area(place,.176f,.126f,.648f,.45f);
                    Fill(sign,project.Readable?Ivory:Pine,h*.018f);
                    if(project.Readable) Icon(Around(sign.center,h*.135f),Glyph.Next,Ink);
                    else Fill(Area(sign,.25f,.36f,.5f,.28f),Edge);
                }
                ObjectName(place,i==0?"Shade":"Window");
            }
            var lamp=Area(r,arabic?.075f:.666f,.332f,.259f,.377f);
            ObjectTap(lamp,2);
            Icon(Around(Area(lamp,.5f,.334f,0,0).center,h*.15f),Glyph.Sun,project.Lamp?Sand:Edge);
            ObjectName(lamp,project.Lamp?"Switch off":"Lamp");
            int rev=project.Revision;
            if(project.Phase==1)
                Button(Area(r,.602f,.77f,.328f,.158f),923,null,"Test the sign",()=>ProjectTap(3,rev),true,Glyph.Duo);
        }

        void DrawCrossing(Rect r)
        {
            float h=r.height;
            if(project.Phase==0)
            {
                Piece(r,0,1,0,"Wait with Grandpa",Glyph.Duo);
                return;
            }
            if(project.Phase==1)
            {
                for(int i=0;i<2;i++)
                {
                    Rect tile=Tile(r,i,3);
                    ObjectTap(tile,i);
                    for(int j=0;j<4;j++)
                        Fill(Area(tile,.12f+.19f*j,i==0?.49f-j*.105f:.355f,.198f,.105f),Ivory);
                    ObjectName(tile,i==0?"Steps ahead":"Clear path");
                }
                Piece(r,2,3,2,"Get adult help",Glyph.Duo);
                if(project.Feedback!=null)
                    Icon(Around(Area(r,.10f,.545f,0,0).center,h*.084f),Glyph.Pause,Sand);
            }
            else Piece(r,0,1,3,project.Assisted?"Get adult help":"Clear path",Glyph.Next,true);
        }

        void DrawAir(Rect r)
        {
            float h=r.height;
            if(project.Phase==0)
            {
                var model=Tile(r,0,2);
                ObjectTap(model,0);
                int sheets=project.SmokePreview?1:4;
                for(int i=0;i<sheets;i++)
                    ItemIcon(Area(model,.31f+.108f*i,.53f,0,0).center,0,h*.089f);
                if(project.SmokePreview)
                    for(int i=0;i<4;i++)
                    {
                        float t=Mathf.Repeat(Time.unscaledTime*.51f+i*.25f,1);
                        Fill(Around(Area(model,.42f+t*.27f,.46f-.36f*t,0,0).center,h*(.04f+t*.047f)),Edge,h*.05f);
                    }
                ObjectName(model,"If it burns");
                Piece(r,1,2,1,"At collection",Glyph.Bag);
            }
            else if(project.Phase==1)
            {
                ItemIcon(Area(r,.5f,.265f,0,0).center,0,h*.10f);
                for(int i=0;i<2;i++)
                {
                    var bag=Tile(r,i,2);
                    ObjectTap(bag,2+i);
                    if(i==1 && project.ForAdult)
                        Icon(Around(Area(bag,.5f,.33f,0,0).center,h*.13f),Glyph.Duo,Mint);
                    else ItemIcon(Area(bag,.5f,.33f,0,0).center,i,h*.163f);
                    ObjectName(bag,i==0?"Paper":"Bottle");
                }
            }
            else
            {
                Piece(r,0,2,4,"Hand it over",Glyph.Duo);
                Piece(r,1,2,5,"Book collection",Glyph.Phone);
            }
        }

        void DrawRest(Rect r)
        {
            float h=r.height;
            if(project.Phase==0)
            {
                if(project.ExtremeHeat)
                    DrawText(Area(r,.23f,.203f,.54f,.108f),null,"Extreme heat",.05f*h,Sand,true);
                else if(project.Booked)
                    DrawText(Area(r,.23f,.203f,.54f,.108f),null,"Waiting for pickup",.045f*h,Ivory,true);
                Piece(r,0,3,0,"In the sun",Glyph.Sun);
                Rect shade=Tile(r,1,3);
                ObjectTap(shade,1);
                Fill(Area(shade,.15f,.12f,.7f,.15f),Mint,h*.026f);
                Fill(Area(shade,.77f,.21f,.054f,.38f),Sand);
                Fill(Area(shade,.24f,.47f,.42f,.083f),Ivory);
                for(int i=0;i<2;i++) Fill(Area(shade,.27f+i*.31f,.54f,.047f,.115f),Ivory);
                ObjectName(shade,"Rest in shade");
                Piece(r,2,3,2,"Go later",Glyph.Next);
            }
            else if(project.Later)
            {
                // An illustrative time change only. The shared day cycle stays intact.
                var later=Tile(r,0,1);
                ObjectTap(later,4);
                float t=Mathf.Clamp01(project.RestTime/1.4f);
                Fill(Area(later,.21f,.13f,.58f,.456f),Pine,h*.02f);
                Icon(Around(Area(later,.30f+.4f*t,.245f+.195f*t,0,0).center,.088f*h),Glyph.Sun,Sand);
                Fill(Area(later,.21f,.55f,.58f,.035f),Mint);
                ObjectName(later,"A cooler time");
            }
            else
            {
                Rect bottle=Tile(r,0,1);
                ObjectTap(bottle,3);
                ItemIcon(Area(bottle,.5f,.35f,0,0).center,1,.184f*h);
                ObjectName(bottle,"Drink from your bottle");
            }
        }

        void DrawExchange(Rect r)
        {
            int phase=project.Phase;
            float h=r.height;
            Rect strip=Area(r,.16f,.204f,.68f,.113f);
            void Hint(string label)=>DrawText(strip,null,label,.045f*h,Mint,true);
            if(phase==0)
            {
                Hint("After the pods dry");
                for(int i=0;i<2;i++)
                {
                    Rect sample=Tile(r,i,2);
                    ObjectTap(sample,i);
                    for(int j=0;j<3;j++)
                        Fill(Area(sample,.32f+.132f*j,.29f,.083f,.21f),Sand,h*.042f);
                    if(i==0) Drop(Area(sample,.1f,.1f,.18f,.41f));
                    ObjectName(sample,i==0?"Damp seeds":"Dry seeds");
                }
            }
            else if(phase==1)
            {
                Envelope(Area(r,.454f,.21f,.092f,.10f),true);
                for(int i=0;i<2;i++)
                {
                    var label=Tile(r,i,2);
                    ObjectTap(label,i==0?2:3);
                    Envelope(Area(label,.295f,.15f,.41f,.41f),i==0);
                    ObjectName(label,i==0?"Beans · 17 Dec":"Envelope");
                }
            }
            else if(phase==2)
            {
                for(int i=0;i<3-project.Kept-project.Shared;i++)
                    Fill(Around(strip.center+Vector2.right*h*.07f*(i-1),h*.049f),Sand,h*.025f);
                for(int i=0;i<2;i++)
                {
                    var portion=Tile(r,i,2);
                    ObjectTap(portion,i);
                    Envelope(Area(portion,.34f,.12f,.32f,.34f),true);
                    for(int j=0;j<(i==0?project.Kept:project.Shared);j++)
                        Fill(Around(Area(portion,.45f+.1f*j,.57f,0,0).center,.05f*h),Sand,h*.025f);
                    ObjectName(portion,i==0?"Keep":"Share");
                }
            }
            else if(phase==3)
            {
                Hint(project.Borrowed?"Borrow a case":project.Spare?"Use a spare":"Box ready");
                var crate=Tile(r,0,2);
                ObjectTap(crate,0);
                DrawCrate(Area(crate,.22f,.08f,.56f,.52f),true,project.Fit);
                ObjectName(crate,"Box ready");
                Piece(r,1,2,1,"Borrow a case",Glyph.Basket);
            }
            else if(phase==4)
            {
                Hint(project.Assisted?"Get adult help":"Clear path");
                for(int i=0;i<3;i++)
                {
                    Rect plan=Tile(r,i,3);
                    ObjectTap(plan,i);
                    Fill(Area(plan,.08f,.48f,.84f,.065f),Sand);
                    if(i==0)
                    {
                        for(int j=0;j<3;j++) Fill(Area(plan,.17f+j*.22f,.39f-j*.12f,.22f,.12f),Ivory);
                    }
                    else
                    {
                        Envelope(Area(plan,i==1?.14f:.58f,.19f,.28f,.24f),true);
                        Icon(Around(Area(plan,i==1?.73f:.27f,.28f,0,0).center,h*.136f),Glyph.Duo,Mint);
                    }
                    ObjectName(plan,i==0?"Steps ahead":i==1?"Clear path":"Get adult help");
                }
            }
            else if(phase==5)
            {
                Hint(project.ExtremeHeat?"Extreme heat":project.Later?"A cooler time":"Rest in shade");
                Piece(r,0,2,1,"Rest in shade",Glyph.Leaf);
                Piece(r,1,2,2,"Go later",Glyph.Sun);
            }
            else
            {
                Hint(phase>=8?"A new corner grows":project.CoolVisit?"A cooler time":"Rest in shade");
                Rect table=Area(r,.137f,.335f,.726f,.384f);
                Fill(table,Ink,h*.018f);
                Fill(Area(table,.06f,.72f,.88f,.065f),Sand);
                float guest=project.ReceptionLeft?.21f:.79f;
                float stand=1-guest;
                if(project.CaseStand) Icon(Around(Area(table,stand,.49f,0,0).center,h*.169f),Glyph.Basket,Mint);
                else DrawCrate(Area(table,stand-.12f,.29f,.24f,.43f),true,project.Fit);
                if(project.GuestReady)
                    Icon(Around(Area(table,guest,.30f,0,0).center,h*.154f),Glyph.Duo,Ivory);
                Envelope(Area(table,project.Given?guest-.09f:.41f,.45f,.18f,.25f),true);
                if(phase>=8)
                {
                    Fill(Area(table,.44f,.55f,.12f,.17f),Sand,.015f*h);
                    Icon(Around(Area(table,.50f,.37f,0,0).center,.143f*h),Glyph.Leaf,Mint);
                }
                int rev=project.Revision;
                if(project.Visiting)
                {
                    Button(Area(r,.117f,.762f,.36f,.168f),930,null,"Stay",()=>FinishVisit(false,rev));
                    Button(Area(r,.523f,.762f,.36f,.168f),931,null,"Go home",()=>FinishVisit(true,rev));
                }
                else
                {
                    if(phase==6 && !project.GuestReady && !project.CanLeavePacket)
                    {
                        DrawText(Area(r,.08f,.762f,.84f,.168f),null,"Waiting for the neighbour",h*.043f,Mint,true);
                        return;
                    }
                    int slot=phase==6?(project.GuestReady?6:5):7;
                    Button(Area(r,.195f,.762f,.61f,.168f),920+slot,null,
                        phase==6?project.Prompt:phase==7?"A few days later":"Continue",
                        ()=>ProjectTap(slot,rev),true,Glyph.Next);
                }
            }
        }

        void FinishVisit(bool home,int revision)
        {
            if(!projectOpen || !project.Visiting || revision!=project.Revision || !AtProject) return;
            CloseProject();
            project.Visit(home);
            if(!home) LeaveProjectRoute();
        }

        void DrawWildlife(Rect r)
        {
            if(project.Phase==0)
            {
                Piece(r,0,2,0,"Use binoculars",Glyph.Center);
                Piece(r,1,2,1,"Picture",Glyph.Camera);
                return;
            }
            float h=r.height;
            float t=project.PictureMode?1:Mathf.Clamp01(project.WatchTime*.79f);
            var field=Area(r,.075f,.226f,.85f,.496f);
            Fill(field,Pine,h*.042f);
            for(int i=0;i<3;i++)
                Fill(Area(field,.064f,.66f+.095f*i,.87f,.019f),Edge,h*.009f);
            int side=project.OtherView?1:0;
            var bird=Area(field,.065f+.493f*side,.012f,.385f,.91f);
            var reeds=Area(field,.065f+.493f*(1-side),.012f,.385f,.91f);
            int rev=project.Revision;
            Hit(bird,922,()=>ProjectTap(2,rev));
            Hit(reeds,923,()=>ProjectTap(3,rev));
            var centre=Area(bird,.29f+t*.34f,.45f-t*.14f,0,0).center;
            float wing=h*(.042f+.039f*Mathf.Sin(t*12));
            foreach(int dir in new[]{-1,1})
            {
                var joint=centre+new Vector2(dir*h*.052f,-wing);
                Stroke(centre,joint,.019f*h,Ivory);
                Stroke(joint,joint+new Vector2(dir*h*.052f,.017f*h),.014f*h,Ivory);
            }
            for(int j=0;j<5;j++)
            {
                var stem=Area(reeds,.32f+.085f*j,.72f,0,0).center;
                var tip=stem+new Vector2((j-2)*.021f,-.115f-.036f*(j%3))*h;
                Stroke(stem,tip,.013f*h,Mint);
                Fill(Around(tip,h*.033f),Sand,h*.014f);
            }
            if(project.Guided || project.PictureMode)
            {
                ObjectName(bird,"Bird");
                ObjectName(reeds,"Plant life");
            }
            if(project.SawBird) Icon(Around(Area(bird,.83f,.23f,0,0).center,h*.087f),Glyph.Check,Sand);
            if(!project.PictureMode && !project.SawBird)
                Button(Area(r,.697f,.752f,.23f,.146f),921,null,"Picture",()=>ProjectTap(1,rev));
        }

        void DrawMoisture(Rect r)
        {
            float h=r.height;
            int count=project.Samples;
            if(project.Phase==1)
            {
                DrawTool(Around(Area(r,.424f,.284f,0,0).center,.138f*h),Tool.Can);
                DrawText(Area(r,.478f,.219f,.19f,.13f),null,"One dose",h*.041f,Mint,true);
            }
            for(int i=0;i<count;i++)
            {
                bool dry=i==project.Dry && !project.SoilDone;
                var tile=Area(r,.071f+i*.876f/count,.377f,.856f/count,.405f);
                if(!project.SoilDone) ObjectTap(tile,i);
                else Plate(tile,Ink,Edge,.023f*h);
                var soil=Area(tile,.09f,.08f,.82f,.55f);
                Fill(soil,dry?ColorOf("A27750"):ColorOf("573E2D"),.024f*h);
                for(int j=0;j<6;j++)
                {
                    var mark=Area(soil,.09f+.31f*(j%3),.19f+.39f*(j/3),.18f,.24f);
                    if(dry)
                    {
                        Stroke(mark.min,mark.center,.007f*h,Ink);
                        Stroke(mark.center,new Vector2(mark.x,mark.yMax),.007f*h,Ink);
                    }
                    else Fill(Around(mark.center,h*.026f),Mint,.013f*h);
                }
                if(project.Overflow==i) Fill(Area(soil,.04f,.5f,.92f,.44f),ColorOf("75DDEB"),h*.024f);
                ObjectName(tile,dry?"Dry soil":"Damp soil");
                if(project.Guided && dry && project.Phase==1)
                    Icon(Around(new Vector2(tile.center.x,tile.y),.083f*h),Glyph.Leaf,Sand);
            }
            if(project.SoilDone) Button(Area(r,.31f,.8f,.38f,.146f),914,null,"Continue",CloseProject,true);
        }

        float focusUntil;
        bool BankPixel(Rect r,out Vector2 pixel)
        {
            pixel=default;
            if(!riverBird || !reedBed) return false;
            var q=view.WorldToScreenPoint(project.SawBird?reedBed.position+Vector3.up*.97f:riverBird.position);
            pixel=new Vector2(q.x,Screen.height-q.y);
            return q.z>0 && Area(r,.155f,.246f,.69f,.451f).Contains(pixel);
        }

        void DrawBankTarget(Rect r)
        {
            int rev=project.Revision;
            void Select(int slot)
            {
                if(busy || mode!=ScreenMode.Play || projectOpen || !AtProject ||
                   rev!=project.Revision || !project.LiveObservation) return;
                if(slot!=1 && !BankPixel(r,out _)) return;
                project.Act(slot,rev);
                if(slot==1) OpenProject();
                ClearProjectInput();
            }
            Button(Area(r,.61f,.811f,.363f,.166f),949,null,"Picture",()=>Select(1),false,Glyph.Camera);
            if(!BankPixel(r,out var at))
            {
                Vector3 local=view.transform.InverseTransformPoint(new Vector3(-22,1,.42f));
                Icon(Around(Area(r,local.x<0?.07f:.93f,.46f,0,0).center,.118f*r.height),
                    local.x<0?Glyph.Back:Glyph.Next,Sand);
                return;
            }
            float d=.157f*r.height;
            bool plant=project.SawBird;
            bool ready=plant || project.WatchTime>=.65f;
            // Hollow sight leaves the moving subject unobstructed.
            var sight=Around(at,d);
            foreach(int side in new[]{-1,1})
            {
                Vector2 corner=at+new Vector2(side*.5f,-.5f)*d;
                Stroke(corner,corner-Vector2.right*side*d*.24f,.009f*r.height,ready?Sand:Mint);
                Stroke(corner,corner+Vector2.up*d*.24f,.009f*r.height,ready?Sand:Mint);
            }
            Hit(sight,954,()=>{ if(ready) Select(plant?3:2); });
        }

        static readonly string[] SoilState = { "Ready to dig", "Open hole", "Seed planted", "Needs water",
            "Watered", "Seedling", "Ready to pick" };
        static readonly string[] SoilKeys = { "bare","hole","sown","covered","wet","shoot","ripe" };
        static Vector3 Site(int i) => i==3 ? Tap : Beds[i];
        void FocusSite(int i)
        {
            gardenFocus.Select(i);
            focusUntil=Time.unscaledTime+7;
            Vector3 v=Site(i)-hero.position;
            if(v.sqrMagnitude>.01f) desiredYaw=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
            desiredPitch=first?Mathf.Clamp(58f/Mathf.Max(1,v.magnitude),10,51):18;
        }
        void Locate(int i) { marketTrip=false; Resume(); FocusSite(i); }

        void DrawGarden(Rect r)
        {
            if(demonstration!=null) { DrawLesson(r); return; }
            if(marketTrip && !busy) { DrawTrip(r); return; }
            if(OnProjectRoute && !busy) { DrawProjectRoute(r); return; }
            if(timeLapse)
            {
                if(cutFade>0) Fill(Full,new Color(.045f,.088f,.107f,cutFade));
                var labelBox=Area(r,.395f,.81f,.21f,.106f);
                Plate(labelBox,Panel,Edge,r.height*.052f);
                Icon(Area(labelBox,.07f,.19f,.24f,.62f),night>.55f?Glyph.Leaf:Glyph.Sun,Sand);
                DrawText(Area(labelBox,.31f,.04f,.59f,.92f),null,"@Day="+day,r.height*.058f,Ivory,true);
                return;
            }
            float h=r.height, d=Mathf.Min(h*.138f,r.width*.114f);
            Rect menu=new(r.x,r.y,d,d);
            Rect camera=new(r.xMax-d,r.y,d,d);
            Rect radar=new(r.x+d*1.11f,r.y,d*1.35f,d);
            Rect bag=new(r.xMax-d*2.12f,r.y,d,d);
            bool atMarket=!duel && !carrying && AtStand && !busy;

            Rect objective=Area(r,.296f,0,.408f,.138f);
            Plate(objective,Panel,Edge,.036f*h);
            if(atMarket)
            {
                MarketText(Area(objective,.04f,.03f,.92f,.38f),3,"03   /   FRUIT MARKET",.036f*h,Mint);
                MarketText(Area(objective,.04f,.4f,.92f,.52f),GardenComplete?2:21,
                    GardenComplete?"Pack your lunch":"Harvest first",.048f*h,Ivory);
            }
            else
            {
                var goal=GardenGoal();
                DrawText(Area(objective,.04f,.055f,.92f,.365f),null,
                    duel?"@Player="+(player+1)+"|@Misses="+mistakes+"|"+(Mathf.FloorToInt(Time.time)-timerStart)+"s":
                    "@Day="+day+"|"+(chosen==3?"Tap":"@Bed="+Numbers[chosen]),
                    h*.038f,Mint,true);
                DrawText(Area(objective,.032f,.396f,.936f,.49f),goal.key,goal.title,h*.051f,Ivory);
                if(chosen<Beds.Length)
                {
                    // Soil, planting, covering, watering and two mornings.
                    // A harvested plot returns to empty for the next crop.
                    for(int step=0;step<6;step++)
                    {
                        var mark=Area(objective,.104f+step*.134f,.91f,.122f,.035f);
                        Fill(mark,step<beds[chosen]?Mint:step==beds[chosen]?Sand:Edge,.003f*h);
                    }
                }
            }
            // Camera and arm animation own the frame during work. The belt has
            // no active inputs until the action completes.
            if(busy) return;
            RoundButton(menu,1,Glyph.Menu,Pause);
            RoundButton(camera,2,Glyph.Camera,ToggleCamera);
            RoundButton(bag,3,Glyph.Bag,OpenInventory);
            DrawRadar(radar);
            Hit(radar,4,OpenPlan);
            if(!atMarket) Hit(objective,5,SelectNextTarget);
            if(BasketWithinReach())
                Button(Area(r,0,.177f,.25f,.125f),6,carrying?"basket_put":"basket_pick",
                    carrying?"Put down":"Pick up",MoveBasket,false,Glyph.Basket);
            if(!atMarket && !duel && !carrying && !BasketWithinReach() && finishedStages==2)
                MarketButton(Area(r,0,.177f,.235f,.113f),25,3,"03   Fruit market",GuideMarket,false);
            if(!duel && !atMarket && !carrying && story.Complete)
                Button(Area(r,.765f,.177f,.235f,.125f),7,null,"Watch",WatchBed,false,Glyph.Play);
            if(!atMarket) DrawDestination(r);
            if(!duel && !carrying && story.ReadyForNextLevel && !atMarket)
                ProjectEntry(r);

            float gap=.011f*h;
            float belt=Mathf.Lerp(.193f,.152f,first?1:Mathf.InverseLerp(2.12f,.72f,cameraReach));
            float width=Mathf.Min(h*.202f,r.width*.131f);
            float total=4*width+3*gap;
            for (int i=0;i<4;i++)
            {
                Tool item=(Tool)i;
                Rect tile=new(r.center.x-total*.5f+i*(width+gap),r.yMax-belt*h,width,belt*h);
                bool active=tool==item;
                bool pressed=Hit(tile,10+i,()=>ChangeEquipment(item));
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
            bool grow=beds[0] is 4 or 5 || beds[1] is 4 or 5 || beds[2] is 4 or 5;
            bool close=Vector3.Distance(Site(chosen),hero.position)<=2.05f;
            Rect action=Area(r,.795f,.822f,.205f,.16f);
            bool moist=chosen<beds.Length && beds[chosen] is 4 or 5;
            // Keep a real choice when the can is equipped. Trying more water
            // gives a reason without spending water or advancing the plant.
            bool canTryAgain=!duel && close && moist && tool==Tool.Can;
            if(atMarket)
            {
                if(GardenComplete) MarketButton(action,25,2,"Pack lunch",OpenLunch,true);
                else Button(action,21,"level_map","Find bed",OpenPlan,false,Glyph.Map);
            }
            else if(canTryAgain)
                Button(action,20,"action_water","Water",Interact,false);
            else if(close && !moist)
            {
                var act=CurrentAction();
                Button(action,20,act.key,act.title,Interact,true);
            }
            else if(!grow) Button(action,21,"level_map","Find",OpenPlan,false,Glyph.Map);
            if(grow && !atMarket)
                Button(close && (!moist || canTryAgain) ? Shift(action,-.175f*h) : action,22,
                    "next_day","Next day",AdvanceDay,true,Glyph.Sun);

            if(visibleHint!=message)
            {
                visibleHint=message;
                hintUntil=Time.unscaledTime+4.5f;
            }
            if(atMarket && GardenComplete) LunchPreviewButton(r);
            else if(!atMarket && Time.unscaledTime<hintUntil)
            {
                Rect hint=Area(r,.257f,first?.173f:.67f,.486f,.096f);
                Fill(hint,Panel,h*.035f);
                Rect words=Area(hint,.03f,0,.94f,1);
                if(canTryAgain && message=="wait") DrawText(words,null,"Moist soil",.039f*h,Mint);
                else DrawText(words,message,EnglishHint(message),.039f*h,Ivory);
            }
            DrawStick();
        }

        // Proximity chooses the interaction, never the world marker.
        int GardenTarget=>gardenFocus.Destination(beds,water,tool==Tool.Can);
        bool AtGardenPin=>OnProjectRoute?AtProject:Flat(hero.position,Site(GardenTarget))<1.32f &&
            (GardenTarget!=3 || hero.position.z>Tap.z+.385f);
        Vector3 GardenPin=>OnProjectRoute?(project.Number==4?
            StreetDetails.RepairBase+new Vector3(-.08f,.56f,.42f):ProjectPoint+Vector3.up*1.12f):Site(GardenTarget)+Vector3.up*(GardenTarget==3?1.85f:beds[GardenTarget]==6?1.25f:.82f);

        void DrawDestination(Rect r)
        {
            if(AtGardenPin) return;
            int site=GardenTarget;
            Vector3 world=GardenPin+Vector3.up*.59f;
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

        // North is +Z in both the radar and the overhead scene.
        void DrawRadar(Rect box)
        {
            Plate(box,Panel,Edge,box.height*.15f);
            var plot=Inset(box,box.height*.08f);
            float xRange=18.1f;
            float zRange=19.5f;
            Vector2 Project(Vector3 v) => new(plot.center.x+(v.x+4.72f)*plot.width/(2*xRange),
                plot.center.y-v.z*plot.height/(2*zRange));
            float unit=box.height;
            float mx=plot.width/(2*xRange), mz=plot.height/(2*zRange);
            void Mark(float x,float z,float w,float h,Color c)
            {
                Vector2 p=Project(new Vector3(x,0,z));
                Rect patch=new(p.x-w*mx*.5f,p.y-h*mz*.5f,w*mx,h*mz);
                if(patch.Overlaps(plot)) Fill(Rect.MinMaxRect(Mathf.Max(plot.x,patch.x),Mathf.Max(plot.y,patch.y),
                    Mathf.Min(plot.xMax,patch.xMax),Mathf.Min(plot.yMax,patch.yMax)),c,unit*.012f);
            }
            Mark(-21.7f,0,2.6f,39,new Color(.24f,.68f,.81f,.9f));
            Mark(-18.88f,0,2.6f,39,new Color(.8f,.75f,.59f,.85f));
            Mark(-11.675f,0,1.41f,37.8f,new Color(.8f,.75f,.59f,.85f));
            Mark(0,0,2*StreetDetails.EdgeX,2*StreetDetails.EdgeZ,new Color(.93f,.74f,.47f,.15f));
            Mark(StreetDetails.Nursery.x,StreetDetails.Nursery.z,3.34f,3.51f,new Color(.39f,.77f,.70f,.88f));
            Mark(0,-10.5f,2.25f,9.1f,new Color(1,.82f,.57f,.48f));
            Mark(StreetDetails.Stand.x,StreetDetails.Stand.z,2.95f,1.6f,new Color(1,.59f,.25f,.9f));
            for(int s=-1;s<=1;s+=2)
            {
                Mark(6.55f*s,-1,1.16f,7.4f,new Color(.19f,.52f,.32f,.92f));
                Mark(StreetDetails.StreetX*s-(s<0?StreetDetails.WestShift:0),0,StreetDetails.RoadWidth,zRange*2,new Color(.42f,.49f,.50f,.48f));
                Mark(s<0?-StreetDetails.HomeX:StreetDetails.VillaX,StreetDetails.VillaZ,s<0?8.48f:6,s<0?6.17f:4.36f,new Color(.95f,.78f,.54f,.41f));
            }
            Mark(-14.98f,PatioRoute.CrossZ,5.20f,2.48f,Ivory);
            for(int i=0;i<4;i++)
            {
                Vector3 p=Site(i);
                float mark=unit*.113f;
                Color tint=i==GardenTarget?Sand:i==3?ColorOf("75DDEB"):Mint;
                if(i<3) Mark(p.x,p.z,1.67f,1.22f,tint);
                else Fill(Around(Project(p),mark),tint,mark*.5f);
            }
            foreach(var person in neighbours)
                if(plot.Contains(Project(person.position))) Fill(Around(Project(person.position),unit*.05f),Ivory,unit*.025f);
            if(GardenRouting && routeVisible)
            {
                for(int i=1;i<course.Count;i++)
                {
                    var a=Project(course[i-1]);
                    var b=Project(course[i]);
                    Stroke(a,b,unit*.041f,Ink);
                    Stroke(a,b,unit*.022f,Sand);
                }
            }
            if(!duel)
            {
                var pin=Around(Project(OnProjectRoute?ProjectPoint:marketTrip?StreetDetails.Stand:Site(GardenTarget)),unit*.158f);
                Plate(pin,Sand,Ink,pin.width*.5f);
                DrawText(pin,null,"X",unit*.134f,Ink,true);
            }
            Vector2 me=Project(hero.position);
            if(!plot.Contains(me))
            {
                me.x=Mathf.Clamp(me.x,plot.x,plot.xMax);
                me.y=Mathf.Clamp(me.y,plot.y,plot.yMax);
            }
            DrawHeading(me,unit*.104f);
        }
    }
}
