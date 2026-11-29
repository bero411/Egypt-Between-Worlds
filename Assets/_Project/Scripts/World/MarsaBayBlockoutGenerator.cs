using UnityEngine;

namespace EgyptBetweenWorlds.World
{
    /// <summary>
    /// Generates a lightweight 400m-class city blockout for early systems testing.
    /// All geometry is primitive placeholder art; replace it with authored modular assets.
    /// </summary>
    public sealed class MarsaBayBlockoutGenerator : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField, Range(2, 6)] private int blocksPerSide = 4;
        [SerializeField, Min(30f)] private float blockSize = 72f;
        [SerializeField, Min(8f)] private float roadWidth = 18f;
        [SerializeField] private int randomSeed = 411;
        [SerializeField] private bool generateOnStart = true;

        [Header("Coast")]
        [SerializeField, Min(10f)] private float beachDepth = 32f;
        [SerializeField, Min(20f)] private float seaDepth = 100f;

        private Transform generatedRoot;
        private Material roadMaterial;
        private Material sidewalkMaterial;
        private Material sandMaterial;
        private Material seaMaterial;
        private Material[] buildingMaterials;

        private float CitySize => blocksPerSide * blockSize + (blocksPerSide + 1) * roadWidth;

        private void Start()
        {
            if (generateOnStart)
                Generate();
        }

        [ContextMenu("Generate Marsa Bay Blockout")]
        public void Generate()
        {
            ClearGenerated();
            CreateMaterials();

            GameObject root = new GameObject("Generated_MarsaBay_Blockout");
            generatedRoot = root.transform;
            generatedRoot.SetParent(transform, false);

            float citySize = CitySize;
            CreateCube("Ground", new Vector3(citySize * 0.5f, -0.6f, citySize * 0.5f),
                new Vector3(citySize + 100f, 1f, citySize + beachDepth + seaDepth), sidewalkMaterial);

            BuildRoadGrid(citySize);
            BuildBlocks();
            BuildCoast(citySize);
        }

        private void BuildRoadGrid(float citySize)
        {
            for (int i = 0; i <= blocksPerSide; i++)
            {
                float lane = roadWidth * 0.5f + i * (blockSize + roadWidth);
                CreateCube("Road_EastWest_" + i,
                    new Vector3(citySize * 0.5f, -0.05f, lane),
                    new Vector3(citySize, 0.2f, roadWidth), roadMaterial);
                CreateCube("Road_NorthSouth_" + i,
                    new Vector3(lane, -0.04f, citySize * 0.5f),
                    new Vector3(roadWidth, 0.22f, citySize), roadMaterial);
            }
        }

        private void BuildBlocks()
        {
            Random.State oldState = Random.state;
            Random.InitState(randomSeed);

            for (int x = 0; x < blocksPerSide; x++)
            {
                for (int z = 0; z < blocksPerSide; z++)
                {
                    float originX = roadWidth + x * (blockSize + roadWidth);
                    float originZ = roadWidth + z * (blockSize + roadWidth);
                    BuildBlock(originX, originZ, x, z);
                }
            }

            Random.state = oldState;
        }

        private void BuildBlock(float originX, float originZ, int gridX, int gridZ)
        {
            float half = blockSize * 0.5f;
            CreateCube("Block_Sidewalk",
                new Vector3(originX + half, 0.02f, originZ + half),
                new Vector3(blockSize - 2f, 0.3f, blockSize - 2f), sidewalkMaterial);

            int district = GetDistrict(gridX, gridZ);
            float[] heights = district switch
            {
                0 => new[] { 18f, 28f, 38f, 24f }, // Urban centre
                1 => new[] { 12f, 18f, 26f, 16f }, // Coastal city
                2 => new[] { 8f, 12f, 10f, 15f },  // Historic quarter
                _ => new[] { 16f, 22f, 14f, 26f }  // Industrial edge
            };

            float offset = blockSize * 0.27f;
            Vector2[] positions =
            {
                new Vector2(originX + offset, originZ + offset),
                new Vector2(originX + blockSize - offset, originZ + offset),
                new Vector2(originX + offset, originZ + blockSize - offset),
                new Vector2(originX + blockSize - offset, originZ + blockSize - offset)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                float width = Random.Range(17f, 23f);
                float depth = Random.Range(16f, 22f);
                float height = heights[i] * Random.Range(0.85f, 1.2f);
                Material facade = buildingMaterials[district];
                CreateCube("Building_" + gridX + "_" + gridZ + "_" + i,
                    new Vector3(positions[i].x, height * 0.5f, positions[i].y),
                    new Vector3(width, height, depth), facade);
            }
        }

        private int GetDistrict(int x, int z)
        {
            // A readable first-pass zoning pattern, not a final authored map.
            if (z == blocksPerSide - 1) return 1; // waterfront edge
            if (x == 0 && z == 0) return 2;       // historic quarter
            if (x == blocksPerSide - 1 && z == 0) return 3;
            return 0;
        }

        private void BuildCoast(float citySize)
        {
            float promenadeZ = citySize + 8f;
            CreateCube("Corniche_Promenade",
                new Vector3(citySize * 0.5f, 0.12f, promenadeZ),
                new Vector3(citySize, 0.25f, 12f), sidewalkMaterial);

            float beachCentre = citySize + 12f + beachDepth * 0.5f;
            CreateCube("Coastal_Beach",
                new Vector3(citySize * 0.5f, -0.1f, beachCentre),
                new Vector3(citySize, 0.2f, beachDepth), sandMaterial);

            float seaCentre = citySize + 12f + beachDepth + seaDepth * 0.5f;
            CreateCube("Coastal_Water_Blockout",
                new Vector3(citySize * 0.5f, -0.35f, seaCentre),
                new Vector3(citySize + 100f, 0.3f, seaDepth), seaMaterial);
        }

        private void CreateMaterials()
        {
            roadMaterial = MakeMaterial(new Color(0.16f, 0.17f, 0.18f));
            sidewalkMaterial = MakeMaterial(new Color(0.62f, 0.59f, 0.51f));
            sandMaterial = MakeMaterial(new Color(0.78f, 0.68f, 0.48f));
            seaMaterial = MakeMaterial(new Color(0.08f, 0.34f, 0.48f));
            buildingMaterials = new[]
            {
                MakeMaterial(new Color(0.72f, 0.65f, 0.54f)),
                MakeMaterial(new Color(0.83f, 0.76f, 0.64f)),
                MakeMaterial(new Color(0.59f, 0.53f, 0.45f)),
                MakeMaterial(new Color(0.48f, 0.49f, 0.47f))
            };
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private void CreateCube(string objectName, Vector3 position, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = objectName;
            cube.transform.SetParent(generatedRoot, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
        }

        private void ClearGenerated()
        {
            Transform old = transform.Find("Generated_MarsaBay_Blockout");
            if (old != null)
            {
                if (Application.isPlaying) Destroy(old.gameObject);
                else DestroyImmediate(old.gameObject);
            }

            generatedRoot = null;
        }

        private void OnDestroy()
        {
            DestroyMaterial(roadMaterial);
            DestroyMaterial(sidewalkMaterial);
            DestroyMaterial(sandMaterial);
            DestroyMaterial(seaMaterial);

            if (buildingMaterials == null) return;
            foreach (Material material in buildingMaterials)
                DestroyMaterial(material);
        }

        private static void DestroyMaterial(Material material)
        {
            if (material == null) return;
            if (Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
    }
}
