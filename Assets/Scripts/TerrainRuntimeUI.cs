using UnityEngine;

/// <summary>
/// Runtime terrain visualizer - displays info and allows regeneration
/// </summary>
public class TerrainRuntimeUI : MonoBehaviour
{
    [SerializeField] private ProceduralTerrainGenerator terrainGenerator;
    [SerializeField] private bool showUI = true;
    
    private Rect windowRect = new Rect(10, 10, 300, 250);
    private int selectedPreset = 0;
    private string[] presetNames = { "Rolling Hills", "Mountains", "Islands", "Alien World" };

    private void Awake()
    {
        FindTerrainGenerator();
    }

    private void Start()
    {
        FindTerrainGenerator();
    }

    private void FindTerrainGenerator()
    {
        if (terrainGenerator == null)
        {
            // Try to find on same GameObject
            terrainGenerator = GetComponent<ProceduralTerrainGenerator>();
            
            if (terrainGenerator == null)
            {
                // Try to find in scene
                terrainGenerator = FindObjectOfType<ProceduralTerrainGenerator>();
                
                if (terrainGenerator != null)
                {
                    Debug.Log("TerrainRuntimeUI: Automatically found ProceduralTerrainGenerator");
                }
                else
                {
                    Debug.LogWarning("TerrainRuntimeUI: No ProceduralTerrainGenerator found in scene. Please add one or assign it manually.");
                }
            }
        }
    }

    private void OnGUI()
    {
        if (!showUI) return;
        
        windowRect = GUI.Window(0, windowRect, DrawWindow, "Terrain Generator");
    }

    private void DrawWindow(int windowID)
    {
        GUILayout.BeginVertical();
        
        GUILayout.Label("Terrain Generation Controls", GUI.skin.box);
        GUILayout.Space(10);
        
        // Check if generator is available
        if (terrainGenerator == null)
        {
            GUILayout.Label("⚠️ No Terrain Generator Found!", GUI.skin.box);
            GUILayout.Space(5);
            GUILayout.Label("Please:");
            GUILayout.Label("1. Add ProceduralTerrainGenerator");
            GUILayout.Label("2. Or assign it in inspector");
            
            if (GUILayout.Button("Try to Find Generator"))
            {
                FindTerrainGenerator();
            }
        }
        else
        {
            // Regenerate button
            if (GUILayout.Button("Generate New Terrain", GUILayout.Height(30)))
            {
                terrainGenerator.RandomizeSeed();
            }
            
            GUILayout.Space(10);
            
            // Preset selection
            GUILayout.Label("Quick Presets:");
            selectedPreset = GUILayout.SelectionGrid(selectedPreset, presetNames, 2);
            
            if (GUILayout.Button("Apply Preset"))
            {
                ApplyPreset(selectedPreset);
            }
        }
        
        GUILayout.Space(10);
        
        // Info
        GUILayout.Label("Instructions:", GUI.skin.box);
        GUILayout.Label("Camera Controls:");
        GUILayout.Label("• WASD - Move");
        GUILayout.Label("• E/Space - Up");
        GUILayout.Label("• Q/Ctrl - Down");
        GUILayout.Label("• Right Mouse - Look");
        
        GUILayout.Space(5);
        
        // Toggle UI
        if (GUILayout.Button("Hide UI (Press U to show)"))
        {
            showUI = false;
        }
        
        GUILayout.EndVertical();
        
        GUI.DragWindow();
    }

    private void Update()
    {
        // Toggle UI with U key
        if (Input.GetKeyDown(KeyCode.U))
        {
            showUI = !showUI;
        }
        
        // Quick regenerate with R key
        if (Input.GetKeyDown(KeyCode.R) && terrainGenerator != null)
        {
            terrainGenerator.RandomizeSeed();
        }
    }

    private void ApplyPreset(int presetIndex)
    {
        if (terrainGenerator == null)
        {
            FindTerrainGenerator();
            
            if (terrainGenerator == null)
            {
                Debug.LogWarning("Terrain Generator not assigned! Please add ProceduralTerrainGenerator component to the scene.");
                return;
            }
        }
        
        // Note: In a real implementation, you would modify the terrainGenerator's
        // serialized fields here. This would require reflection or exposed methods.
        // For now, this serves as a UI framework.
        
        Debug.Log($"Applying preset: {presetNames[presetIndex]}");
        Debug.Log("Modify terrain settings in inspector for different presets.");
        
        // Regenerate with current settings
        terrainGenerator.RandomizeSeed();
    }
}

