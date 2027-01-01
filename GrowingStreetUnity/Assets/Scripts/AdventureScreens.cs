using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        const string CompletedKey = "street.completedStages";
        const string LanguageKey = "street.language";
        static readonly string[] ToolKeys = { "trowel", "seeds", "can", "hand" };
        static readonly string[] ToolNames = { "Trowel", "Seeds", "Can", "Hand" };
        Texture2D mapArt;
        int finishedStages, selectedStage;
        Tool bagChoice;
        int StreetProgress => story.UnlockedStages(finishedStages);
        // The persisted meal unlocks C03's kitchen step. Only its recap completes C03.
        int StationProgress=>StreetProgress<3?StreetProgress:project.Visiting?LevelNames.Length:
            Mathf.Max(2,project.Number-(project.Finished?0:1));
        int CurrentStation=>Mathf.Min(StationProgress,LevelNames.Length-1);
        bool GardenComplete => finishedStages >= 2;

        void LoadAdventure()
        {
            LoadInterface();
            story=LoadStory();
            int legacy = PlayerPrefs.GetInt("harvest") > 0 ? 2 : 0;
            for (int i = 0; i < Beds.Length; i++)
                if (PlayerPrefs.GetInt("bed" + i) >= 3) legacy = Mathf.Max(1, legacy);
            finishedStages = Mathf.Clamp(PlayerPrefs.GetInt(CompletedKey, legacy), 0, 3);
            routeVisible=PlayerPrefs.GetInt("street.gps",1)!=0;
            if(!PlayerPrefs.HasKey(StoryKey) && !PlayerPrefs.HasKey(StoryKey+".previous") && finishedStages==0 && legacy==0)
            {
                story.guide=1;
                story.drainLesson=true;
            }
            if(story.ReadyForNextLevel) finishedStages=Mathf.Max(1,finishedStages);
            LoadProfile();
            Home();
            StartMenu();
        }

        // Preferences are independent of the v1 story and checkpoint backups.
        const string GradeKey="street.schoolGrade";
        bool profileRequired, previousArabic;
        int pendingGrade, confirmedGrade=2;

        void LoadProfile()
        {
            int language=PlayerPrefs.GetInt(LanguageKey,-1);
            int saved=PlayerPrefs.GetInt(GradeKey,0);
            arabic=language==1;
            pendingGrade=saved>=1 && saved<=6?saved:0;
            profileRequired=language<0 || language>1 || pendingGrade==0;
            if(!profileRequired) project.Support(confirmedGrade=saved);
        }

        void ChooseLanguage()
        {
            previousArabic=arabic;
            if(!profileRequired) pendingGrade=confirmedGrade;
            mode=ScreenMode.Language;
        }

        void CancelProfile()
        {
            if(profileRequired) return;
            arabic=previousArabic;
            Home();
        }

        void ConfirmProfile()
        {
            if(mode!=ScreenMode.Language || pendingGrade<1 || pendingGrade>6) return;
            if(profileRequired || project.Grade!=pendingGrade) project.Support(pendingGrade);
            PlayerPrefs.SetInt(LanguageKey,arabic?1:0);
            confirmedGrade=pendingGrade;
            PlayerPrefs.SetInt(GradeKey,confirmedGrade);
            PlayerPrefs.Save();
            profileRequired=false;
            Home();
        }

        void OpenMap()
        {
            if(!mapArt) mapArt=Resources.Load<Texture2D>("Maadi/District");
            district=stationDetail=false;
            view.cullingMask=~0;
            ResetMap();
            selectedStage = CurrentStation;
            mode = ScreenMode.Map;
        }

        void OpenInventory()
        {
            if (mode != ScreenMode.Play || busy) return;
            StopMoving();
            lookFinger = -1;
            if(Guide==2) ForwardGuide();
            bagChoice = tool;
            mode = ScreenMode.Inventory;
        }

        void EquipFromBag()
        {
            CloseInventory();
            ChangeEquipment(bagChoice);
        }

        void CloseInventory() => mode = ScreenMode.Play;

        static Rect Area(Rect r, float x, float y, float w, float h)
            => new(r.x + x * r.width, r.y + y * r.height, w * r.width, h * r.height);

        (string key, string title) GardenGoal()
        {
            if (chosen == 3) return ("action_fill", "Fill the can");
            return beds[chosen] switch
            {
                0 => ("action_dig", "Dig a hole"),
                1 => ("action_sow", "Plant a bean"),
                2 => ("action_cover", "Cover the bean"),
                3 when water == 0 => ("action_fill", "Fill up at the tap"),
                3 => ("action_water", "Water the soil"),
                4 or 5 => ("next_day", "Next day"),
                _ => ("action_harvest", "Harvest")
            };
        }

        (string key, string title) CurrentAction()
        {
            if (chosen == 3) return tool == Tool.Can ? ("action_fill", "Fill") : ("use", "Use");
            return tool switch
            {
                Tool.Trowel when beds[chosen] == 0 => ("action_dig", "Dig"),
                Tool.Trowel when beds[chosen] == 2 => ("action_cover", "Cover"),
                Tool.Seed when beds[chosen] == 1 => ("action_sow", "Plant"),
                Tool.Can when beds[chosen] == 3 => ("action_water", "Water"),
                Tool.Hand when beds[chosen] == 6 => ("action_harvest", "Harvest"),
                _ => ("use", "Use")
            };
        }

        void BuildPlanter(Vector3 p)
        {
            var planter = Group(cropGarden, "Sandstone planter", p);
            Box(planter, "Planter base",0,.112f,0,1.67f,.224f,1.22f,"AA8062");
            // Continuous boundary up to the actual soil top, including recessed stages.
            var boundary=planter.gameObject.AddComponent<BoxCollider>();
            boundary.center=Vector3.up*(GardenReach.BedTop*.5f);
            boundary.size=new Vector3(2*GardenReach.HalfWidth,GardenReach.BedTop,2*GardenReach.HalfDepth);
            string[] stone = { "E1C699", "CCAF86", "E9D4B1" };
            for (int row = 0; row < 2; row++)
            {
                float y = .061f + row * .113f;
                for (int column = 0; column < 6; column++)
                {
                    float x = (column - 2.5f) * .279f;
                    Box(planter, "Front stone", x, y, .609f, .267f, .104f, .074f, stone[(row + column) % 3]);
                    Box(planter, "Back stone", x, y, -.609f, .267f, .104f, .074f, stone[(row + column + 1) % 3]);
                }
                for (int column = 0; column < 4; column++)
                {
                    float z = (column - 1.5f) * .284f;
                    Box(planter, "Left stone", -.835f, y, z, .074f, .104f, .271f, stone[(row + column) % 3]);
                    Box(planter, "Right stone", .835f, y, z, .074f, .104f, .271f, stone[(row + column + 1) % 3]);
                }
            }
        }
    }
}
