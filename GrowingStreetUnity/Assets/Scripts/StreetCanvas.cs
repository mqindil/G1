using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Keep the mission hit map and illustration coordinates in physical pixels.
        // Each layer retains its graphics between frames, including rotated line work.
        sealed class StreetCanvas
        {
            readonly Transform root;
            readonly List<Graphic> layers=new();
            int cursor,previous;
            public Color tint=Color.white;
            public Matrix4x4 matrix=Matrix4x4.identity;

            public StreetCanvas(Transform parent)
            {
                var host=new GameObject("Live controls",typeof(RectTransform),typeof(Canvas));
                root=host.transform;
                root.SetParent(parent,false);
                var canvas=host.GetComponent<Canvas>();
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder=-1;
            }

            public void Begin()
            {
                cursor=0;
                tint=Color.white;
                matrix=Matrix4x4.identity;
            }

            public void End()
            {
                for(int i=cursor;i<previous;i++) layers[i].gameObject.SetActive(false);
                previous=cursor;
            }

            public void Rotate(float angle,Vector2 pivot)
            {
                Vector3 at=pivot;
                matrix=matrix*Matrix4x4.TRS(at,Quaternion.Euler(0,0,angle),Vector3.one)*Matrix4x4.Translate(-at);
            }

            T Layer<T>(Rect rect) where T:Graphic
            {
                if(cursor==layers.Count) layers.Add(null);
                if(layers[cursor] is not T item)
                {
                    if(layers[cursor])
                    {
                        layers[cursor].gameObject.SetActive(false);
                        // Destroy runs at the end of the frame. Free the index now
                        // so later replacements cannot slip behind retained panels.
                        layers[cursor].transform.SetAsLastSibling();
                        Object.Destroy(layers[cursor].gameObject);
                    }
                    var node=new GameObject(typeof(T).Name,typeof(RectTransform));
                    node.transform.SetParent(root,false);
                    node.transform.SetSiblingIndex(cursor);
                    item=node.AddComponent<T>();
                    item.raycastTarget=false;
                    layers[cursor]=item;
                    item.rectTransform.anchorMin=item.rectTransform.anchorMax=Vector2.up;
                }
                cursor++;
                var t=item.rectTransform;
                if(!item.gameObject.activeSelf) item.gameObject.SetActive(true);
                var p=matrix.MultiplyPoint3x4(rect.center);
                var pos=new Vector2(p.x,-p.y);
                var rot=Quaternion.Inverse(matrix.rotation);
                if(t.anchoredPosition!=pos) t.anchoredPosition=pos;
                if(t.sizeDelta!=rect.size) t.sizeDelta=rect.size;
                if(t.localRotation!=rot) t.localRotation=rot;
                return item;
            }

            public void Surface(Rect r,Color color,float radius,Sprite tile)
            {
                if(r.width<=0 || r.height<=0 || color.a<=0) return;
                var image=Layer<Image>(r);
                image.color=color;
                image.sprite=radius>0?tile:null;
                image.type=radius>0?Image.Type.Sliced:Image.Type.Simple;
                if(radius>0)
                {
                    float scale=23/Mathf.Max(radius,.5f);
                    if(!Mathf.Approximately(image.pixelsPerUnitMultiplier,scale))
                        image.pixelsPerUnitMultiplier=scale;
                }
            }

            public void Picture(Rect r,Texture texture)=>Picture(r,texture,new Rect(0,0,1,1));
            public void Picture(Rect r,Texture texture,Rect uv)
            {
                if(!texture) return;
                var image=Layer<RawImage>(r);
                image.texture=texture;
                image.color=tint;
                image.uvRect=uv;
            }

            public void Fit(Rect r,Texture texture)
            {
                var size=new Vector2(texture.width,texture.height);
                size*=Mathf.Min(r.width/size.x,r.height/size.y);
                Picture(new Rect(r.center-size*.5f,size),texture);
            }

            public void Text(Rect r,string value,float size,Color color,TMP_FontAsset font,TextAnchor align)
            {
                var label=Layer<TextMeshProUGUI>(r);
                label.font=font;
                label.color=color;
                label.richText=false;
                label.alignment=align==TextAnchor.MiddleLeft?TextAlignmentOptions.Left:
                    align==TextAnchor.MiddleRight?TextAlignmentOptions.Right:TextAlignmentOptions.Center;
                label.textWrappingMode=TextWrappingModes.NoWrap;
                label.enableAutoSizing=true;
                label.fontSizeMax=Mathf.Max(size,Screen.height/60f);
                label.fontSizeMin=Screen.height/60f;
                label.text=value;
            }
        }
        StreetCanvas liveCanvas;
        static StreetCanvas Hud=>owner.liveCanvas;

        void RenderControls()
        {
            liveCanvas??=new StreetCanvas(transform);
            liveCanvas.Begin();
            try { DrawControls(); }
            finally { liveCanvas.End(); }
        }
    }
}
