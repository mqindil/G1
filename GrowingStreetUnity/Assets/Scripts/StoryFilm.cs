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
            for(float t=0;t<1;t+=Time.deltaTime/duration)
            {
                filmTime=t;
                yield return null;
            }
            lesson=0;
        }

        void DrawFilm(Rect r)
        {
            float h=r.height;
            if(lesson==0)
            {
                if(Step==TaskId.Garden && storyCamera)
                    for(int i=0;i<litter.Length;i++)
                    {
                        var pos=view.WorldToScreenPoint(Pieces[i]);
                        float radius=h*(.073f+.011f*Mathf.Sin(Time.time*6+i));
                        if(pos.z<=0) continue;
                        _=Disc;
                        GUI.color=Sand;
                        GUI.DrawTexture(Around(new(pos.x,Screen.height-pos.y),radius),stickRing);
                        GUI.color=Color.white;
                    }
                return;
            }
            var card=Area(r,.19f,.19f,.62f,.62f);
            Plate(card,Panel,Edge,h*.047f);
            Fill(Area(card,.08f,.91f,.84f*filmTime,.013f),Mint,h*.004f);
            if(lesson==1)
            {
                float t=filmTime*3;
                int i=Mathf.Min(2,(int)t);
                t-=i;
                var p=Area(card,.16f+.68f*Ease(t,.22f,.82f),.5f-.28f*Mathf.Sin(Mathf.PI*t),.001f,.001f).center;
                ItemIcon(p,i,h*.103f);
                Icon(Around(p+new Vector2(0,-.102f*h),.12f*h),Glyph.Bag,Mint);
                Fill(Area(card,.75f,.57f,.18f,.17f),BinPaintColor(i),.012f*h);
                DrawText(Area(card,.08f,.725f,.84f,.17f),null,"Gloves on  /  Pick up  /  Sort",h*.046f,Ivory);
            }
            else if(lesson==2)
            {
                float level=Ease(filmTime,.12f,.87f);
                Fill(Area(card,.13f,.59f+.09f*level,.28f*(1-level),.093f*(1-level)),Mint,.04f*h);
                Fill(Area(card,.62f,.2f,.18f,.48f),Edge,h*.018f);
                Fill(Area(card,.63f,.65f-.41f*level,.16f,.41f*level),Mint,.01f*h);
                Fill(Area(card,.615f,.18f,.19f,.053f),Sand,.008f*h);
                for(int i=0;i<7;i++)
                {
                    float t=Mathf.Repeat(i/7f+filmTime*2,1);
                    Fill(Around(Area(card,.3f+t*.32f,.599f-.18f*Mathf.Sin(t*3.14f),0,0).center,h*.022f),Mint,h*.012f);
                }
                DrawText(Area(card,.08f,.725f,.84f,.17f),null,"With an adult  /  Closed tank",h*.046f,Ivory);
            }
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
