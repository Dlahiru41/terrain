using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor window for one-click terrain setup
/// Window > Terrain Generator > Quick Setup
/// </summary>
public class TerrainQuickSetupWindow : EditorWindow
{
    private TerrainPresetType selectedPreset = TerrainPresetType.RollingHills;
    private int terrainSize = 256;
    private bool setupCamera = true;
    private bool setupLighting = true;
    private bool generateImmediately = true;
    
    private enum TerrainPresetType
    {
        RollingHills,
        MountainRanges,
        IslandTerrain,
        AlienWorld,
        DesertCanyon
    }

    [MenuItem("Window/Terrain Generator/Quick Setup")]
    public static void ShowWindow()
    {
        TerrainQuickSetupWindow window = GetWindow<TerrainQuickSetupWindow>("Terrain Quick Setup");
        window.minSize = new Vector2(400, 500);
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        
        EditorGUILayout.LabelField("🎉 One-Click Terrain Setup", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "This will automatically create and configure everything you need for terrain generation!",
            MessageType.Info
        );
        
        GUILayout.Space(10);
        
        // Configuration options
        EditorGUILayout.LabelField("Configuration", EditorStyles.boldLabel);
        
        selectedPreset = (TerrainPresetType)EditorGUILayout.EnumPopup("Preset", selectedPreset);
        terrainSize = EditorGUILayout.IntSlider("Terrain Size", terrainSize, 64, 512);
        
        GUILayout.Space(10);
        
        EditorGUILayout.LabelField("Additional Setup", EditorStyles.boldLabel);
        setupCamera = EditorGUILayout.Toggle("Setup Camera", setupCamera);
        setupLighting = EditorGUILayout.Toggle("Setup Lighting", setupLighting);
        generateImmediately = EditorGUILayout.Toggle("Generate Immediately", generateImmediately);
        
        GUILayout.Space(20);
        
        // Big setup button
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("✨ Setup Everything Now!", GUILayout.Height(40)))
        {
            CreateCompleteSetup();
        }
        GUI.backgroundColor = Color.white;
        
        GUILayout.Space(20);
        
        // Preset descriptions
        EditorGUILayout.LabelField("Preset Descriptions:", EditorStyles.boldLabel);
        
        string description = GetPresetDescription(selectedPreset);
        EditorGUILayout.HelpBox(description, MessageType.None);
        
        GUILayout.Space(10);
        
        // Quick actions
        EditorGUILayout.LabelField("Quick Actions:", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Create Empty Terrain GameObject"))
        {
            CreateEmptyTerrainObject();
        }
        
        if (GUILayout.Button("Add Components to Selected"))
        {
            AddComponentsToSelected();
        }
    }

    private void CreateCompleteSetup()
    {
        Debug.Log("🚀 Starting complete terrain setup...");
        
        // Create terrain GameObject
        GameObject terrainObj = CreateEmptyTerrainObject();
        
        // Add and configure components
        ProceduralTerrainGenerator generator = terrainObj.AddComponent<ProceduralTerrainGenerator>();
        
        // Configure using SerializedObject for proper editor integration
        SerializedObject serializedGenerator = new SerializedObject(generator);
        
        // Set terrain size
        serializedGenerator.FindProperty("width").intValue = terrainSize;
        serializedGenerator.FindProperty("height").intValue = terrainSize;
        
        // Apply preset configuration
        ApplyPresetConfiguration(serializedGenerator, selectedPreset);
        
        serializedGenerator.ApplyModifiedProperties();
        
        // Create and assign material
        Material material = CreateTerrainMaterial();
        MeshRenderer renderer = terrainObj.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }
        
        // Add UI controller
        terrainObj.AddComponent<TerrainRuntimeUI>();
        
        // Setup camera
        if (setupCamera)
        {
            SetupCameraAndController(terrainSize);
        }
        
        // Setup lighting
        if (setupLighting)
        {
            SetupDirectionalLight();
        }
        
        // Select the terrain object
        Selection.activeGameObject = terrainObj;
        
        // Generate terrain
        if (generateImmediately && Application.isPlaying)
        {
            generator.GenerateTerrain();
        }
        
        Debug.Log("✅ Complete setup finished!");
        Debug.Log("💡 Select the terrain GameObject and click 'Generate Terrain' in the inspector");
        
