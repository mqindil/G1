using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        const string CompletedKey = "street.completedStages";
        const string LanguageKey = "street.language";
        static readonly string[] LevelNames =
        {
            "Plant a seed", "Water and harvest", "Pack a lunchbox", "Compost food scraps",
            "Repair a toy", "Donate a toy", "Save water", "Save electricity",
            "Save seeds", "Exchange seeds"
        };
        static readonly Vector2[] MapPositions =
        {
            new(.84f,.417f), new(.70f,.417f), new(.54f,.395f), new(.37f,.395f), new(.20f,.407f),
            new(.20f,.725f), new(.37f,.725f), new(.53f,.725f), new(.68f,.725f), new(.83f,.725f)
        };
        static readonly string[] ToolKeys = { "trowel", "seeds", "can", "hand" };
        static readonly string[] ToolNames = { "Trowel", "Seeds", "Can", "Hand" };
        Texture2D lobbyArt, mapArt, bagArt;
        Texture2D[] toolImages;
        Texture2D mapLocked, mapComplete, glass;
        int finishedStages, selectedStage;
        Tool bagChoice;
        int CurrentStage => Mathf.Min(finishedStages, 1);
        bool GardenComplete => finishedStages == 2;
        Color Ivory => ColorOf("FFF3D7");

        void LoadAdventure()
        {
            lobbyArt = Resources.Load<Texture2D>("Art/Lobby");
            mapArt = Resources.Load<Texture2D>("Art/LevelMap");
            bagArt = Resources.Load<Texture2D>("Art/Bag");
            toolImages = new Texture2D[ToolNames.Length];
            for (int i = 0; i < toolImages.Length; i++)
                toolImages[i] = MakeToolIcon((Tool)i);
            mapLocked = Solid("40625D");
            mapComplete = Solid("498456");
            glass = Solid("123A32");
            int legacy = PlayerPrefs.GetInt("harvest") > 0 ? 2 : 0;
            for (int i = 0; i < Beds.Length; i++)
                if (PlayerPrefs.GetInt("bed" + i) >= 3) legacy = Mathf.Max(1, legacy);
            finishedStages = Mathf.Clamp(PlayerPrefs.GetInt(CompletedKey, legacy), 0, 2);
            if (PlayerPrefs.HasKey(LanguageKey))
            {
                arabic = PlayerPrefs.GetInt(LanguageKey) == 1;
                mode = ScreenMode.Home;
            }
        }

        void SetLanguage(bool useArabic)
        {
            arabic = useArabic;
            PlayerPrefs.SetInt(LanguageKey, arabic ? 1 : 0);
            PlayerPrefs.Save();
            Home();
        }

        void OpenMap()
        {
            selectedStage = CurrentStage;
            mode = ScreenMode.Map;
        }

        void OpenInventory()
        {
            if (mode != ScreenMode.Play || busy) return;
            ResetStick();
            lookFinger = -1;
            bagChoice = tool;
            mode = ScreenMode.Inventory;
        }

        void EquipFromBag()
        {
            Equip(bagChoice);
            CloseInventory();
        }

        void CloseInventory() => mode = ScreenMode.Play;

        static Rect Area(Rect r, float x, float y, float w, float h)
            => new(r.x + x * r.width, r.y + y * r.height, w * r.width, h * r.height);

        void Backdrop(Texture2D art)
        {
            Rect screen = new(0, 0, Screen.width, Screen.height);
            GUI.DrawTexture(screen, panel);
            if (art) GUI.DrawTexture(screen, art, ScaleMode.ScaleAndCrop);
        }

        void Glass(Rect r, float opacity = .92f)
        {
            GUI.color = new Color(1, 1, 1, opacity);
            GUI.DrawTexture(r, glass);
            GUI.color = Color.white;
        }

        void DrawLobby(Rect r, int font)
        {
            Backdrop(lobbyArt ? lobbyArt : cover);
            Rect profile = Area(r, .016f, .04f, .25f, .27f);
            Glass(profile);
            DrawText(Area(profile, .05f, .02f, .9f, .34f), "hamza", "Hamza", font + 8, Ivory);
            DrawText(Area(profile, .06f, .36f, .88f, .23f), GardenComplete ? "garden_complete" : "level" + (CurrentStage + 1),
                GardenComplete ? "Garden complete" : $"Level {CurrentStage + 1}", font, Ivory);
            Rect track = Area(profile, .12f, .66f, .76f, .055f);
            GUI.DrawTexture(track, muted);
            GUI.DrawTexture(new Rect(track.x, track.y, track.width * finishedStages / 10f, track.height), gold);
            DrawText(Area(profile, .08f, .74f, .84f, .21f), null, $"{finishedStages} / 10", font, Ivory);

            Rect right = Area(r, .715f, .4f, .27f, .31f);
            Glass(right);
            DrawText(Area(right, .04f, .03f, .92f, .25f), "collection", "My collection", font + 2, Ivory);
            DrawCollectionItem(Area(right, .04f, .31f, .44f, .64f), Tool.Seed, PlayerPrefs.GetInt("seeds", 3));
            DrawCollectionItem(Area(right, .52f, .31f, .44f, .64f), Tool.Can, 1);
            Button(Area(r, .73f, .03f, .25f, .10f), "language", "Language", ChooseLanguage);
            Button(Area(r, .013f, .85f, .185f, .12f), "level_map", "Level map", OpenMap);
            Button(Area(r, .21f, .85f, .185f, .12f), "duel", "Two-player", StartDuel);
            Rect play = Area(r, .715f, .74f, .27f, .23f);
            Glass(play);
            DrawText(Area(play, .05f, .03f, .90f, .34f), GardenComplete ? "garden_complete" : "stage" + (CurrentStage + 1),
                GardenComplete ? "Garden complete" : LevelNames[CurrentStage], font, Ivory);
            Button(Area(play, .04f, .41f, .92f, .53f), GardenComplete ? "free_garden" : finishedStages == 0 ? "begin_adventure" : "resume_adventure",
                GardenComplete ? "Free garden" : finishedStages == 0 ? "Start adventure" : "Continue", StartGarden, true);
        }

        void DrawCollectionItem(Rect rect, Tool item, int count)
        {
            GUI.DrawTexture(rect, muted);
            DrawTool(Area(rect, .07f, .04f, .86f, .69f), item);
            DrawText(Area(rect, .06f, .72f, .88f, .25f), null, count.ToString(), 18, Ivory);
        }

        // Draw consistent tool symbols into transparent textures once at startup.
        static Texture2D MakeToolIcon(Tool tool)
        {
            const int size = 64;
            var pixels = new Color32[size * size];

            void Stroke(float x1, float y1, float x2, float y2, float radius, string hex)
            {
                var from = new Vector2(x1, y1);
                var delta = new Vector2(x2, y2) - from;
                float length = delta.sqrMagnitude;
                Color32 color = ColorOf(hex);
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        var offset = new Vector2(x + .5f, y + .5f) - from;
                        float t = length > 0 ? Mathf.Clamp01(Vector2.Dot(offset, delta) / length) : 0;
                        byte alpha = (byte)(255 * Mathf.Clamp01(radius + .6f - (offset - t * delta).magnitude));
                        if (alpha == 0) continue;
                        int index = y * size + x;
                        if (alpha >= pixels[index].a)
                            pixels[index] = new Color32(color.r, color.g, color.b, alpha);
                    }
            }

            switch (tool)
            {
                case Tool.Trowel:
                    Stroke(18, 15, 31, 30, 10, "416568");
                    Stroke(18, 16, 30, 29, 7, "CDE3DC");
                    Stroke(30, 29, 40, 40, 4, "839F9B");
                    Stroke(39, 39, 51, 51, 6, "684434");
                    Stroke(41, 41, 51, 51, 3.5f, "C88A55");
                    break;
                case Tool.Seed:
                    Stroke(15, 19, 22, 24, 9, "8F5339");
                    Stroke(33, 14, 43, 20, 9, "8F5339");
                    Stroke(29, 41, 38, 46, 9, "8F5339");
                    Stroke(16, 22, 22, 26, 6, "F4D7A0");
                    Stroke(34, 17, 42, 22, 6, "F0BD80");
                    Stroke(30, 43, 37, 48, 6, "F4D7A0");
                    break;
                case Tool.Can:
                    Stroke(42, 29, 51, 41, 3, "426B66");
                    Stroke(51, 41, 42, 46, 3, "426B66");
                    Stroke(17, 30, 8, 45, 4, "547C76");
                    Stroke(7, 46, 14, 49, 4, "A3C7B1");
                    Stroke(24, 24, 36, 24, 13, "426B66");
                    Stroke(23, 27, 36, 27, 10, "88B6A0");
                    Stroke(25, 38, 34, 38, 3, "D5E5C7");
                    break;
                case Tool.Hand:
                    Stroke(29, 16, 34, 32, 12, "AD6A4E");
                    Stroke(23, 27, 12, 36, 5, "AD6A4E");
                    Stroke(24, 33, 22, 48, 4.5f, "D99D73");
                    Stroke(31, 35, 30, 54, 4.5f, "E7B184");
                    Stroke(38, 35, 38, 52, 4.5f, "E7B184");
                    Stroke(44, 32, 46, 45, 4.5f, "D99D73");
                    Stroke(29, 17, 34, 33, 9, "E7B184");
                    Stroke(22, 28, 13, 36, 3.5f, "E7B184");
                    break;
            }
            var icon = new Texture2D(size, size, TextureFormat.RGBA32, false);
            icon.name = tool + " transparent icon";
            icon.wrapMode = TextureWrapMode.Clamp;
            icon.SetPixels32(pixels);
            icon.Apply(false, true);
            return icon;
        }

        void DrawTool(Rect r, Tool item)
        {
            int i = (int)item;
            if (toolImages[i]) GUI.DrawTexture(r, toolImages[i], ScaleMode.ScaleToFit);
            else DrawText(r, ToolKeys[i], ToolNames[i], 18, Ivory);
        }

        void DrawLevelMap(Rect r, int font)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), panel);
            float width = Mathf.Min(r.width, r.height * 16 / 9f);
            Rect board = new(r.center.x - width / 2, r.y, width, r.height);
            if (mapArt) GUI.DrawTexture(board, mapArt, ScaleMode.StretchToFill);
            Rect header = Area(board, 0, 0, 1, .14f);
            Glass(header);
            Button(Area(header, .015f, .12f, .15f, .77f), "back_ui", "Back", Home);
            DrawText(Area(header, .27f, .02f, .46f, .94f), "level_map", "Level map", font + 9, Ivory);
            DrawText(Area(header, .79f, .05f, .18f, .88f), null, $"{finishedStages} / 10", font + 3, Ivory);

            float pinSize = Mathf.Clamp(board.height * .10f, 24, 60);
            Vector2 previous = Vector2.zero;
            for (int i = 0; i < MapPositions.Length; i++)
            {
                Vector2 p = board.position + Vector2.Scale(MapPositions[i], board.size);
                if (i > 0)
                {
                    Texture2D trail = i <= finishedStages ? gold : mapLocked;
                    int dots = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(previous, p) / 12));
                    for (int j = 0; j < dots; j++)
                    {
                        Vector2 dot = Vector2.Lerp(previous, p, j / (float)dots);
                        GUI.DrawTexture(new Rect(dot.x - 2, dot.y - 2, 4, 4), trail);
                    }
                }
                previous = p;
            }
            for (int i = 0; i < MapPositions.Length; i++)
            {
                int index = i;
                Vector2 p = board.position + Vector2.Scale(MapPositions[i], board.size);
                Rect pin = new(p.x - pinSize / 2, p.y - pinSize / 2, pinSize, pinSize);
                bool current = !GardenComplete && i == CurrentStage;
                Texture2D color = i < finishedStages ? mapComplete : current ? gold : mapLocked;
                if (i == selectedStage)
                    GUI.DrawTexture(new Rect(pin.x - 3, pin.y - 3, pin.width + 6, pin.height + 6), gold);
                Button(pin, null, (i + 1).ToString(), () => selectedStage = index, current, 10 + i, color);
            }

            Rect footer = Area(board, 0, .855f, 1, .145f);
            Glass(footer);
            DrawText(Area(footer, .31f, .06f, .66f, .88f), "stage" + (selectedStage + 1), LevelNames[selectedStage], font + 4, Ivory);
            Rect action = Area(footer, .025f, .14f, .25f, .72f);
            if (selectedStage == CurrentStage)
                Button(action, GardenComplete ? "free_garden" : "play_stage",
                    GardenComplete ? "Free garden" : "Play", StartGarden, true);
            else
                DrawText(action, selectedStage < finishedStages ? "stage_done" : "stage_locked",
                    selectedStage < finishedStages ? "Completed" : "Locked", font, Ivory);
        }

        void DrawInventory(Rect r, int font)
        {
            Glass(new Rect(0, 0, Screen.width, Screen.height), .74f);
            if (bagArt) GUI.DrawTexture(Area(r, .025f, .18f, .42f, .76f), bagArt, ScaleMode.ScaleAndCrop);
            Rect box = Area(r, .47f, .06f, .51f, .88f);
            Glass(box);
            Button(Area(r, .025f, .045f, .16f, .11f), "back_ui", "Back", CloseInventory);
            DrawText(Area(box, .06f, .02f, .88f, .15f), "inventory", "Backpack", font + 10, Ivory);
            for (int i = 0; i < ToolNames.Length; i++)
            {
                var item = (Tool)i;
                Rect cell = Area(box, .045f + i * .232f, .20f, .21f, .35f);
                Button(cell, null, "", () => bagChoice = item, bagChoice == item);
                DrawTool(Area(cell, .05f, .06f, .90f, .64f), item);
                DrawText(Area(cell, .03f, .74f, .94f, .24f), ToolKeys[i], ToolNames[i], font - 1,
                    bagChoice == item ? ColorOf("35291A") : Ivory);
            }

            int index = (int)bagChoice;
            Rect detail = Area(box, .09f, .57f, .82f, .16f);
            DrawText(Area(detail, .29f, 0, .57f, 1), ToolKeys[index], ToolNames[index], font, Ivory);
            string amount = bagChoice == Tool.Can ? $"{water} / 3" : bagChoice == Tool.Seed ? seeds.ToString() : "";
            DrawText(Area(detail, 0, 0, .28f, 1), null, amount, font, Ivory);
            Button(Area(box, .11f, .77f, .78f, .16f), "equip_tool", "Equip", EquipFromBag, true);
        }

        (string key, string title) GardenGoal()
        {
            if (chosen == 3) return ("action_fill", "Fill watering can");
            return beds[chosen] switch
            {
                0 => ("action_dig", "Dig"),
                1 => ("action_sow", "Plant"),
                2 => ("action_cover", "Cover"),
                3 => ("action_water", "Water"),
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
            var planter = Group(transform, "Sandstone planter", p);
            Box(planter, "Planter collision", 0, .112f, 0, 1.67f, .224f, 1.22f, "AA8062", true);
            string[] stone = { "B88D6C", "A67C5D", "CBA381" };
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
