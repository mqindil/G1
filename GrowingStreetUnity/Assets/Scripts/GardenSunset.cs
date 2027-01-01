using UnityEngine;
using static GrowingStreet.CourtyardArt;
namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Single opt-out for the garden art study. No change to shared lighting.
        bool sunsetStudy=true;
        Renderer sunsetSoil;
        Material sunsetLoam, originalLoam;
        Transform sunsetBorder;
        void UpdateSunsetGarden()
        {
            if(!view || !sunsetSoil) return;
            var at=view.transform.position;
            bool active=sunsetStudy && !inLobby && !view.orthographic && sunset>.52f && night<.37f &&
                at.z> -1.95f && at.z<10.8f && Mathf.Abs(at.x)<8 && at.y<4.7f;
            if(!active && !sunsetBorder) return;
            if(active && !sunsetBorder)
            {
                originalLoam=sunsetSoil.sharedMaterial;
                sunsetLoam=new Material(Resources.Load<Shader>("Maadi/SunsetSoil"));
                sunsetLoam.SetTexture("_Soil",Resources.Load<Texture2D>("Maadi/Sienna"));
                var m=new StreetMesh();
                // The planting strip remains navigable. Keep the low edge
                // plantings outside the playable soil and away from both paths.
                for(int i=0;i<73;i++)
                {
                    float a=2*Mathf.PI*(i+.31f*Mathf.Sin(i*29))/73;
                    if(Mathf.Abs(Mathf.Sin(a))<.32f || Mathf.Sin(i*3.31f)<-.41f) continue;
                    float edge=1.03f+.054f*Mathf.Sin(5*a)+.035f*Mathf.Sin(11*a);
                    Vector3 b=SoilCentre+new Vector3(3.83f*edge*Mathf.Sin(a),.021f,1.79f*edge*Mathf.Cos(a));
                    for(int j=0;j<9;j++)
                    {
                        var q=Quaternion.Euler(0,i*91+j*137.5f,0);
                        var reach=q*new Vector3(0,.046f+.11f*Mathf.Abs(Mathf.Sin(i*3+j*2)),.08f+.011f*j);
                        var w=q*Vector3.right*.024f;
                        var p=b+reach*.47f+Vector3.up*.033f;
                        var col=ColorOf(j%3==0?"B0BC60":j%2==0?"54824A":"799347");
                        m.Panel(b,p+w,b+reach,p-w,col);
                        m.Panel(b,p-w,b+reach,p+w,col);
                    }
                    if(Mathf.Sin(i*11.67f)<-.09f) continue;
                    for(int j=0;j<3;j++)
                    {
                        var top=b+new Vector3(.056f*Mathf.Sin(2*j+i),.148f+.085f*Mathf.Sin(.74f*i+j),.057f*j);
                        m.Panel(b,b+Vector3.right*.004f,top+Vector3.right*.004f,top,ColorOf("7E8D3B"));
                        for(int k=0;k<6;k++)
                        {
                            var q=Quaternion.Euler(0,60*k+i,0);
                            var u=q*new Vector3(.023f,.017f,.037f);
                            var v=q*new Vector3(-.023f,.017f,.037f);
                            var col=ColorOf(i%4==0?"FFF1C4":j==1?"E47841":"FFBD41");
                            m.Triangle(top,u+top,v+top,col);
                            m.Triangle(top,v+top,u+top,col);
                        }
                    }
                }
                sunsetBorder=StreetMesh.Place(transform,OwnStationMesh(m.Finish("Sunset marigolds")),Vector3.zero);
            }
            if(sunsetBorder.gameObject.activeSelf!=active) sunsetBorder.gameObject.SetActive(active);
            var mat=active?sunsetLoam:originalLoam;
            if(sunsetSoil.sharedMaterial!=mat) sunsetSoil.sharedMaterial=mat;
            if(active) sunsetLoam.SetFloat("_Dusk",sunset);
        }
    }
}
