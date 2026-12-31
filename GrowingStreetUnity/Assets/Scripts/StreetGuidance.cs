using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Zero is the legacy value. Only a new save starts at Move.
        int Guide=>onMission?story.guide:0;
        bool Introducing=>Guide>=8 && Guide<=10;
        static readonly string[] FamilyNames={"Omar","Grandma","Grandpa"};
        static readonly string[] GuideNames={"","Swipe to move","Open the bag","Hand","Find the door","Check the map","Follow the path","Go downstairs"};
        readonly System.Collections.Generic.List<Vector3> course=new(192);
        readonly StreetMesh pathShape=new();
        Mesh pathMesh;
        Transform trail;
        Material trailOpaque,trailInk;
        bool dayTrail;
        // A single depth-tested draw for both the feather and the centre.
        // Step along route distance, so short path segments never bunch the arrows.
        void DrawDayRoute()
        {
            float ahead=.44f;
            float distance=0;
            for(int j=1;j<course.Count;j++)
            {
                Vector3 a=course[j-1],b=course[j];
                float length=Flat(a,b);
                if(length<.005f) continue;
                var forward=new Vector3(b.x-a.x,0,b.z-a.z)/length;
                var across=Vector3.Cross(Vector3.up,forward);
                while(ahead<length)
                {
                    Vector3 centre=a+forward*ahead;
                    bool stair=Bedroom.OnFlight(centre);
                    float span=stair?.084f:.143f;
                    if(stair)
                    {
                        float tread=Bedroom.HalfRun*2/Bedroom.Treads;
                        float u=(centre.x-Bedroom.Origin.x+Bedroom.HalfRun)/tread;
                        centre.x+=(Mathf.Floor(u)+.5f-u)*tread;
                    }
                    var pos=PavedPoint(centre);
                    float opacity=Ease(distance+ahead,.24f,1.17f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        var end=pos+forward*span*.48f;
                        var tail=pos+span*(across*side-forward*.41f);
                        var edge=Vector3.Cross(Vector3.up,(end-tail).normalized)*span;
                        void Band(float halfWidth,Color tint)
                        {
                            tint.a*=opacity;
                            Vector3 offset=edge*halfWidth;
                            pathShape.Panel(tail-offset,end-offset,end+offset,tail+offset,tint);
                        }
                        Band(.24f,new Color(.08f,.29f,.27f,.54f));
                        Band(.145f,new Color(1,.91f,.60f,.94f));
                    }
                    ahead+=stair?.39f:.74f;
                }
                ahead-=length;
                distance+=length;
            }
            pathShape.WriteTo(pathMesh);
        }
        int courseCell=-2;
        Vector3 pathStart;
        bool courseDirty=true;
        bool routeVisible=true;

        void ForwardGuide()
        {
            if(Guide<1 || Guide>=11) return;
            string previous=JsonUtility.ToJson(story);
            story.guide++;
            touchButtons.Clear();
            PersistStory(previous);
            if(Guide==5) { storyCamera=false; ResetBoom(); }
            if(Guide==11)
            {
                storyCamera=false;
                ResetBoom();
                RouteToGoal(true);
            }
        }

        void TogglePath()
        {
            routeVisible=!routeVisible;
            PlayerPrefs.SetInt("street.gps",routeVisible?1:0);
            PlayerPrefs.Save();
        }

        int framedGuide=-1;
        Vector3 introductionOffset;
        bool GuideUpdate()
        {
            if(Guide==3 && mode==ScreenMode.Play) ForwardGuide();
            if(Guide==2)
                Shot(Bedroom.Letter+new Vector3(.076f,.48f,-.39f),Bedroom.Letter,42);
            if(Guide==4)
                Shot(Bedroom.Origin+new Vector3(-.30f,1.39f,-.78f),
                    Bedroom.Origin+new Vector3(0,1.49f,1.84f),65);
            if(Introducing)
            {
                var person=neighbours[Guide-8];
                Vector3 aim=person.position+Vector3.up*.88f;
                if(framedGuide!=Guide)
                {
                    // Prefer the face-on view. Try the other front angles once
                    // when a railing, tree or another walker would crop the shot.
                    float best=0;
                    for(int i=0;i<5;i++)
                    {
                        float yawOffset=((i+1)/2)*(i%2==0?1:-1)*29;
                        Vector3 offset=Quaternion.Euler(0,yawOffset,0)*person.forward*2.68f+Vector3.up*.39f;
                        float length=offset.magnitude;
                        if(Physics.SphereCast(aim,.19f,offset.normalized,out var hit,length,1,
                            QueryTriggerInteraction.Ignore)) length=Mathf.Max(.73f,hit.distance-.19f);
                        if(length<=best) continue;
                        best=length;
                        introductionOffset=offset.normalized*length;
                        if(length>2.54f) break;
                    }
                    framedGuide=Guide;
                }
                Shot(aim+introductionOffset,aim,53);
                return true;
            }
            if(Guide is >=2 and <=6) { velocity=travel=Vector3.zero; turnRate=0; return true; }
            return false;
        }

        // Name plate and pointer share the actual projected anchor, never the
        // centre of the viewport. Suppress labels for off-camera objects.
        void Identify(Rect r,Vector3 point,string name)
        {
            if(!ProjectBadge(r,point,out var badge,out var from,out var to)) return;
            float h=r.height;
            Callout(from,to,h);
            Plate(badge,Panel,Sand,.016f*h);
            DrawText(Inset(badge,.005f*h),null,name,.043f*h,Ivory,true);
        }

        bool ProjectBadge(Rect r,Vector3 point,out Rect badge,out Vector2 from,out Vector2 to)
        {
            badge=default;
            from=to=default;
            var q=view.WorldToScreenPoint(point);
            Vector2 at=new(q.x,Screen.height-q.y);
            if(q.z<=0 || !r.Contains(at)) return false;
            float h=r.height;
            // Keep the caption to the side of the projected model. The arrow
            // stops short of the contact point and never passes through the text.
            float side=at.x<r.center.x?1:-1;
            float gap=(Introducing?.254f:.158f)*h;
            float width=(Introducing?.292f:.33f)*h;
            float line=at.y<r.y+.362f*h?.137f:-.142f;
            float y=Mathf.Clamp(at.y+line*h,r.y+.231f*h,r.yMax-.246f*h);
            float x=Mathf.Clamp(at.x+side*(gap+width*.5f),r.x+width*.5f,r.xMax-width*.5f);
            badge=new Rect(x-width*.5f,y-.042f*h,width,.084f*h);
            from=new(x-side*(width*.5f+.008f*h),y);
            to=at+(from-at).normalized*(Introducing?.088f:.008f)*h;
            return true;
        }

        static void Stroke(Vector2 a,Vector2 b,float width,Color color)
        {
            var delta=b-a;
            if(delta.sqrMagnitude<.01f) return;
            var matrix=Hud.matrix;
            Hud.Rotate(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,a);
            Fill(new Rect(a.x-width*.5f,a.y-width*.5f,delta.magnitude+width,width),color,width*.5f);
            Hud.matrix=matrix;
        }

        static void Callout(Vector2 from,Vector2 to,float h)
        {
            Vector2 v=(to-from).normalized;
            Vector2 wing=new(-v.y,v.x);
            float head=Mathf.Min(.028f*h,Vector2.Distance(to,from)*.35f);
            for(int k=0;k<2;k++)
            {
                float weight=Mathf.Max(1.75f,(k==0?.0115f:.006f)*h);
                var color=k==0?Ink:Sand;
                Stroke(from,to,weight,color);
                Stroke(to,to+(-v+wing*.76f)*head,weight,color);
                Stroke(to,to+(-v-wing*.76f)*head,weight,color);
            }
        }

        void Pointer(Vector2 at,float h,float sign=-1)
        {
            var shift=Vector2.up*(sign*h);
            Callout(at+shift*(.104f+.007f*Mathf.Sin(Time.unscaledTime*4)),at+shift*.012f,h);
        }

        static Rect GuideBag(Rect r)=>new(r.xMax-.2352f*r.height,r.y,r.height*.112f,r.height*.112f);

        void DrawGuide(Rect r)
        {
            int stage=Guide;
            float h=r.height;
            var badge=Area(r,.32f,.022f,.36f,.107f);
            if(Introducing)
            {
                if(!OverlayVisible) Identify(r,residents[stage-8].Head.position+Vector3.up*.045f,FamilyNames[stage-8]);
            }
            else if(!OverlayVisible)
            {
                Plate(badge,Panel,Edge,h*.024f);
                DrawText(badge,null,GuideNames[stage],h*.055f,Ivory,true);
            }
            if(stage==1)
            {
                var letter=Area(r,.27f,.815f,.51f,.141f);
                if(!OverlayVisible) Plate(letter,Panel,Edge,h*.025f);
                Envelope(Area(letter,arabic?.835f:.03f,.22f,.133f,.56f),false);
                if(!OverlayVisible) DrawText(Area(letter,arabic?.02f:.18f,.02f,.80f,.96f),null,
                    "Who will get this envelope?",h*.044f,Ivory,true);
                var centre=Area(r,.20f,.68f,0,0).center;
                if(moveFinger<0)
                {
                    Fill(Around(centre,h*.26f),Panel,h*.13f);
                    Fill(Around(centre+Vector2.up*(.067f*h*Mathf.Cos(Time.unscaledTime*3)),.092f*h),Mint,h*.05f);
                }
                DrawStick();
            }
            if(stage==2)
            {
                Rect bag=GuideBag(r);
                if(!OverlayVisible) RoundButton(bag,3,Glyph.Bag,OpenInventory);
                if(!OverlayVisible) Pointer(new(bag.center.x,bag.yMax),h,1);
            }

            if(!OverlayVisible && stage==4 && destination && destination.gameObject.activeSelf) Identify(r,destination.position+Vector3.up*.12f,"Door");
            if(stage>=4 && !OverlayVisible)
                Button(Area(r,.73f,.805f,.24f,.148f),883,null,"Next",ForwardGuide,true,Glyph.Next);
        }

        // The radar and the world ribbon use the same survey and landing points.
        // Straighten only through visible cells of the expanded collision survey.
        void TraceCourse(bool previewStory=false)
        {
            course.Clear();
            courseCell=startCell;
            pathStart=hero.position;
            courseDirty=false;
            if(houseCount!=0)
            {
                course.Add(pathStart);
                for(int i=0;i<houseCount;i++) course.Add(housePath[i]);
                return;
            }
            if(startCell<0) return;
            int firstTurn=route.FirstTurn(startCell,pathStart.x,pathStart.z);
            if(Flat(pathStart,RoutePoint(startCell))<.46f) course.Add(pathStart);
            else firstTurn=startCell;
            for(int n=firstTurn;n>=0;)
            {
                course.Add(RoutePoint(n));
                int next=route.Straight(n);
                if(next==n) break;
                n=next;
            }
            // Continue the outdoor return through the ground-floor survey,
            // up the flight and through the brothers' door on the upper deck.
            if(!onMission && !previewStory) return;
            if(Step==TaskId.Sleep && course.Count>0 && Flat(course[course.Count-1],hallExit)<.28f)
            {
                for(int i=HouseLinks.Length-1;i>=0;i--) course.Add(HouseLinks[i]);
                course.Add(Bedroom.Upstairs+new Vector3(-1.98f,0,-.38f));
                course.Add(Bedroom.Bedside);
                return;
            }
            // Stop at the interaction side of a solid target, never inside it.
            if(course.Count!=0 && Flat(course[course.Count-1],Goal)<.21f && Step!=TaskId.Sleep)
                course.Add(Goal);
        }

        static Vector3 PavedPoint(Vector3 at)
        {
            float floor=at.y>Bedroom.Rise*.6f?Bedroom.Upstairs.y:.032f;
            if(at.x< -10.61f) floor=at.x<=PatioRoute.FarCurb?.098f:
                at.x<PatioRoute.NearCurb?.052f:at.x< -10.97f?.075f:.056f;
            if(Bedroom.OnFlight(at))
                floor=Bedroom.Origin.y+Stride.StairSupport(at.x-Bedroom.Origin.x,
                    0,1,Bedroom.HalfRun*2,Bedroom.Rise,Bedroom.Treads);
            at.y=floor+.026f;
            return at;
        }

        int gardenRouteId=-1;
        bool GardenRouting=>!onMission && !inLobby && !duel &&
            (mode==ScreenMode.Play || mode==ScreenMode.GardenMap);

        void UpdateGardenCourse()
        {
            int id=OnProjectRoute?5+project.Stop:marketTrip?4:GardenTarget;
            if(id!=gardenRouteId || Time.time>=surveyAt)
            {
                // Aim at the walkable edge, never at the centre of a collider.
                Vector3 approach=OnProjectRoute?ProjectPoint:id==4?StreetDetails.Stand+Vector3.forward*1.25f:
                    id==3?Tap+Vector3.forward*.89f:Beds[id]+Vector3.forward*1.15f;
                houseCount=0;
                Survey(route,null);
                courseDirty|=route.Plan(approach.x,approach.z) || id!=gardenRouteId;
                gardenRouteId=id;
                surveyAt=Time.time+.35f;
            }
            startCell=route.Start(hero.position.x,hero.position.z);
        }

        void GroundRoute(bool visible)
        {
            bool garden=GardenRouting;
            if(garden) UpdateGardenCourse();
            bool draw=visible && (garden ? routeVisible : onMission && !AtGoal &&
                (routeVisible || Guide==6) && (Guide==0 || Guide>=6) && !Introducing);
            if(!draw)
            {
                if(trail && trail.gameObject.activeSelf) trail.gameObject.SetActive(false);
                if((garden || onMission) && (courseDirty || courseCell!=startCell ||
                    (pathStart-hero.position).sqrMagnitude>.0289f)) TraceCourse();
                return;
            }
            if(!pathMesh)
            {
                pathMesh=new Mesh { name="Ground directions" };
                pathMesh.MarkDynamic();
                trail=StreetMesh.Place(transform,pathMesh,Vector3.zero);
                var renderer=trail.GetComponent<Renderer>();
                trailOpaque=renderer.sharedMaterial;
                trailInk=new Material(Resources.Load<Shader>("Maadi/Wayfinding"));
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            bool day=onMission && story.drainLesson && Step<=TaskId.Visit;
            if(day!=dayTrail)
            {
                dayTrail=day;
                trail.GetComponent<Renderer>().sharedMaterial=dayTrail?trailInk:trailOpaque;
                courseDirty=true;
            }
            if(trail.gameObject.activeSelf && !courseDirty && courseCell==startCell &&
                (pathStart-hero.position).sqrMagnitude<.0289f) return;
            trail.gameObject.SetActive(true);
            TraceCourse();
            pathShape.Clear();
            if(dayTrail) { DrawDayRoute(); return; }
            float remaining=.64f;
            Color32 outer=ColorOf("153F40"), inner=ColorOf("FFCA54"), sign=ColorOf("FFF4CB");
            for(int i=1;i<course.Count;i++)
            {
                var a=course[i-1];
                var b=course[i];
                float length=Flat(a,b);
                if(length<.005f) continue;
                var dir=new Vector3(b.x-a.x,0,b.z-a.z)/length;
                var right=Vector3.Cross(Vector3.up,dir);
                bool stairs=Bedroom.OnFlight((a+b)*.5f) || Bedroom.OnFlight(a) || Bedroom.OnFlight(b);
                int pieces=stairs?Mathf.CeilToInt(length/.035f):Mathf.Min(a.x,b.x)<-10.6f?Mathf.CeilToInt(length/.11f):1;
                Vector3 start=PavedPoint(a);
                for(int j=1;j<=pieces;j++)
                {
                    var end=PavedPoint(Vector3.Lerp(a,b,j/(float)pieces));
                    var across=right*(stairs?.029f:.039f);
                    // Split exactly at risers. The ribbon runs along both treads and risers.
                    if(Mathf.Abs(start.y-end.y)>.10f)
                    {
                        var corner=(start+end)*.5f;
                        float step=2*Bedroom.HalfRun/Bedroom.Treads;
                        float x=corner.x-Bedroom.Origin.x+Bedroom.HalfRun;
                        corner.x+=Mathf.Round(x/step)*step-x+(end.y>start.y?-.008f:.008f)*dir.x;
                        var lower=new Vector3(corner.x,start.y,corner.z);
                        var upper=new Vector3(corner.x,end.y,corner.z);
                        pathShape.Panel(start-across,lower-across,lower+across,start+across,inner);
                        pathShape.Panel(lower-across,upper-across,upper+across,lower+across,inner);
                        pathShape.Panel(upper-across,lower-across,lower+across,upper+across,inner);
                        start=upper;
                    }
                    if(!stairs) pathShape.Panel(start-across,end-across,end+across,start+across,outer);
                    var side=right*(stairs?.025f:.026f);
                    var lift=Vector3.up*.004f;
                    pathShape.Panel(start-side+lift,end-side+lift,end+side+lift,start+side+lift,inner);
                    start=end;
                }
                while(remaining<length)
                {
                    // Small open chevrons, lifted just above the line. Snap a
                    // stair cue to the tread centre so neither wing floats.
                    float m=stairs?.055f:.082f;
                    var mid=a+dir*remaining;
                    if(stairs && Bedroom.OnFlight(mid))
                    {
                        float step=Bedroom.HalfRun*2/Bedroom.Treads;
                        float x=mid.x-Bedroom.Origin.x+Bedroom.HalfRun;
                        mid.x+=(Mathf.Floor(x/step)+.5f)*step-x;
                    }
                    var p=PavedPoint(mid)+Vector3.up*.011f;
                    for(int k=-1;k<=1;k+=2)
                    {
                        var tail=p+right*(k*m)-dir*(m*.54f);
                        var tip=p+dir*(m*.55f);
                        var edge=Vector3.Cross(Vector3.up,(tip-tail).normalized)*.014f;
                        pathShape.Panel(tail-edge,tip-edge,tip+edge,tail+edge,sign);
                    }
                    remaining+=stairs?.72f:1.31f;
                }
                remaining-=length;
            }
            pathShape.WriteTo(pathMesh);
        }
    }
}
