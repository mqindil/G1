using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrowingStreet
{
    public static class CourtyardArt
    {
        static readonly Dictionary<string, Material> Materials = new();
        public static Color ColorOf(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return color;
        }

        public static Material Paint(string hex)
        {
            if (Materials.TryGetValue(hex, out Material material) && material) return material;
            var template = Resources.Load<Material>("Art/CourtyardLit");
            material = template ? new Material(template) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = hex;
            material.color = ColorOf(hex);
            material.SetFloat("_Smoothness", .14f);
            material.enableInstancing = true;
            Materials[hex] = material;
            return material;
        }

        public static Transform Shape(Transform parent, string label, PrimitiveType type, Vector3 p,
            Vector3 scale, string color, bool solid = false)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = label;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = p;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = Paint(color);
            item.layer = solid ? 0 : 2;
            if (!solid) item.GetComponent<Collider>().enabled = false;
            return item.transform;
        }

        public static Transform Box(Transform parent, string label, float x, float y, float z,
            float w, float h, float d, string color, bool solid = false)
            => Shape(parent, label, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(w, h, d), color, solid);

        public static Transform Ball(Transform parent, string label, Vector3 p, Vector3 scale, string color)
            => Shape(parent, label, PrimitiveType.Sphere, p, scale, color);

        public static Transform Group(Transform root, string name, Vector3 at)
        {
            var group = new GameObject(name).transform;
            group.SetParent(root, false);
            group.localPosition = at;
            return group;
        }

        public static void Build(Transform root)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ColorOf("DCEEF5");
            RenderSettings.ambientEquatorColor = ColorOf("A8C3AB") * .68f;
            RenderSettings.ambientGroundColor = ColorOf("B09672") * .65f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = ColorOf("BBDDDC");
            RenderSettings.fogStartDistance = 24;
            RenderSettings.fogEndDistance = 88;
            var light = new GameObject("Afternoon sunlight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = ColorOf("FFE2B0");
            light.intensity = 1.35f;
            RenderSettings.sun = light;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = .63f;
            light.transform.rotation = Quaternion.Euler(47, -35, 0);
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 23;
            QualitySettings.shadowCascades = 2;
            QualitySettings.antiAliasing = 2;

            Box(root, "Foundation", 0, -.25f, 4, 49, .5f, 42, "CDB695", true);
            Box(root, "Asphalt", 0, .015f, -6, 49, .03f, 5.8f, "797C76");
            for (int i = -9; i <= 9; i++)
                Box(root, "Road marking", i * 2.5f, .036f, -6, 1.05f, .01f, .09f, "E8D8AA");

            var random = new System.Random(633);
            string[] tiles = { "D7C7A9", "E3D2B2", "DCC9AA", "E7D6BB" };
            for (int row = 0; row < 9; row++)
                for (int col = -10; col < 10; col++)
                    Box(root, "Courtyard paving", col * 1.5f + (row % 2) * .75f, .02f, -2 + row * 1.25f,
                        1.485f, .03f, 1.237f, tiles[random.Next(4)]);
            for (int i = 0; i < 8; i++)
            {
                float x = -21 + i * 6;
                House(root, x, -14 - (i % 3) * .65f, 2 + (i % 3 == 0 ? 1 : 0), i);
            }
            for (int i = 0; i < 5; i++) Tree(root, new Vector3(-14 + i * 7, 0, -9.3f), 1 + i % 2 * .18f, i);
            Tree(root, new Vector3(-6.8f, 0, 2.8f), 1.3f, 21);
            Tree(root, new Vector3(7, 0, -.8f), 1.1f, 26);

            Box(root, "West boundary", -23, .63f, -2.85f, .45f, 1.26f, 28.75f, "DCBD99", true);
            Box(root, "East boundary", 23, .63f, -2.85f, .45f, 1.26f, 28.75f, "DCBD99", true);
            Box(root, "Far boundary", 0, .63f, -17, 46, 1.26f, .40f, "DCBD99", true);
            Box(root, "Garden wall", 0, .61f, 11.4f, 46, 1.22f, .45f, "DDBF9D", true);
            for (int i = -7; i <= 7; i++)
                Box(root, "Wall coping", i * 2.1f, 1.26f, 11.4f, 2.08f, .14f, .62f, "F0D8B3");
            for (int i = 0; i < 31; i++)
            {
                float x = -8.5f + i * .55f;
                foreach (int side in new[] {-1, 1})
                {
                    if (Mathf.Abs(x) < 4.5f) continue;
                    Flower(root, new Vector3(x, 0, side * 3.9f), i + side);
                }
            }
            var pergola = Group(root, "Bougainvillea pergola", new Vector3(5.5f, 0, 5));
            foreach (int side in new[] { -1, 1 })
                Box(pergola, "Cedar post", side * 1.35f, 1.23f, 0, .16f, 2.46f, .16f, "967053", true);
            for (int i = 0; i < 9; i++)
            {
                float x = -1.5f + i * .38f;
                Box(pergola, "Overhead trellis", x, 2.43f, 0, .12f, .12f, 1.22f, "AB815B");
                Ball(pergola, "Vine leaves", new Vector3(x, 2.61f + Mathf.Sin(i) * .1f, .1f),
                    new Vector3(.62f, .32f, .7f), i % 2 == 0 ? "658747" : "7D9B53");
                Ball(pergola, "Bougainvillea", new Vector3(x, 2.55f, .39f),
                    new Vector3(.31f, .19f, .25f), i % 2 == 0 ? "CC6888" : "ED9DAC");
            }
            for (int i = 0; i < 12; i++)
            {
                float x = -22 + i * 4;
                if (Mathf.Abs(x) > 11)
                    Box(root, "Far skyline", x, 2 + i % 4, -24, 3.9f, 5 + i % 4, 5, "C7B7A7");
            }

            AddGardenDetails(root);
            // Merge decorative world meshes by material while keeping physics and animated objects separate.
            StaticBatchingUtility.Combine(root.gameObject);
        }

        static void AddGardenDetails(Transform root)
        {
            var path = Group(root, "Clay path to the garden", new Vector3(0, 0, 6.4f));
            string[] clay = { "D2936E", "C78763", "DCA17D" };
            for (int row = 0; row < 4; row++)
                for (int col = -3; col <= 3; col++)
                    Box(path, "Terracotta paver", col * .46f, .043f, row * .66f, .435f, .031f, .63f,
                        clay[(row + col + 3) % clay.Length]);

            var bench = Group(root, "Garden bench", new Vector3(5.55f, 0, 5.66f));
            Box(bench, "Seat", 0, .51f, 0, 2.0f, .15f, .60f, "AB7950", true);
            Box(bench, "Backrest", 0, .85f, .29f, 2.0f, .31f, .085f, "B5845B", true);
            foreach (int side in new[] { -1, 1 })
                Box(bench, "Stone bench support", side * .75f, .25f, .015f, .25f, .5f, .51f, "D4B49C", true);

            var pots = Group(root, "Terracotta pots", new Vector3(-6.38f, 0, 4.13f));
            for (int i = 0; i < 3; i++)
            {
                float x = i * .64f;
                Shape(pots, "Clay planter", PrimitiveType.Cylinder, new Vector3(x, .17f, 0),
                    new Vector3(.43f, .17f, .43f), "B76D53", true);
                Shape(pots, "Glazed rim", PrimitiveType.Cylinder, new Vector3(x, .335f, 0),
                    new Vector3(.48f, .023f, .48f), "D78E70");
                Flower(pots, new Vector3(x, .33f, 0), i);
            }
        }

        static void House(Transform scene, float x, float z, int floors, int variant)
        {
            string[] palette = { "E5C398", "ECCCB6", "DACCA9", "ECD9B2" };
            string[] shutters = { "52857B", "5D8A83", "66816F", "819A8C" };
            var house = Group(scene, "Delta townhouse " + (variant + 1), new Vector3(x, 0, z));
            float h = floors * 2.45f;
            string plaster = palette[variant % 4], green = shutters[variant % 4];
            Box(house, "Plaster volume", 0, h / 2, 0, 5.3f, h, 4.0f, plaster, true);
            Box(house, "Cornice", 0, h, 0, 5.56f, .22f, 4.26f, "EEDDCA");
            Box(house, "Door", 0, .99f, 2.04f, 1.02f, 1.98f, .09f, green);
            Box(house, "Step", 0, .09f, 2.3f, 1.42f, .18f, .65f, "D0BB9D", true);
            for (int f = 0; f < floors; f++)
            {
                float y = f * 2.45f;
                if (f > 0) Box(house, "Storey trim", 0, y, 2.03f, 5.35f, .13f, .16f, "EEDDCA");
                for (int j = -1; j <= 1; j++)
                {
                    if (f == 0 && j == 0) continue;
                    float wx = j * 1.60f;
                    Box(house, "Window frame", wx, y + 1.38f, 2.06f, 1.03f, 1.20f, .11f, "F3E6CF");
                    Box(house, "Glazing", wx, y + 1.38f, 2.13f, .87f, 1.04f, .035f, "476E70");
                    Box(house, "Mullion", wx, y + 1.38f, 2.16f, .036f, 1.0f, .035f, "EAD9BF");
                    foreach (int side in new[] { -1, 1 })
                    {
                        Box(house, "Timber shutter", wx + side * .65f, y + 1.38f, 2.12f, .25f, 1.10f, .085f, green);
                        for (int slat = 0; slat < 5; slat++)
                            Box(house, "Shutter slat", wx + side * .65f, y + .98f + slat * .2f, 2.17f, .23f, .035f, .025f, "425E53");
                    }
                }
                if (f == 0) continue;
                Box(house, "Balcony slab", 0, y + .18f, 2.42f, 2.15f, .18f, .90f, "EAD5B7");
                Box(house, "Balcony rail", 0, y + .91f, 2.84f, 2.1f, .07f, .07f, green);
                for (int i = -4; i <= 4; i++)
                    Box(house, "Baluster", i * .25f, y + .57f, 2.84f, .042f, .66f, .042f, green);
                Flower(house, new Vector3(.68f, y + .28f, 2.52f), variant + f);
            }
        }

        static void Tree(Transform root, Vector3 at, float size, int salt)
        {
            var trunk = Shape(root, "Citrus trunk", PrimitiveType.Cylinder, at + Vector3.up * 1.05f * size,
                new Vector3(.26f, 1.05f, .26f) * size, "89634C", true);
            trunk.localRotation = Quaternion.Euler(0, 0, -4);
            string[] tones = { "547B42", "749A51", "84A961", "678B49" };
            for (int i = 0; i < 12; i++)
            {
                float a = i * 2.4f + salt, r = i == 0 ? 0 : .82f * size;
                var leaf = at + new Vector3(Mathf.Cos(a) * r, (2.57f + Mathf.Sin(i * 1.9f) * .34f) * size, Mathf.Sin(a) * r);
                Ball(root, "Citrus leaves", leaf, new Vector3(1.55f, 1.32f, 1.4f) * size, tones[i % 4]);
                if (i % 2 == 0)
                    Ball(root, "Orange", leaf - Vector3.up * (.61f * size), Vector3.one * (.18f * size), "ECAE50");
            }
        }

        static void Flower(Transform root, Vector3 at, int variant)
        {
            Ball(root, "Low foliage", at + Vector3.up * .15f, new Vector3(.53f, .32f, .40f), "73945A");
            string[] colors = { "D8809E", "F2BF60", "ECA0A2" };
            for (int j = 0; j < 3; j++)
                Ball(root, "Bloom", at + new Vector3((j - 1) * .12f, .30f + (j % 2) * .05f, -.04f),
                    new Vector3(.115f, .073f, .115f), colors[Mathf.Abs(variant + j) % 3]);
        }
    }
}
