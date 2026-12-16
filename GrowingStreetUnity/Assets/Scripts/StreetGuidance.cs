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
        static readonly string[] GuideNames={"","Move","Backpack","Hand","Destination","Map","Follow the path","Go downstairs"};
        readonly System.Collections.Generic.List<Vector3> course=new(192);
        readonly StreetMesh pathShape=new();
        Mesh pathMesh;
        Transform trail;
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
            PlayerPrefs.Save();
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
            if(Guide==4)
                Shot(Bedroom.Origin+new Vector3(-.61f,1.23f,-.36f),
                    Bedroom.Origin+new Vector3(0,1.2f,1.918f),61);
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
            var q=view.WorldToScreenPoint(point);
            Vector2 at=new(q.x,Screen.height-q.y);
            if(q.z<=0 || !r.Contains(at)) return;
            float h=r.height;
            // Keep the caption to the side of the projected model. The arrow
            // stops short of the contact point and never passes through the text.
            float side=at.x<r.center.x?1:-1;
            float gap=(Introducing?.23f:.14f)*h;
            float width=(Introducing?.292f:.33f)*h;
            float y=Mathf.Clamp(at.y-.14f*h,r.y+.22f*h,r.yMax-.258f*h);
            float x=Mathf.Clamp(at.x+side*(gap+width*.5f),r.x+width*.5f,r.xMax-width*.5f);
            var badge=new Rect(x-width*.5f,y-.042f*h,width,.084f*h);
            Vector2 from=new(x-side*(width*.5f+.008f*h),y);
            Vector2 to=at+(from-at).normalized*(Introducing?.091f:.014f)*h;
            Callout(from,to,h);
            Plate(badge,Panel,Sand,.016f*h);
            DrawText(Inset(badge,.005f*h),null,name,.043f*h,Ivory,true);
        }

        static void Stroke(Vector2 a,Vector2 b,float width,Color color)
        {
            var delta=b-a;
            if(delta.sqrMagnitude<.01f) return;
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,a);
            Fill(new Rect(a.x-width*.5f,a.y-width*.5f,delta.magnitude+width,width),color,width*.5f);
            GUI.matrix=matrix;
        }

        static void Callout(Vector2 from,Vector2 to,float h)
        {
            Vector2 v=(to-from).normalized;
            Vector2 wing=new(-v.y,v.x);
            float head=Mathf.Min(.028f*h,Vector2.Distance(to,from)*.35f);
            for(int k=0;k<2;k++)
            {
                float weight=(k==0?.015f:.009f)*h;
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

        void DrawGuide(Rect r)
        {
            int stage=Guide;
            float h=r.height;
            var badge=Area(r,.32f,.022f,.36f,.107f);
            if(Introducing)
            {
                Identify(r,residents[stage-8].Head.position+Vector3.up*.045f,FamilyNames[stage-8]);
            }
            else
            {
                Plate(badge,Panel,Edge,h*.024f);
                DrawText(badge,null,GuideNames[stage],h*.055f,Ivory,true);
            }
            if(stage==1)
            {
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
                Rect bag=new(r.xMax-.2688f*h,r.y,h*.128f,h*.128f);
                RoundButton(bag,3,Glyph.Bag,OpenInventory);
                Pointer(new(bag.center.x,bag.yMax),h,1);
            }

            if(stage==4 && destination && destination.gameObject.activeSelf) Identify(r,destination.position+Vector3.up*.20f,"Door");
            if(stage>=4)
                Button(Area(r,.73f,.805f,.24f,.148f),883,null,"Next",ForwardGuide,true,Glyph.Play);
        }

        // The radar and the world ribbon use the same survey and landing points.
        // Collapse only collinear cells. Never round through a blocked corner.
        void TraceCourse()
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
            if(Flat(pathStart,RoutePoint(startCell))<.46f) course.Add(pathStart);
            int lastDir=0;
            for(int n=startCell;n>=0;)
            {
                int next=route.Next(n);
                if(n==startCell || n==next || next-n!=lastDir) course.Add(RoutePoint(n));
                if(next==n) break;
                lastDir=next-n;
                n=next;
            }
            // Continue the outdoor return through the ground-floor survey,
            // up the flight and through the brothers' door on the upper deck.
            if(Step==TaskId.Sleep && course.Count>0 && Flat(course[course.Count-1],hallExit)<.28f)
            {
                for(int i=HouseLinks.Length-1;i>=0;i--) course.Add(HouseLinks[i]);
                course.Add(Bedroom.Upstairs+new Vector3(-1.76f,0,-.38f));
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

        void GroundRoute(bool visible)
        {
            bool draw=visible && onMission && !AtGoal && (routeVisible || Guide==6) &&
                (Guide==0 || Guide>=6) && !Introducing;
            if(!draw)
            {
                if(trail && trail.gameObject.activeSelf) trail.gameObject.SetActive(false);
                if(onMission && courseDirty) TraceCourse();
                return;
            }
            if(!pathMesh)
            {
                pathMesh=new Mesh { name="Ground directions" };
                pathMesh.MarkDynamic();
                trail=StreetMesh.Place(transform,pathMesh,Vector3.zero);
                trail.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if(trail.gameObject.activeSelf && !courseDirty && courseCell==startCell &&
                (pathStart-hero.position).sqrMagnitude<.0289f) return;
            trail.gameObject.SetActive(true);
            TraceCourse();
            pathShape.Clear();
            float remaining=.73f;
            Color32 outer=ColorOf("60471E"), inner=ColorOf("FFCF52"), sign=ColorOf("FFFADE");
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
                    var across=right*.041f;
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
                    var side=right*(stairs?.041f:.029f);
                    var lift=Vector3.up*.004f;
                    pathShape.Panel(start-side+lift,end-side+lift,end+side+lift,start+side+lift,inner);
                    start=end;
                }
                while(remaining<length)
                {
                    var p=PavedPoint(a+dir*remaining)+Vector3.up*.011f;
                    float m=stairs?.066f:.116f;
                    pathShape.Triangle(p-right*m-dir*m,p+dir*m,p+right*m-dir*m,sign);
                    remaining+=stairs?.66f:1.08f;
                }
                remaining-=length;
            }
            pathShape.WriteTo(pathMesh);
        }
    }
}
