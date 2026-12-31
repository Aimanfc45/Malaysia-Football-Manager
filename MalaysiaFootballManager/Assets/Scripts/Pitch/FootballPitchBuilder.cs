using UnityEngine;

namespace MalaysiaFootballManager.Pitch
{
    /// <summary>
    /// Builds a simple FIFA-sized 3D pitch for Phase 1 presentation.
    /// Match simulation is intentionally left for a later phase.
    /// </summary>
    public sealed class FootballPitchBuilder : MonoBehaviour
    {
        public const float PitchLength = 105f;
        public const float PitchWidth = 68f;

        [SerializeField] bool buildOnAwake = true;

        Transform pitchRoot;

        void Awake()
        {
            if (buildOnAwake)
            {
                Build();
            }
        }

        public void Build()
        {
            if (pitchRoot != null)
            {
                return;
            }

            pitchRoot = new GameObject("PitchRoot").transform;
            pitchRoot.SetParent(transform, false);

            var grassDark = CreateLit("GrassDark", new Color(0.12f, 0.38f, 0.16f), 0.18f);
            var grassLight = CreateLit("GrassLight", new Color(0.18f, 0.48f, 0.20f), 0.16f);
            var runoff = CreateLit("Runoff", new Color(0.22f, 0.34f, 0.16f), 0.22f);
            var line = CreateLit("PitchLine", new Color(0.93f, 0.95f, 0.92f), 0.35f);
            var post = CreateLit("GoalPost", Color.white, 0.55f);
            var net = CreateLit("GoalNet", new Color(0.85f, 0.88f, 0.9f, 0.55f), 0.2f);
            var wood = CreateLit("VillageWood", new Color(0.38f, 0.24f, 0.12f), 0.25f);
            var metal = CreateLit("FloodMetal", new Color(0.45f, 0.47f, 0.5f), 0.7f);
            var soil = CreateLit("TouchlineSoil", new Color(0.33f, 0.26f, 0.16f), 0.12f);

            CreateBox("Surround", pitchRoot, new Vector3(0f, -0.06f, 0f), new Vector3(PitchLength + 18f, 0.1f, PitchWidth + 16f), runoff);
            CreateBox("TouchlineApron", pitchRoot, new Vector3(0f, -0.02f, 0f), new Vector3(PitchLength + 8f, 0.04f, PitchWidth + 8f), soil);

            const int stripes = 12;
            float stripeWidth = PitchLength / stripes;
            for (int i = 0; i < stripes; i++)
            {
                float x = -PitchLength * 0.5f + stripeWidth * (i + 0.5f);
                var mat = i % 2 == 0 ? grassDark : grassLight;
                CreateBox($"GrassStripe_{i}", pitchRoot, new Vector3(x, 0f, 0f), new Vector3(stripeWidth + 0.02f, 0.05f, PitchWidth), mat);
            }

            BuildMarkings(line);
            BuildGoal(new Vector3(-PitchLength * 0.5f, 0f, 0f), -1f, post, net);
            BuildGoal(new Vector3(PitchLength * 0.5f, 0f, 0f), 1f, post, net);
            BuildCornerFlags();
            BuildVillageSideline(wood);
            BuildFloodlights(metal);
        }

        void BuildMarkings(Material line)
        {
            float hl = PitchLength * 0.5f;
            float hw = PitchWidth * 0.5f;
            const float t = 0.12f;
            const float y = 0.03f;

            CreateBox("TouchlineNorth", pitchRoot, new Vector3(0f, y, hw), new Vector3(PitchLength, 0.02f, t), line);
            CreateBox("TouchlineSouth", pitchRoot, new Vector3(0f, y, -hw), new Vector3(PitchLength, 0.02f, t), line);
            CreateBox("GoalLineWest", pitchRoot, new Vector3(-hl, y, 0f), new Vector3(t, 0.02f, PitchWidth), line);
            CreateBox("GoalLineEast", pitchRoot, new Vector3(hl, y, 0f), new Vector3(t, 0.02f, PitchWidth), line);
            CreateBox("Halfway", pitchRoot, new Vector3(0f, y, 0f), new Vector3(t, 0.02f, PitchWidth), line);

            CreateCircle("CenterCircle", pitchRoot, Vector3.zero, 9.15f, t, line);
            CreateBox("CenterSpot", pitchRoot, new Vector3(0f, y, 0f), new Vector3(0.28f, 0.02f, 0.28f), line);

            BuildPenaltyArea(-1f, line, y, t);
            BuildPenaltyArea(1f, line, y, t);
        }

