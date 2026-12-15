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
        static readonly string[] GuideNames={"","Move","Backpack","Hand","Destination","Mini-map","GPS","Go downstairs"};
        readonly Transform[] trail=new Transform[5];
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

        bool GuideUpdate()
        {
            if(Guide==1 && travel.sqrMagnitude>.000001f) ForwardGuide();
            if(Guide==3 && mode==ScreenMode.Play) ForwardGuide();
            if(Guide==4)
                Shot(Bedroom.Origin+new Vector3(-.61f,1.23f,-.36f),
                    Bedroom.Origin+new Vector3(0,1.2f,1.918f),61);
            if(Introducing)
            {
                var person=neighbours[Guide-8];
                Vector3 aim=person.position+Vector3.up*1.04f;
                Vector3 offset=person.forward*2.64f+Vector3.up*.41f;
                if(Physics.SphereCast(aim,.14f,offset.normalized,out var hit,offset.magnitude,1,
                     QueryTriggerInteraction.Ignore)) offset=offset.normalized*Mathf.Max(.66f,hit.distance-.17f);
                Shot(aim+offset,aim,52);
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
            float side=at.y<r.y+.32f*h?1:-1;
            var badge=new Rect(Mathf.Clamp(at.x-.16f*h,r.x,r.xMax-.32f*h),
                at.y+side*.117f*h-.037f*h,.32f*h,.074f*h);
            Plate(badge,Panel,Sand,.018f*h);
            DrawText(badge,null,name,.039f*h,Ivory,true);
            Pointer(at,h,side);
        }

        void Pointer(Vector2 at,float h,float sign=-1)
        {
            float unit=.009f*h;
            at.y+=sign*unit*(.8f+.65f*Mathf.Sin(Time.unscaledTime*4));
            for(int i=0;i<5;i++)
                Fill(Around(at+Vector2.up*(sign*unit*i),unit*(1+i)),Sand,.003f*h);
            Fill(Around(at+Vector2.up*(sign*unit*6),unit*2.8f),Sand,.002f*h);
        }

        void DrawGuide(Rect r)
        {
            int stage=Guide;
            float h=r.height;
            var badge=Area(r,.32f,.022f,.36f,.107f);
            if(Introducing)
            {
                Identify(r,neighbours[stage-8].position+Vector3.up*1.67f,FamilyNames[stage-8]);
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

            if(stage>=4)
                Button(Area(r,.73f,.805f,.24f,.148f),883,null,"Next",ForwardGuide,true,Glyph.Play);
        }

        void GroundRoute(bool visible)
        {
            int used=0;
            Vector3 last=hero.position;
            float spacing=.41f;
            void Segment(Vector3 next)
            {
                float length=Flat(last,next);
                if(length<.001f) { last=next; return; }
                Vector3 direction=next-last;
                direction.y=0;
                while(spacing<length && used<trail.Length)
                {
                    var pos=Vector3.Lerp(last,next,spacing/length);
                    bool stairs=Bedroom.OnFlight(pos);
                    if(stairs) pos.y=Bedroom.Origin.y+Stride.StairSupport(pos.x-Bedroom.Origin.x,
                        0,1,Bedroom.HalfRun*2,Bedroom.Rise,Bedroom.Treads);
                    else pos.y=pos.y>Bedroom.Rise*.56f?Bedroom.Upstairs.y:.033f;
                    if(!trail[used])
                    {
                        var mesh=new StreetMesh();
                        foreach(int s in new[]{-1,1})
                        {
                            var a=new Vector3(0,0,.102f);
                            var b=new Vector3(s*.122f,0,-.034f);
                            var c=b+Vector3.back*.068f;
                            var d=a+Vector3.back*.068f;
                            if(s>0) mesh.Panel(a,b,c,d,ColorOf("FFD36B"));
                            else mesh.Panel(d,c,b,a,ColorOf("FFD36B"));
                        }
                        trail[used]=StreetMesh.Place(transform,mesh.Finish("Route"),pos);
                        trail[used].GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                    var arrow=trail[used++];
                    arrow.gameObject.SetActive(true);
                    arrow.SetPositionAndRotation(pos+Vector3.up*.036f,Quaternion.LookRotation(direction));
                    spacing+=stairs?.426f:.61f;
                }
                spacing-=length;
                last=next;
            }
            if(visible && (routeVisible || Guide==6) && onMission && (Guide==0 || Guide>=6) && !Introducing)
            {
                for(int i=0;i<houseCount && used<trail.Length;i++) Segment(housePath[i]);
                for(int n=startCell;n>=0 && used<trail.Length;n=route.Next(n))
                {
                    Segment(RoutePoint(n));
                    if(route.Next(n)==n) break;
                }
            }
            for(int i=used;i<trail.Length;i++) if(trail[i]) trail[i].gameObject.SetActive(false);
        }
    }
}
