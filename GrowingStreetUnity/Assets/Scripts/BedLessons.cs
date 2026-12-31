using System.Collections;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        int demoIndex;
        GardenBean demoVine,demoShoot;
        Transform soilPlug,dampPatch,demoSeed,youngPlant,ripePlant,demoPod,collectionBasket;
        bool HarvestLesson=>chosen<beds.Length && beds[chosen]>=4;
        string BedLessonKey=>HarvestLesson?"street.watchBeanHarvest":"street.watchBeanPlant";

        void WatchBed()
        {
            if(busy || onMission || !story.Complete || duel || carrying || mode!=ScreenMode.Play) return;
            StartCoroutine(ShowBedLesson(HarvestLesson,BedLessonKey));
        }

        IEnumerator ShowBedLesson(bool harvestDemo,string seen)
        {
            busy=true;
            StopMoving();
            try
            {
                yield return Demonstrate(TaskId.Done,harvestDemo?Practice.Harvest:Practice.Beans);
                // Remember only the introduction. Interact still checks the usual
                // approach, equipment, seed, moisture and growth requirements.
                PlayerPrefs.SetInt(seen,1);
                PlayerPrefs.Save();
            }
            finally { busy=false; }
        }

        void SetUpBedDemo(bool harvestDemo)
        {
            demoIndex=chosen<beds.Length?chosen:1;
            var root=bedRoots[demoIndex];
            samples=Group(transform,"Bean practice preview",root.position);
            root.gameObject.SetActive(false);
            if(harvestDemo)
            {
                Box(samples,"Moist earth",0,.281f,0,1.53f,.075f,1.09f,"5D4939");
                youngPlant=Group(samples,"Morning one",Vector3.zero);
                ripePlant=Group(samples,"Morning two",Vector3.zero);
                demoShoot=new GardenBean(youngPlant,demoIndex,false);
                demoVine=new GardenBean(ripePlant,demoIndex,true);
                collectionBasket=Group(samples,"Collection",new(.42f,.319f,-.20f));
                WeaveBasket(collectionBasket);
                demoPod=demoVine.NearestPod(collectionBasket.position+Vector3.up*.52f);
                return;
            }
            Box(samples,"Lower soil",0,.243f,0,1.53f,.045f,1.09f,"584334");
            for(int side=-1;side<=1;side+=2)
            {
                Box(samples,"Bank",side*.52f,.282f,0,.49f,.074f,1.09f,"87674D");
                Box(samples,"Edge",0,.282f,side*.388f,.54f,.074f,.315f,"87674D");
            }
            soilPlug=Box(samples,"Loose soil",0,.282f,0,.54f,.074f,.46f,"906844");
            demoSeed=Ball(samples,"Bean",new(0,.278f,0),new(.088f,.046f,.068f),"A56544");
            dampPatch=Shape(samples,"Damp soil",PrimitiveType.Cylinder,Vector3.up*.321f,Vector3.one,"5D4939");
        }

        void BedShot(Clip clip,float t)
        {
            var p=samples.position+Vector3.up*.319f;
            if(demonstration.activity==Practice.Harvest)
            {
                bool days=clip==Clip.Mornings;
                youngPlant.gameObject.SetActive(days && t<.5f);
                ripePlant.gameObject.SetActive(!days || t>=.5f);
                collectionBasket.gameObject.SetActive(!days);
                demoShoot.Grow(Mathf.Clamp01(2*t));
                demoVine.Grow(days?Mathf.Clamp01(2*t-1):1);
                demoShoot.Breeze(0);
                demoVine.Breeze(0);
                float lift=days?0:clip==Clip.Basket?1:Ease(t,.21f,.90f);
                Vector3 end=collectionBasket.position+new Vector3(0,.19f,-.082f);
                demoPod.position=Vector3.Lerp(demoPod.position,end,lift)+Vector3.up*(.34f*Mathf.Sin(lift*Mathf.PI));
                demoPod.rotation=Quaternion.Slerp(demoPod.rotation,Quaternion.Euler(0,0,85),lift);
                var focus=days?p+Vector3.up*.38f:Vector3.Lerp(p+new Vector3(.18f,.37f,-.08f),end,lift*.79f);
                // Follow the pod's arc below the lesson heading.
                if(clip==Clip.Pick) focus.y+=.24f*Mathf.Sin(lift*Mathf.PI);
                Shot(focus+new Vector3(.45f,.74f,days?-1.43f:-1.16f+.38f*lift),focus);
                return;
            }
            bool dig=clip==Clip.Dig, cover=clip==Clip.Cover, sow=clip==Clip.Sow;
            float slide=Ease(t,.30f,.76f);
            float open=dig?slide:sow?1:cover?1-slide:0;
            soilPlug.localPosition=new(.43f*open,.282f+.077f*Ease(open,0,.42f),0);
            demoSeed.gameObject.SetActive(cover && open>.58f);
            float wet=clip==Clip.Moist?1:clip==Clip.Pour?Ease(t,.2f,.81f):0;
            dampPatch.gameObject.SetActive(wet>0);
            dampPatch.localScale=new(.73f*wet,.001f,.57f*wet);
            bool fill=clip==Clip.Fill;
            if(fill) Shot(TapOutlet+new Vector3(-.89f,.43f,.78f),TapOutlet-Vector3.up*.24f);
            else if(clip==Clip.Pour) Shot(p+new Vector3(.28f,1.03f,-1.33f),p+new Vector3(0,.23f,-.21f));
            else Shot(p+new Vector3(.22f,.82f,-.91f),p+Vector3.up*(sow?.115f:.07f));
            if(dig || cover)
            {
                float press=Ease(t,.10f,.34f)*(1-Ease(t,.64f,.92f));
                var angle=Quaternion.Euler(29+15*press,dig?46:-38,0);
                var tip=p+new Vector3(open*.43f,.17f-.209f*press,-.045f);
                DemoGrip(tip-angle*(ScoopTip*held.localScale.z),angle);
            }
            else if(sow)
                DemoGrip(p+new Vector3(0,.336f*(1-Ease(t,.09f,.81f))-.041f,-.024f),Quaternion.identity);
            else if(fill || clip==Clip.Pour) WaterShot(p,t,slide,Ease(t,.16f,.83f),fill);
        }
    }
}