        void BuildPenaltyArea(float side, Material line, float y, float t)
        {
            float hl = PitchLength * 0.5f;
            float boxDepth = 16.5f;
            float boxWidth = 40.32f;
            float sixDepth = 5.5f;
            float sixWidth = 18.32f;
            float goalX = side * hl;
            float boxCenterX = goalX - side * (boxDepth * 0.5f);
            float sixCenterX = goalX - side * (sixDepth * 0.5f);

            CreateBox($"PenaltyBox_{side}", pitchRoot, new Vector3(boxCenterX, y, boxWidth * 0.5f), new Vector3(boxDepth, 0.02f, t), line);
            CreateBox($"PenaltyBoxB_{side}", pitchRoot, new Vector3(boxCenterX, y, -boxWidth * 0.5f), new Vector3(boxDepth, 0.02f, t), line);
            CreateBox($"PenaltyFront_{side}", pitchRoot, new Vector3(goalX - side * boxDepth, y, 0f), new Vector3(t, 0.02f, boxWidth), line);

            CreateBox($"SixYard_{side}", pitchRoot, new Vector3(sixCenterX, y, sixWidth * 0.5f), new Vector3(sixDepth, 0.02f, t), line);
            CreateBox($"SixYardB_{side}", pitchRoot, new Vector3(sixCenterX, y, -sixWidth * 0.5f), new Vector3(sixDepth, 0.02f, t), line);
            CreateBox($"SixYardFront_{side}", pitchRoot, new Vector3(goalX - side * sixDepth, y, 0f), new Vector3(t, 0.02f, sixWidth), line);

            CreateBox($"PenaltySpot_{side}", pitchRoot, new Vector3(goalX - side * 11f, y, 0f), new Vector3(0.28f, 0.02f, 0.28f), line);
        }

        void BuildGoal(Vector3 goalLineCenter, float facing, Material post, Material net)
        {
            var goal = new GameObject(facing < 0f ? "GoalWest" : "GoalEast").transform;
            goal.SetParent(pitchRoot, false);
            goal.position = goalLineCenter;

            const float width = 7.32f;
            const float height = 2.44f;
            const float postT = 0.12f;
            float back = facing * 2.0f;

            CreateBox("PostL", goal, new Vector3(0f, height * 0.5f, width * 0.5f), new Vector3(postT, height, postT), post);
            CreateBox("PostR", goal, new Vector3(0f, height * 0.5f, -width * 0.5f), new Vector3(postT, height, postT), post);
            CreateBox("Crossbar", goal, new Vector3(0f, height, 0f), new Vector3(postT, postT, width + postT), post);
            CreateBox("NetBack", goal, new Vector3(back, height * 0.5f, 0f), new Vector3(0.04f, height, width), net);
            CreateBox("NetTop", goal, new Vector3(back * 0.5f, height, 0f), new Vector3(Mathf.Abs(back), 0.04f, width), net);
        }

        void BuildCornerFlags()
        {
            float hl = PitchLength * 0.5f;
            float hw = PitchWidth * 0.5f;
            var pole = CreateLit("FlagPole", new Color(0.9f, 0.9f, 0.88f), 0.4f);
            var flag = CreateLit("FlagCloth", new Color(0.82f, 0.12f, 0.14f), 0.3f);
            Vector3[] corners =
            {
                new Vector3(-hl, 0f, hw),
                new Vector3(-hl, 0f, -hw),
                new Vector3(hl, 0f, hw),
                new Vector3(hl, 0f, -hw)
            };

            for (int i = 0; i < corners.Length; i++)
            {
                var root = new GameObject($"CornerFlag_{i}").transform;
                root.SetParent(pitchRoot, false);
                root.position = corners[i];
                CreateBox("Pole", root, new Vector3(0f, 0.75f, 0f), new Vector3(0.05f, 1.5f, 0.05f), pole);
                CreateBox("Flag", root, new Vector3(0.28f, 1.35f, 0f), new Vector3(0.5f, 0.28f, 0.02f), flag);
            }
        }

