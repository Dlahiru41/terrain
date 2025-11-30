using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Automatic terrain setup helper
/// Attach this to any GameObject and it will set up everything automatically
/// </summary>
public class TerrainAutoSetup : MonoBehaviour
{
    [Header("Auto Setup Options")]
    [SerializeField] private bool setupOnStart = true;
    [SerializeField] private bool createCamera = true;
    [SerializeField] private bool createLight = true;
    
    [Header("Terrain Configuration")]
    [SerializeField] private TerrainPresetType presetType = TerrainPresetType.RollingHills;
    
    [Header("Terrain Size")]
    [SerializeField] private int terrainWidth = 256;
    [SerializeField] private int terrainHeight = 256;
    
    public enum TerrainPresetType
    {
        RollingHills,
        MountainRanges,
        IslandTerrain,
        AlienWorld,
        Custom
    }

    private void Start()
    {
        if (setupOnStart)
        {
            SetupEverything();
        }
    }

    /// <summary>
    /// Call this to set up everything automatically
    /// </summary>
    [ContextMenu("Setup Everything Automatically")]
    public void SetupEverything()
    {
        Debug.Log("🚀 Starting automatic terrain setup...");
        
        // Step 1: Setup terrain generator
        ProceduralTerrainGenerator generator = SetupTerrainGenerator();
        
        // Step 2: Apply preset
        ApplyPreset(generator, presetType);
        
        // Step 3: Create and assign material
        SetupMaterial(generator);
        
        // Step 4: Setup camera
        if (createCamera)
        {
            SetupCamera();
        }
        
        // Step 5: Setup lighting
        if (createLight)
        {
            SetupLighting();
        }
        
        // Step 6: Generate terrain
        generator.GenerateTerrain();
        
        Debug.Log("✅ Automatic setup complete! Terrain generated successfully!");
        Debug.Log("💡 Press 'R' to regenerate terrain at runtime");
        Debug.Log("💡 Use WASD + Right Mouse to fly around");
    }

    private ProceduralTerrainGenerator SetupTerrainGenerator()
    {
        Debug.Log("📦 Setting up terrain generator...");
        
        // Check if generator already exists
        ProceduralTerrainGenerator generator = GetComponent<ProceduralTerrainGenerator>();
        
        if (generator == null)
        {
            generator = gameObject.AddComponent<ProceduralTerrainGenerator>();
            Debug.Log("✓ Added ProceduralTerrainGenerator component");
        }
        else
        {
            Debug.Log("✓ ProceduralTerrainGenerator already exists");
        }
        
        // Add UI controller and assign reference
        TerrainRuntimeUI uiController = GetComponent<TerrainRuntimeUI>();
        if (uiController == null)
        {
            uiController = gameObject.AddComponent<TerrainRuntimeUI>();
            Debug.Log("✓ Added TerrainRuntimeUI component");
        }
        
        // Use reflection to assign the private serialized field
        var field = typeof(TerrainRuntimeUI).GetField("terrainGenerator", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(uiController, generator);
            Debug.Log("✓ Assigned terrain generator to UI controller");
        }
        
        return generator;
    }

    private void ApplyPreset(ProceduralTerrainGenerator generator, TerrainPresetType preset)
    {
        Debug.Log($"🎨 Applying preset: {preset}");
        
        // Note: Unity doesn't allow modifying serialized arrays at runtime easily
        // So we'll log instructions for now
        // In a real scenario, you'd use SerializedObject/SerializedProperty for editor-time setup
        
        switch (preset)
        {
            case TerrainPresetType.RollingHills:
                Debug.Log("📝 Rolling Hills preset - Gentle, smooth terrain");
                Debug.Log("   Layer 1: Perlin, Scale 60, Strength 1.0, Octaves 4");
                Debug.Log("   Layer 2: Simplex, Scale 30, Strength 0.3, Octaves 5");
                Debug.Log("   Height Multiplier: 8");
                break;
                
            case TerrainPresetType.MountainRanges:
                Debug.Log("📝 Mountain Ranges preset - Dramatic peaks");
                Debug.Log("   Layer 1: Perlin, Scale 80, Strength 0.8, Octaves 3");
                Debug.Log("   Layer 2: Simplex Ridged, Scale 40, Strength 1.5, Octaves 5");
                Debug.Log("   Height Multiplier: 20, Enable Slope Coloring");
                break;
                
            case TerrainPresetType.IslandTerrain:
                Debug.Log("📝 Island Terrain preset - Organic shapes");
                Debug.Log("   Layer 1: Simplex with Domain Warp (0.15)");
                Debug.Log("   Enable Voronoi: 20 points, Influence 0.3");
                Debug.Log("   Height Multiplier: 15");
                break;
                
            case TerrainPresetType.AlienWorld:
                Debug.Log("📝 Alien World preset - Exotic terrain");
                Debug.Log("   Layer 1: Worley, Scale 40, Strength 0.8, Octaves 3");
                Debug.Log("   Layer 2: Simplex Billowed, Scale 25, Strength 0.6");
                Debug.Log("   Customize colors for alien look");
                break;
        }
    }