        EditorUtility.DisplayDialog(
            "Setup Complete!",
            "Terrain setup is complete!\n\n" +
            "• Terrain GameObject created\n" +
            "• Components configured\n" +
            "• Material assigned\n" +
            (setupCamera ? "• Camera setup\n" : "") +
            (setupLighting ? "• Lighting configured\n" : "") +
            "\nClick 'Generate Terrain' in the inspector to create your terrain!",
            "OK"
        );
    }

    private GameObject CreateEmptyTerrainObject()
    {
        GameObject terrainObj = new GameObject("ProceduralTerrain");
        terrainObj.transform.position = Vector3.zero;
        
        Debug.Log("✓ Created terrain GameObject");
        return terrainObj;
    }

    private void AddComponentsToSelected()
    {
        GameObject selected = Selection.activeGameObject;
        
        if (selected == null)
        {
            EditorUtility.DisplayDialog("No Selection", "Please select a GameObject first!", "OK");
            return;
        }
        
        if (selected.GetComponent<ProceduralTerrainGenerator>() == null)
        {
            selected.AddComponent<ProceduralTerrainGenerator>();
            Debug.Log("✓ Added ProceduralTerrainGenerator");
        }
        
        if (selected.GetComponent<TerrainRuntimeUI>() == null)
        {
            selected.AddComponent<TerrainRuntimeUI>();
            Debug.Log("✓ Added TerrainRuntimeUI");
        }
        
        EditorUtility.DisplayDialog("Components Added", "Terrain components have been added to the selected GameObject!", "OK");
    }

    private void ApplyPresetConfiguration(SerializedObject serializedGenerator, TerrainPresetType preset)
    {
        switch (preset)
        {
            case TerrainPresetType.RollingHills:
                serializedGenerator.FindProperty("heightMultiplier").floatValue = 8f;
                serializedGenerator.FindProperty("scale").floatValue = 20f;
                break;
                
            case TerrainPresetType.MountainRanges:
                serializedGenerator.FindProperty("heightMultiplier").floatValue = 20f;
                serializedGenerator.FindProperty("scale").floatValue = 25f;
                serializedGenerator.FindProperty("useSlopeColoring").boolValue = true;
                serializedGenerator.FindProperty("cliffThreshold").floatValue = 0.4f;
                break;
                
            case TerrainPresetType.IslandTerrain:
                serializedGenerator.FindProperty("heightMultiplier").floatValue = 15f;
                serializedGenerator.FindProperty("scale").floatValue = 18f;
                serializedGenerator.FindProperty("useVoronoiSegmentation").boolValue = true;
                serializedGenerator.FindProperty("voronoiPointCount").intValue = 20;
                serializedGenerator.FindProperty("voronoiInfluence").floatValue = 0.3f;
                break;
                
            case TerrainPresetType.AlienWorld:
                serializedGenerator.FindProperty("heightMultiplier").floatValue = 12f;
                serializedGenerator.FindProperty("scale").floatValue = 22f;
                break;
                
            case TerrainPresetType.DesertCanyon:
                serializedGenerator.FindProperty("heightMultiplier").floatValue = 18f;
                serializedGenerator.FindProperty("scale").floatValue = 30f;
                break;
        }
        
        Debug.Log($"✓ Applied {preset} preset configuration");
    }

    private Material CreateTerrainMaterial()
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = "TerrainMaterial";
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Glossiness", 0.2f);
        
        // Save material as asset
        string path = "Assets/TerrainMaterial.mat";
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
        
        Debug.Log($"✓ Created material at {path}");
        return material;
    }

    private void SetupCameraAndController(int terrainSize)
    {
        Camera mainCamera = Camera.main;
        
        if (mainCamera == null)
        {
            GameObject cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            mainCamera = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            Debug.Log("✓ Created main camera");
        }
        
        if (mainCamera.GetComponent<TerrainCameraController>() == null)
        {
            mainCamera.gameObject.AddComponent<TerrainCameraController>();
            Debug.Log("✓ Added camera controller");
        }
        
        // Position camera with better view angle
        // Estimated height for different terrain types
        float estimatedHeight = 10f;
        Vector3 terrainCenter = new Vector3(terrainSize / 2f, estimatedHeight, terrainSize / 2f);
        
        // Position at 45-degree angle for good overview
        float distance = terrainSize * 0.75f;
        Vector3 cameraOffset = new Vector3(-distance * 0.3f, distance * 0.5f, -distance * 0.3f);
        mainCamera.transform.position = terrainCenter + cameraOffset;
        mainCamera.transform.LookAt(terrainCenter);
        
        // Set good clipping planes
        mainCamera.nearClipPlane = 0.3f;
        mainCamera.farClipPlane = distance * 3f;
        
        Debug.Log("✓ Camera positioned and configured");
        Debug.Log($"  Position: {mainCamera.transform.position}");
        Debug.Log($"  Looking at: {terrainCenter}");
    }

    private void SetupDirectionalLight()
    {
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
            GameObject lightObj = new GameObject("Directional Light");
            directionalLight = lightObj.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            Debug.Log("✓ Created directional light");
        }
        
        directionalLight.transform.rotation = Quaternion.Euler(50, -30, 0);
        directionalLight.intensity = 1.0f;
        directionalLight.color = Color.white;
        
        Debug.Log("✓ Lighting configured");
    }

    private string GetPresetDescription(TerrainPresetType preset)
    {
        switch (preset)
        {
            case TerrainPresetType.RollingHills:
                return "🏞️ Rolling Hills\n\nGentle, smooth terrain perfect for open-world games. " +
                       "Uses Perlin noise for natural rolling landscapes with moderate height variation.";
                       
            case TerrainPresetType.MountainRanges:
                return "⛰️ Mountain Ranges\n\nDramatic peaks and valleys using ridged noise. " +
                       "Great for adventure games with mountain climbing. Includes slope-based cliff coloring.";
                       
            case TerrainPresetType.IslandTerrain:
                return "🏝️ Island Terrain\n\nOrganic island shapes with Voronoi segmentation. " +
                       "Perfect for survival games and archipelago environments. Uses domain warping for natural coastlines.";
                       
            case TerrainPresetType.AlienWorld:
                return "👽 Alien World\n\nExotic terrain using Worley and billowed noise. " +
                       "Ideal for sci-fi environments and otherworldly landscapes.";
                       
            case TerrainPresetType.DesertCanyon:
                return "🏜️ Desert Canyon\n\nDeep valleys and canyon formations. " +
                       "Perfect for western or desert environments with dramatic elevation changes.";
                       
            default:
                return "Select a preset to see its description.";
        }
    }
}

