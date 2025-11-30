using UnityEngine;

/// <summary>
/// Advanced Procedural Terrain Generator
/// Implements multiple noise techniques including:
/// - Perlin, Simplex, and Worley noise
/// - Fractal/Octave noise (fBm)
/// - Voronoi-based segmentation
/// - Height-based texturing
/// - Domain warping
/// - Multiple noise layer composition
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralTerrainGenerator : MonoBehaviour
{
    [Header("Terrain Dimensions")]
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 256;
    [SerializeField] private float scale = 20f;
    [SerializeField] private float heightMultiplier = 10f;
    [SerializeField] private AnimationCurve heightCurve = AnimationCurve.Linear(0, 0, 1, 1);

    [Header("Generation Settings")]
    [SerializeField] private int seed = 0;
    [SerializeField] private Vector2 offset = Vector2.zero;
    [SerializeField] private bool autoUpdate = true;

    [Header("Noise Layers")]
    [SerializeField] private NoiseLayer[] noiseLayers = new NoiseLayer[]
    {
        new NoiseLayer() { name = "Base Terrain", noiseType = FractalNoise.NoiseType.Perlin, octaves = 4, scale = 50f, strength = 1f },
        new NoiseLayer() { name = "Detail", noiseType = FractalNoise.NoiseType.Simplex, octaves = 6, scale = 20f, strength = 0.5f }
    };

    [Header("Voronoi Segmentation")]
    [SerializeField] private bool useVoronoiSegmentation = false;
    [SerializeField] private int voronoiPointCount = 20;
    [Range(0f, 1f)]
    [SerializeField] private float voronoiInfluence = 0.3f;

    [Header("Height-Based Texturing")]
    [SerializeField] private bool useHeightTexturing = true;
    [SerializeField] private TerrainTextureRegion[] textureRegions = new TerrainTextureRegion[]
    {
        new TerrainTextureRegion() { name = "Water", color = new Color(0.2f, 0.4f, 0.8f), heightStart = 0f, heightEnd = 0.3f, blendRange = 0.05f },
        new TerrainTextureRegion() { name = "Sand", color = new Color(0.9f, 0.85f, 0.6f), heightStart = 0.3f, heightEnd = 0.4f, blendRange = 0.05f },
        new TerrainTextureRegion() { name = "Grass", color = new Color(0.3f, 0.7f, 0.3f), heightStart = 0.4f, heightEnd = 0.65f, blendRange = 0.08f },
        new TerrainTextureRegion() { name = "Rock", color = new Color(0.5f, 0.5f, 0.5f), heightStart = 0.65f, heightEnd = 0.85f, blendRange = 0.1f },
        new TerrainTextureRegion() { name = "Snow", color = new Color(1f, 1f, 1f), heightStart = 0.85f, heightEnd = 1f, blendRange = 0.1f }
    };

    [Header("Slope-Based Coloring")]
    [SerializeField] private bool useSlopeColoring = false;
    [SerializeField] private Color cliffColor = new Color(0.4f, 0.35f, 0.3f);
    [SerializeField] private float cliffThreshold = 0.5f;

    [Header("Visual Settings")]
    [SerializeField] private bool flatShading = false;
    [SerializeField] private Material terrainMaterial;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Mesh mesh;

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        GenerateTerrain();
    }

    /// <summary>
    /// Generate the terrain mesh and apply texturing
    /// </summary>
    public void GenerateTerrain()
    {
        // Initialize noise systems
        SimplexNoise.Initialize(seed);
        WorleyNoise.Initialize(seed);
        
        if (useVoronoiSegmentation)
        {
            VoronoiNoise.Initialize(seed, voronoiPointCount);
        }

        // Generate height map
        float[,] heightMap = GenerateHeightMap();

        // Create mesh
        mesh = GenerateMesh(heightMap);
        meshFilter.mesh = mesh;

        // Apply material
        if (terrainMaterial != null)
        {
            meshRenderer.material = terrainMaterial;
        }
        
        // Auto-position camera if this is the first generation
        PositionCameraForTerrain();
    }
    
    /// <summary>
    /// Automatically position the main camera to view the terrain
    /// </summary>
    private void PositionCameraForTerrain()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            // Calculate terrain center and bounds
            Vector3 terrainCenter = transform.position + new Vector3(width / 2f, heightMultiplier / 2f, height / 2f);
            float terrainSize = Mathf.Max(width, height);
            
            // Position camera at an angle for good view
            float distance = terrainSize * 0.75f;
            Vector3 cameraPos = terrainCenter + new Vector3(-distance * 0.3f, distance * 0.5f, -distance * 0.3f);
            
            // Only reposition if camera is at origin or very far away (likely not manually positioned)
            if (mainCamera.transform.position.magnitude < 1f || 
                Vector3.Distance(mainCamera.transform.position, terrainCenter) > terrainSize * 2f)
            {
                mainCamera.transform.position = cameraPos;
                mainCamera.transform.LookAt(terrainCenter);
                Debug.Log($"📷 Camera auto-positioned to view terrain at {cameraPos}");
            }
        }
    }

    /// <summary>
    /// Generate height map using layered noise
    /// </summary>
    private float[,] GenerateHeightMap()
    {
        float[,] heightMap = new float[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float worldX = x + offset.x;
                float worldY = y + offset.y;

                // Combine all noise layers
                float noiseValue = NoiseLayerCombiner.CombineNoise(worldX, worldY, noiseLayers, seed);

                // Apply Voronoi segmentation if enabled
                if (useVoronoiSegmentation)
                {
                    float voronoiValue = VoronoiNoise.GetCellValue(worldX / scale, worldY / scale, 100f);
                    noiseValue = Mathf.Lerp(noiseValue, voronoiValue, voronoiInfluence);
                }

                // Apply height curve
                noiseValue = heightCurve.Evaluate(noiseValue);

                heightMap[x, y] = noiseValue;
            }
        }

        return heightMap;
    }

    /// <summary>
    /// Generate mesh from height map
    /// </summary>
    private Mesh GenerateMesh(float[,] heightMap)
    {
        Mesh newMesh = new Mesh();
        newMesh.name = "Procedural Terrain";

        // Create vertices
        Vector3[] vertices = new Vector3[width * height];
        Color[] colors = new Color[width * height];
        Vector2[] uvs = new Vector2[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;
                float heightValue = heightMap[x, y];
                
                vertices[index] = new Vector3(x, heightValue * heightMultiplier, y);
                uvs[index] = new Vector2((float)x / width, (float)y / height);

                // Calculate color based on height
                if (useHeightTexturing)
                {
                    float slope = 0f;
                    
                    if (useSlopeColoring && x < width - 1 && y < height - 1)
                    {
                        slope = TerrainTexturing.CalculateSlope(
                            heightValue, 
                            heightMap[x + 1, y], 
                            heightMap[x, y + 1], 
                            1f / heightMultiplier
                        );
                        colors[index] = TerrainTexturing.GetColorWithSlope(
                            heightValue, 
                            slope, 
                            textureRegions, 
                            cliffColor, 
                            cliffThreshold,
                            x + offset.x,
                            y + offset.y
                        );
                    }
                    else
                    {
                        colors[index] = TerrainTexturing.GetColorForHeight(
                            heightValue, 
                            textureRegions,
                            x + offset.x,
                            y + offset.y
                        );
                    }
                }
                else
                {
                    colors[index] = Color.Lerp(Color.black, Color.white, heightValue);
                }
            }
        }

        // Create triangles
        int[] triangles = new int[(width - 1) * (height - 1) * 6];
        int triangleIndex = 0;

        for (int y = 0; y < height - 1; y++)
        {
            for (int x = 0; x < width - 1; x++)
            {
                int bottomLeft = y * width + x;
                int bottomRight = bottomLeft + 1;
                int topLeft = bottomLeft + width;
                int topRight = topLeft + 1;

                triangles[triangleIndex++] = bottomLeft;
                triangles[triangleIndex++] = topLeft;
                triangles[triangleIndex++] = bottomRight;

                triangles[triangleIndex++] = bottomRight;
                triangles[triangleIndex++] = topLeft;
                triangles[triangleIndex++] = topRight;
            }
        }

        newMesh.vertices = vertices;
        newMesh.triangles = triangles;
        newMesh.uv = uvs;
        newMesh.colors = colors;

        if (flatShading)
        {
            newMesh.RecalculateNormals();
            MakeFlatShaded(newMesh);
        }
        else
        {
            newMesh.RecalculateNormals();
        }

        newMesh.RecalculateBounds();

        return newMesh;
    }

    /// <summary>
    /// Create flat shading effect by duplicating vertices
    /// </summary>
    private void MakeFlatShaded(Mesh mesh)
    {
        Vector3[] oldVerts = mesh.vertices;
        int[] triangles = mesh.triangles;
        Vector3[] vertices = new Vector3[triangles.Length];
        Color[] colors = new Color[triangles.Length];
        Color[] oldColors = mesh.colors;

        for (int i = 0; i < triangles.Length; i++)
        {
            vertices[i] = oldVerts[triangles[i]];
            colors[i] = oldColors[triangles[i]];
            triangles[i] = i;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();
    }

    /// <summary>
    /// Randomize seed for new terrain
    /// </summary>
    public void RandomizeSeed()
    {
        seed = Random.Range(0, 10000);
        GenerateTerrain();
    }

    private void OnValidate()
    {
        if (width < 2) width = 2;
        if (height < 2) height = 2;
        if (scale < 0.01f) scale = 0.01f;

        if (autoUpdate && Application.isPlaying)
        {
            GenerateTerrain();
        }
    }
}

