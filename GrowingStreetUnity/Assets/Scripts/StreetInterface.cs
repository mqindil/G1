using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        enum Glyph { Menu, Map, Bag, Camera, Back, Check, Lock, Plus, Minus, Language, Play, Duo, Sun, Basket, Home, Leaf, Dump, Replay, Pause, Next, Center, River, Road, Phone }
        static readonly Color Ink = ColorOf("0D2123"), Sand = ColorOf("FFBE4D"), Ivory = ColorOf("FFF9E8"),
            Mint = ColorOf("A4E1C2"), Panel = new(.028f,.104f,.115f,.93f), Edge = new(1,.96f,.81f,.28f);
        static readonly string[] Numbers = { "1","2","3","4","5","6","7","8","9","10" };
        Texture2D symbols, tools;
        Font headline, bodyFont;
        GUIContent textBuffer = new GUIContent();
        ScreenMode lastMode;
        float entered;
        int savedSeeds, savedHarvest, savedDay;
        AudioClip tick;
        AudioSource uiAudio;
        const int MousePointer = -2;

        void LoadInterface()
        {
            headline = Resources.Load<Font>("Maadi/BarlowCondensed_700Bold");
            bodyFont = Resources.Load<Font>("Maadi/Manrope_700Bold");
            symbols = Resources.Load<Texture2D>("Maadi/Navigation");
            tools = Resources.Load<Texture2D>("Maadi/Tools");
            uiAudio = gameObject.AddComponent<AudioSource>();
            uiAudio.playOnAwake = false;
            tick = Resources.Load<AudioClip>("Maadi/Click");
            view.cullingMask = 0;
        }

        static Rect Full => new(0,0,Screen.width,Screen.height);
        static Rect Around(Vector2 p, float d) => new(p.x-d*.5f,p.y-d*.5f,d,d);
        static Rect Shift(Rect r, float dy) => new(r.x,r.y+dy,r.width,r.height);
        static Rect Inset(Rect r, float n) => new(r.x+n,r.y+n,r.width-2*n,r.height-2*n);
        static void Fill(Rect r, Color c, float radius = 0)
            => GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, radius);
        static void Plate(Rect r, Color fill, Color edge, float radius)
        {
            float line = Mathf.Max(1f, Screen.height*.0025f);
            Fill(Shift(r,line*2),new Color(0,0,0,.27f),radius);
            Fill(r,edge,radius);
            Fill(Inset(r,line),fill,Mathf.Max(0,radius-line));
        }

        void Sprite(Rect r, Texture2D sheet, int index, int cols, Color tint)
        {
            float cell = 1f/cols;
            var uv = new Rect((index%cols)*cell+.002f,1-(index/cols+1)*cell+.002f,cell-.004f,cell-.004f);
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(Around(r.center,Mathf.Min(r.width,r.height)),sheet,uv,true);
            GUI.color = Color.white;
        }
        void Icon(Rect r, Glyph g, Color tint)
        {
            if((int)g<(int)Glyph.Dump) { Sprite(r,symbols,(int)g,4,tint); return; }
            Vector2 P(float x,float y)=>new(r.x+r.width*x,r.y+r.height*y);
            void Bar(float x,float y,float a,float b)=>Stroke(P(x,y),P(a,b),r.height*.063f,tint);
            if(g==Glyph.River)
            {
                for(int row=0;row<3;row++)
                {
                    float y=.28f+.24f*row;
                    for(int i=0;i<4;i++)
                    {
                        float x=.06f+.22f*i;
                        Bar(x,y-(i%2)*.09f,x+.22f,y-((i+1)%2)*.09f);
                    }
                }
                return;
            }
            if(g==Glyph.Road)
            {
                Bar(.32f,.13f,.08f,.88f); Bar(.68f,.13f,.92f,.88f);
                Bar(.5f,.17f,.5f,.25f); Bar(.5f,.41f,.5f,.55f); Bar(.5f,.73f,.5f,.89f);
                return;
            }
            if(g==Glyph.Phone)
            {
                Bar(.24f,.08f,.76f,.08f); Bar(.24f,.92f,.76f,.92f);
                Bar(.24f,.08f,.24f,.92f); Bar(.76f,.08f,.76f,.92f);
                Bar(.43f,.19f,.57f,.19f); Bar(.47f,.80f,.53f,.80f);
                return;
            }
            if(g==Glyph.Center)
            {
                for(int i=0;i<4;i++)
                {
                    var v=new Vector2(Mathf.Sin(i*Mathf.PI*.5f),Mathf.Cos(i*Mathf.PI*.5f))*r.width;
                    Stroke(r.center+.23f*v,r.center+.48f*v,r.width*.08f,tint);
                }
                Fill(Around(r.center,.31f*r.width),tint,.16f*r.width);
                return;
            }
            if(g==Glyph.Next) { Bar(.33f,.15f,.69f,.50f); Bar(.69f,.5f,.33f,.85f); return; }
            if(g==Glyph.Pause) { Bar(.34f,.16f,.34f,.84f); Bar(.66f,.16f,.66f,.84f); return; }
            if(g==Glyph.Replay)
            {
                Vector2 Rim(float a)=>P(.5f+.36f*Mathf.Cos(a),.5f+.36f*Mathf.Sin(a));
                for(int i=0;i<21;i++) Stroke(Rim(2.48f-i*.25f),Rim(2.23f-i*.25f),r.height*.075f,tint);
                Bar(.195f,.17f,.195f,.39f); Bar(.195f,.39f,.41f,.36f);
                return;
            }
            Bar(.1f,.24f,.9f,.24f); Bar(.39f,.11f,.61f,.11f);
            Bar(.20f,.24f,.26f,.89f); Bar(.74f,.89f,.80f,.24f); Bar(.26f,.89f,.74f,.89f);
            Bar(.41f,.41f,.43f,.73f); Bar(.59f,.41f,.57f,.73f);
        }
        void DrawTool(Rect r, Tool item) => Sprite(r,tools,(int)item,2,Color.white);

        Texture2D storyArabic;
        bool StoryLabel(Rect box,string key,string caption,float size,Color tint)
        {
            if(key=="stage1") caption=LevelNames[0];
            if(key=="stage2") caption=LevelNames[1];
            if(caption==null || !ArabicIndex.TryGetValue(caption,out int id)) return false;
            if(!storyArabic) storyArabic=Resources.Load<Texture2D>("Maadi/StoryAR");
            if(!storyArabic) return false;
            float width=ArabicWidth[id], ratio=width/64;
            float h=Mathf.Min(Mathf.Min(size*1.78f,box.height),box.width/ratio);
            var uv=new Rect((512*(id%4)+256-width*.5f)/2048,1-(id/4+1)/32f,width/2048,1/32f);
            GUI.color=tint;
            GUI.DrawTextureWithTexCoords(new Rect(box.center.x-h*ratio*.5f,box.center.y-h*.5f,h*ratio,h),storyArabic,uv);
            GUI.color=Color.white;
            return true;
        }

        void DrawText(Rect box, string key, string english, float size, Color color,
            bool display = false, TextAnchor align = TextAnchor.MiddleCenter)
        {
            if(arabic && (onMission || key=="stage1" || key=="stage2" || key=="story") && StoryLabel(box,key,english,size,color)) return;
            if ((arabic || key == "arabic") && !string.IsNullOrEmpty(key))
            {
                if (!labels.TryGetValue(key, out var texture))
                    labels[key] = texture = Resources.Load<Texture2D>("Arabic/" + key);
                if (texture)
                {
                    float h = Mathf.Min(box.height, size * 1.6f);
                    GUI.color = color;
                    GUI.DrawTexture(new Rect(box.x,box.center.y-h*.5f,box.width,h),texture,ScaleMode.ScaleToFit,true);
                    GUI.color = Color.white;
                    return;
                }
            }
            textBuffer.text = english;
            label.font = display ? headline : bodyFont;
            label.fontSize = Mathf.Max(9, Mathf.RoundToInt(size));
            label.normal.textColor = color;
            label.alignment = align;
            float width = label.CalcSize(textBuffer).x;
            if (width > box.width)
                label.fontSize = Mathf.Max(8,Mathf.FloorToInt(label.fontSize*box.width/width));
            GUI.Label(box, textBuffer, label);
        }

        bool OverUI(Vector2 point)
        {
            for (int i=buttons.Count-1;i>=0;i--)
                if (buttons[i].Rect.Contains(point)) return true;
            return false;
        }

        void Pointer(int id, Vector2 point, TouchPhase phase)
        {
            if(!ButtonsActive) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(review.Waiting && (phase is TouchPhase.Began or TouchPhase.Ended or TouchPhase.Canceled))
                TraceReview(phase.ToString(),comparing);
#endif
            if(mode==ScreenMode.Home && CarouselInput(id,point,phase)) return;
            if (phase == TouchPhase.Began)
            {
                for (int i=buttons.Count-1;i>=0;i--)
                    if (buttons[i].Rect.Contains(point)) { touchButtons[id] = buttons[i]; break; }
                return;
            }
            if (phase != TouchPhase.Ended && phase != TouchPhase.Canceled) return;
            if (moveFinger == id) ResetStick();
            if (lookFinger == id) lookFinger = -1;
            if (!touchButtons.Remove(id,out var start) || phase == TouchPhase.Canceled) return;
            for (int i=buttons.Count-1;i>=0;i--)
            {
                var hit = buttons[i];
                if (hit.Target != start.Target || !hit.Rect.Contains(point)) continue;
                if (tick) uiAudio.PlayOneShot(tick,.38f);
                var before = mode;
                hit.Action();
                if (before != mode) { buttons.Clear(); touchButtons.Clear(); }
                return;
            }
        }

        void ReadButtons()
        {
            for (int i=0;i<Input.touchCount;i++)
            {
                var t = Input.GetTouch(i);
                Pointer(t.fingerId,new Vector2(t.position.x, Screen.height-t.position.y),t.phase);
            }
            if (Input.touchCount > 0) return;
            Vector2 mouse = new(Input.mousePosition.x,Screen.height-Input.mousePosition.y);
            if (Input.GetMouseButtonDown(0)) Pointer(MousePointer,mouse,TouchPhase.Began);
            else if (Input.GetMouseButton(0) && mode==ScreenMode.Home) Pointer(MousePointer,mouse,TouchPhase.Moved);
            if (Input.GetMouseButtonUp(0)) Pointer(MousePointer,mouse,TouchPhase.Ended);
        }

        bool Hit(Rect r, int id, System.Action action)
        {
            buttons.Add(new HitArea { Rect = r, Target = id, Action = action });
            foreach (var active in touchButtons.Values)
                if (active.Target == id) return true;
            return false;
        }

        void Button(Rect r, int id, string key, string title, System.Action action, bool hot=false, Glyph? icon=null)
        {
            bool down = Hit(r,id,action);
            Color color = hot ? Ink : Ivory;
            Plate(r,hot ? (down ? Ivory : Sand) : (down ? ColorOf("305C55") : Panel),hot ? Ivory : Edge,r.height*.28f);
            Rect caption = Area(r,.058f,0,.884f,1);
            if (icon.HasValue)
            {
                float side = Mathf.Min(r.height*.51f,r.width*.19f);
                Icon(Around(new Vector2(r.x+r.width*.085f+side*.5f,r.center.y),side),icon.Value,color);
                caption.xMin = r.x + side + r.width*.134f;
            }
            DrawText(caption,key,title,r.height*(hot ? .56f : .41f),color,hot);
        }

        void RoundButton(Rect r, int id, Glyph glyph, System.Action action, bool hot=false)
        {
            bool pressed = Hit(r,id,action);
            Plate(r,pressed ? Mint : hot ? Sand : Panel,Edge,r.height*.5f);
            Icon(Inset(r,r.width*.24f),glyph,pressed || hot ? Ink : Ivory);
        }

        void NavigateBack()
        {
            switch(mode)
            {
                case ScreenMode.Play: Pause(); break;
                case ScreenMode.Sorting:
                case ScreenMode.Decision:
                case ScreenMode.Pause:
                case ScreenMode.GardenMap:
                case ScreenMode.Lunch:
                case ScreenMode.Inventory when !inLobby: Resume(); break;
                case ScreenMode.Home: break;
                default: Home(); break;
            }
        }
        void Overlay(ScreenMode next)
        {
            if (busy) return;
            StopMoving();
            lookFinger = -1;
            mode = next;
        }
        void Pause() => Overlay(ScreenMode.Pause);
        void Resume() { LeaveOverview(); mode=ScreenMode.Play; }
        void OpenPlan() { Overlay(ScreenMode.GardenMap); if(mode==ScreenMode.GardenMap) { ResetMap(); PositionOverview(); } }
        void Journal()
        {
            careChecks=PlayerPrefs.GetInt(CareKey,0)&127;
            mode=ScreenMode.Journal;
        }

        void OnGUI()
        {
#if UNITY_EDITOR
            if(PlasticPreviewReady) return;
#endif
            if (Event.current.type != EventType.Repaint) return;
            label ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Normal, wordWrap=false,
                padding = new RectOffset(), clipping = TextClipping.Clip, richText=false };
            buttons.Clear();
            if (lastMode != mode) { entered=Time.unscaledTime; lastMode=mode; }
            Rect r = Layout;
            if(mode==ScreenMode.GardenMap) DrawVillage(r);
            else if(onMission && mode is ScreenMode.Play or ScreenMode.Inventory or ScreenMode.Sorting or ScreenMode.Decision) DrawStory(r);
            else switch(mode)
            {
                case ScreenMode.Home: DrawLobby(r); break;
                case ScreenMode.Map: DrawLevelMap(r); break;
                case ScreenMode.Inventory: DrawInventory(r); break;
                case ScreenMode.Lunch: DrawLunch(r); break;
                case ScreenMode.Play: DrawGarden(r); break;
                case ScreenMode.Journal: DrawJournal(r); break;
                default: DrawMenu(r); break;
            }
            float fade = 1-Mathf.Clamp01((Time.unscaledTime-entered)/.20f);
            if (fade>0) Fill(Full,new Color(.02f,.08f,.085f,.51f*fade));
            if(flushFailed)
            {
                Rect warning=Area(r,.28f,.17f,.44f,.086f);
                Plate(warning,Ink,Sand,.02f*r.height);
                DrawText(warning,null,"Saving… Keep the game open",.041f*r.height,Sand,true);
            }
#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
            if(inspect==Inspection.Off && (mode==ScreenMode.Pause ||
                (mode==ScreenMode.Home && page==LobbyPage.Play)))
                Button(Area(r,.365f,.014f,.27f,.098f),985,null,reportCaption,CopyPhoneReport);
#endif
        }
    }
}
