using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        int lesson;
        float filmTime;
        IEnumerator Lesson(int id,float duration)
        {
            lesson=id;
            for(float t=0;t<1;t+=FilmDelta/duration)
            {
                filmTime=t;
                yield return null;
            }
            lesson=0;
        }

        void DrawFilm(Rect r)
        {
            if(comparing>=0) { ChoicePictures(r,comparing,true); return; }
            if(demonstration!=null) { DrawLesson(r); return; }
            float h=r.height;
            if(cutFade>0) Fill(Full,new Color(.04f,.093f,.14f,cutFade));
            if(Step==TaskId.Visit && storyCamera && lesson==0)
            {
                var weekBox=Area(r,.306f,.797f,.388f,.126f);
                Plate(weekBox,Panel,Edge,h*.04f);
                float day=CropDay(filmTime);
                string caption=story.drainLesson
                    ? day<1?"NEXT DAYS":day<14?"@Day="+Mathf.FloorToInt(day):"@Week="+Mathf.Min(12,1+Mathf.FloorToInt(day/7))
                    : filmTime<.13f?"NEXT DAYS":"@Week="+(1+Mathf.FloorToInt(filmTime*4));
                DrawText(weekBox,null,caption,.055f*h,Ivory,true);
            }
            if(lesson==8)
            {
                var returnHint=Area(r,.20f,.81f,.60f,.12f);
                Plate(returnHint,Panel,Edge,h*.028f);
                DrawText(returnHint,null,"Try Again",h*.045f,Ivory,true);
                return;
            }
            if(negative || lesson==7)
            {
                if(negative)
                {
                    Fill(Full,new Color(.21f,.17f,.49f,.116f));
                    if(CanPauseFilm)
                        RoundButton(Around(Area(r,.887f,.872f,0,0).center,h*.127f),892,
                            filmHeld?Glyph.Play:Glyph.Pause,ToggleFilm,filmHeld);
                    var fork=Area(r,.122f,.873f,0,0).center;
                    Plate(Around(fork,h*.122f),Panel,Edge,h*.061f);
                    Stroke(fork+Vector2.up*(.035f*h),fork,h*.007f,Ivory);
                    foreach(int side in new[]{-1,1})
                    {
                        var end=fork+new Vector2(side*.03f,-.03f)*h;
                        var bend=fork+new Vector2(side*.03f,-.011f)*h;
                        var tone=side<0?Mint:Sand;
                        Stroke(fork,bend,h*.006f,tone);
                        Stroke(bend,end,h*.006f,tone);
                        Stroke(end,end+new Vector2(.009f,.009f)*h,h*.005f,tone);
                        Stroke(end,end+new Vector2(-.009f,.009f)*h,h*.005f,tone);
                    }
                }
                var note=Area(r,.19f,.804f,.62f,.134f);
                Plate(note,Panel,Edge,h*.031f);
                DrawText(Area(note,.035f,.01f,.93f,.375f),null,negative?"WHAT IF?":"DELIVERED",h*.036f,Mint,true);
                DrawText(Area(note,.035f,.38f,.93f,.57f),null,negative?(outcomeLabel??Consequences[filmKind]):"+15",h*.043f,Ivory);
                return;
            }
            if(Step==TaskId.Travel && story.ServiceRoute && story.delivered==3 && storyCamera)
            {
                var stamp=Area(r,.255f,.81f,.49f,.104f);
                Plate(stamp,Panel,Edge,h*.028f);
                DrawText(stamp,null,"A specialist takes the tank",h*.041f,Ivory);
            }
            if(lesson==0)
            {
                if(Step==TaskId.Garden && storyCamera && filmTime<1)
                    for(int i=0;i<litter.Length;i++)
                    {
                        var pos=view.WorldToScreenPoint(Pieces[i]);
                        float radius=h*(.073f+.011f*Mathf.Sin(Time.time*6+i));
                        if(pos.z<=0) continue;
                        _=Disc;
                        Hud.tint=Sand;
                        Hud.Picture(Around(new(pos.x,Screen.height-pos.y),radius),stickRing);
                        Hud.tint=Color.white;
                    }
                return;
            }
            var card=Area(r,.19f,.19f,.62f,.62f);
            Plate(card,Panel,Edge,h*.047f);
            Fill(Area(card,.08f,.91f,.84f*filmTime,.013f),Mint,h*.004f);
            if(lesson is 5 or 6 or 9)
            {
                var seal=Area(card,.38f,.084f,.24f,.29f);
                Icon(seal,Glyph.Leaf,Mint);
                if(lesson==9 && story.GreenKey)
                {
                    DrawCopy(Area(card,.61f,.16f,.34f,.14f),Local("GreenKeyStamp"),h*.042f,Mint,true,TextAnchor.MiddleCenter);
                    // Reuse the StreetCanvas layer pool. No particle systems or
                    // object creation on the return trip to the journal.
                    if(!reduceMotion && filmTime<.62f)
                    {
                        float t=filmTime/.62f;
                        float radius=h*(.072f+.049f*Ease(t,0,.93f));
                        for(int i=0;i<8;i++)
                        {
                            float a=Mathf.PI*i/4;
                            var c=seal.center+radius*new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                            float size=h*(.006f+.009f*(i%2))*Mathf.Sin(Mathf.PI*t);
                            if(size<1) continue;
                            Stroke(c-Vector2.up*size,c+Vector2.up*size,h*.004f,Sand);
                            Stroke(c-Vector2.right*size,c+Vector2.right*size,h*.004f,Sand);
                        }
                    }
                }
                if(lesson==9 || (lesson==5 && DayOneDone))
                {
                    DrawCopy(Area(card,.04f,.39f,.92f,.22f),Local(lesson==9?"DrainClear":"DayOneDone"),h*.066f,Ivory,true,TextAnchor.MiddleCenter);
                    DrawCopy(Area(card,.04f,.62f,.92f,.18f),Local(lesson==9?"KeyEarned":"GardenPoints"),h*.045f,Sand,true,TextAnchor.MiddleCenter);
                    return;
                }
                if(lesson==6) DrawText(Area(card,.63f,.127f,.31f,.16f),null,"+15   /   "+story.Points,.046f*h,Mint,true);
                DrawText(Area(card,.05f,.394f,.9f,.22f),null,lesson==5?"Mission 01 Completed":"Mission 02 Completed",.075f*h,Ivory,true);
                DrawText(Area(card,.06f,.616f,.88f,.167f),null,lesson==5?"+50   /   Care for your tree":"Level 2 unlocked",.05f*h,Sand);
            }
        }

        static void DrawGrabber(Vector2 end,float length,float open)
        {
            // The finger pads close before the lift and spread over the tray.
            var origin=end-Vector2.up*length;
            Rect At(float x,float y,float w,float h)=>new(origin.x+length*x,origin.y+length*y,length*w,length*h);
            Fill(At(-.033f,.19f,.066f,.58f),Ivory,.02f*length);
            Fill(At(-.061f,.71f,.122f,.078f),Sand,.024f*length);
            for(int side=-1;side<=1;side+=2)
            {
                var old=Hud.matrix;
                Hud.Rotate(-side*(24+open*25),origin+Vector2.up*(.736f*length));
                Fill(At(-.026f,.736f,.052f,.285f),Mint,.015f*length);
                Fill(At(-.047f,.971f,.094f,.083f),Sand,.02f*length);
                Hud.matrix=old;
            }
            Fill(At(-.091f,0,.176f,.273f),Sand,length*.036f);
            Fill(At(-.251f,.032f,.281f,.274f),Mint,length*.074f);
            Fill(At(-.338f,.061f,.121f,.212f),Ivory,length*.025f);
            for(int j=0;j<4;j++)
                Fill(At(-.102f,.038f+.069f*j,.212f-.013f*j,.061f),Mint,length*.029f);
            Fill(At(-.195f,-.021f,.223f,.092f),Mint,length*.043f);
        }

        Color BinPaintColor(int i)=>CourtyardArt.ColorOf(BinPaint[i]);
        void ItemIcon(Vector2 p,int i,float size)
        {
            var box=Around(p,size);
            Fill(Area(box,.24f,.12f,.52f,.8f),i==0?Ivory:BinPaintColor(i),i==0?0:.12f*size);
            if(i==1) Fill(Area(box,.38f,-.02f,.24f,.24f),Mint);
            for(int j=0;j<(i==0?3:1);j++) Fill(Area(box,.31f,.4f+.1f*j,.38f,.045f),i==0?Ink:Ivory);
        }
    }
}