    private void SetupMaterial(ProceduralTerrainGenerator generator)
    {
        Debug.Log("🎨 Setting up material...");
        
        // Check if material already assigned
        MeshRenderer renderer = generator.GetComponent<MeshRenderer>();
        if (renderer != null && renderer.sharedMaterial != null)
        {
            Debug.Log("✓ Material already assigned");
            return;
        }
        
        // Create new material
        Material terrainMaterial = new Material(Shader.Find("Standard"));
        terrainMaterial.name = "TerrainMaterial_Auto";
        
        // Configure material for vertex colors
        terrainMaterial.SetFloat("_Metallic", 0f);
        terrainMaterial.SetFloat("_Glossiness", 0.2f);
        
        // Assign to renderer
        if (renderer != null)
        {
            renderer.material = terrainMaterial;
            Debug.Log("✓ Created and assigned terrain material");
        }
    }

    private void SetupCamera()
    {
        Debug.Log("📷 Setting up camera...");
        
        // Check if main camera exists
        Camera mainCamera = Camera.main;
        
        if (mainCamera == null)
        {
            // Create new camera
            GameObject cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            mainCamera = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            Debug.Log("✓ Created main camera");
        }
        else
        {
            Debug.Log("✓ Main camera already exists");
        }
        
        // Add camera controller
        TerrainCameraController controller = mainCamera.GetComponent<TerrainCameraController>();
        if (controller == null)
        {
            controller = mainCamera.AddComponent<TerrainCameraController>();
            Debug.Log("✓ Added camera controller");
        }
        
        // Position camera above and behind terrain center with better height
        // Estimated average terrain height (will be adjusted after generation)
        float estimatedHeight = 5f; // Conservative estimate
        Vector3 terrainCenter = new Vector3(terrainWidth / 2f, estimatedHeight, terrainHeight / 2f);
        
        // Position camera at an angle for better view
        float cameraDistance = Mathf.Max(terrainWidth, terrainHeight) * 0.75f;
        Vector3 cameraOffset = new Vector3(-cameraDistance * 0.3f, cameraDistance * 0.5f, -cameraDistance * 0.3f);
        mainCamera.transform.position = terrainCenter + cameraOffset;
        mainCamera.transform.LookAt(terrainCenter);
        
        // Set reasonable clipping planes
        mainCamera.nearClipPlane = 0.3f;
        mainCamera.farClipPlane = cameraDistance * 3f;
        
        Debug.Log($"✓ Camera positioned at {mainCamera.transform.position}");
        Debug.Log($"  Looking at terrain center: {terrainCenter}");
        Debug.Log($"💡 Camera will auto-adjust after terrain generation");
    }

    private void SetupLighting()
    {
        Debug.Log("💡 Setting up lighting...");
        
        // Check if directional light exists
        Light[] lights = FindObjectsOfType<Light>();
        Light directionalLight = null;
        
        foreach (Light light in lights)
        {
            if (light.type == LightType.Directional)
            {
                directionalLight = light;
                break;
            }
        }
        
        if (directionalLight == null)
        {
            // Create directional light
            GameObject lightObj = new GameObject("Directional Light");
            directionalLight = lightObj.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            Debug.Log("✓ Created directional light");
        }
        else
        {
            Debug.Log("✓ Directional light already exists");
        }
        
        // Configure light
        directionalLight.transform.rotation = Quaternion.Euler(50, -30, 0);
        directionalLight.intensity = 1.0f;
        directionalLight.color = Color.white;
        
        Debug.Log("✓ Lighting configured");
    }

    [ContextMenu("Reset and Setup Fresh")]
    public void ResetAndSetup()
    {
        // Remove existing components
        ProceduralTerrainGenerator generator = GetComponent<ProceduralTerrainGenerator>();
        if (generator != null)
        {
            DestroyImmediate(generator);
        }
        
        TerrainRuntimeUI ui = GetComponent<TerrainRuntimeUI>();
        if (ui != null)
        {
            DestroyImmediate(ui);
        }
        
        Debug.Log("🔄 Components removed, setting up fresh...");
        SetupEverything();
    }

    [ContextMenu("Quick Generate New Terrain")]
    public void QuickGenerate()
    {
        ProceduralTerrainGenerator generator = GetComponent<ProceduralTerrainGenerator>();
        if (generator != null)
        {
            generator.RandomizeSeed();
            Debug.Log("✨ Generated new terrain!");
        }
        else
        {
            Debug.LogWarning("No terrain generator found. Run 'Setup Everything Automatically' first.");
        }
    }
}