        void BuildVillageSideline(Material wood)
        {
            CreateBox("BenchNear", pitchRoot, new Vector3(-8f, 0.28f, PitchWidth * 0.5f + 4.2f), new Vector3(6.5f, 0.12f, 0.45f), wood);
            CreateBox("BenchNearLegA", pitchRoot, new Vector3(-10.6f, 0.14f, PitchWidth * 0.5f + 4.2f), new Vector3(0.12f, 0.28f, 0.4f), wood);
            CreateBox("BenchNearLegB", pitchRoot, new Vector3(-5.4f, 0.14f, PitchWidth * 0.5f + 4.2f), new Vector3(0.12f, 0.28f, 0.4f), wood);
            CreateBox("BenchFar", pitchRoot, new Vector3(10f, 0.28f, -(PitchWidth * 0.5f + 4.2f)), new Vector3(6.5f, 0.12f, 0.45f), wood);
        }

        void BuildFloodlights(Material metal)
        {
            Vector3[] bases =
            {
                new Vector3(-PitchLength * 0.42f, 0f, PitchWidth * 0.5f + 7.5f),
                new Vector3(PitchLength * 0.42f, 0f, PitchWidth * 0.5f + 7.5f),
                new Vector3(-PitchLength * 0.42f, 0f, -(PitchWidth * 0.5f + 7.5f)),
                new Vector3(PitchLength * 0.42f, 0f, -(PitchWidth * 0.5f + 7.5f))
            };

            for (int i = 0; i < bases.Length; i++)
            {
                var pole = new GameObject($"Floodlight_{i}").transform;
                pole.SetParent(pitchRoot, false);
                pole.position = bases[i];
                CreateBox("Mast", pole, new Vector3(0f, 8f, 0f), new Vector3(0.28f, 16f, 0.28f), metal);
                CreateBox("Head", pole, new Vector3(0f, 16.1f, 0f), new Vector3(2.2f, 0.35f, 1.1f), metal);

                var lightGo = new GameObject("Spot");
                lightGo.transform.SetParent(pole, false);
                lightGo.transform.localPosition = new Vector3(0f, 15.8f, 0f);
                lightGo.transform.LookAt(new Vector3(0f, 0f, 0f));
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Spot;
                light.color = new Color(1f, 0.96f, 0.88f);
                light.intensity = 18f;
                light.range = 70f;
                light.spotAngle = 78f;
                light.innerSpotAngle = 50f;
                light.shadows = LightShadows.Soft;
            }
        }

        static void CreateCircle(string name, Transform parent, Vector3 center, float radius, float thickness, Material material)
        {
            const int segments = 48;
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            for (int i = 0; i < segments; i++)
            {
                float a0 = (i / (float)segments) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                Vector3 p0 = center + new Vector3(Mathf.Cos(a0) * radius, 0.03f, Mathf.Sin(a0) * radius);
                Vector3 p1 = center + new Vector3(Mathf.Cos(a1) * radius, 0.03f, Mathf.Sin(a1) * radius);
                Vector3 mid = (p0 + p1) * 0.5f;
                Vector3 delta = p1 - p0;
                var seg = CreateBox($"Seg_{i}", root, mid, new Vector3(delta.magnitude, 0.02f, thickness), material);
                seg.transform.rotation = Quaternion.LookRotation(Vector3.up, delta.normalized) * Quaternion.Euler(90f, 0f, 0f);
                seg.transform.Rotate(0f, 90f, 0f, Space.Self);
            }
        }

        static GameObject CreateBox(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            return go;
        }

        static Material CreateLit(string name, Color color, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else
            {
                material.color = color;
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (color.a < 0.99f && material.HasProperty("_Surface"))
            {
                material.SetFloat("_Surface", 1f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = 3000;
            }

            return material;
        }
    }
}
