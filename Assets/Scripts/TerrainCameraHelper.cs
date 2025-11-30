using UnityEngine;

/// <summary>
/// Helper component to ensure camera can see the terrain properly
/// Attach this to the Main Camera for automatic terrain viewing
/// </summary>
[RequireComponent(typeof(Camera))]
public class TerrainCameraHelper : MonoBehaviour
{
    [Header("Auto-Position Settings")]
    [SerializeField] private bool autoPositionOnStart = true;
    [SerializeField] private bool repositionOnTerrainGenerate = true;
    
    [Header("View Settings")]
    [SerializeField] private float viewDistanceMultiplier = 0.75f;
    [SerializeField] private float heightMultiplier = 0.5f;
    [SerializeField] private float sideOffset = 0.3f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    [SerializeField] private Color gizmoColor = Color.yellow;
    
    private Camera cam;
    private ProceduralTerrainGenerator terrain;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        if (autoPositionOnStart)
        {
            FindAndPositionForTerrain();
        }
    }

    private void Update()
    {
        // Press P to reposition camera
        if (Input.GetKeyDown(KeyCode.P))
        {
            FindAndPositionForTerrain();
            Debug.Log("📷 Camera repositioned to view terrain (pressed P)");
        }
    }

    /// <summary>
    /// Find terrain and position camera to view it
    /// </summary>
    [ContextMenu("Position Camera for Terrain")]
    public void FindAndPositionForTerrain()
    {
        // Find terrain if not cached
        if (terrain == null)
        {
            terrain = FindObjectOfType<ProceduralTerrainGenerator>();
        }

        if (terrain == null)
        {
            Debug.LogWarning("📷 TerrainCameraHelper: No terrain found in scene!");
            PositionForDefaultView();
            return;
        }

        PositionCameraForTerrain(terrain);
    }

    private void PositionCameraForTerrain(ProceduralTerrainGenerator terrainGen)
    {
        // Get terrain bounds from the mesh
        MeshFilter meshFilter = terrainGen.GetComponent<MeshFilter>();
        Bounds bounds;
        
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            bounds = meshFilter.sharedMesh.bounds;
            Vector3 terrainCenter = terrainGen.transform.position + bounds.center;
            float terrainSize = Mathf.Max(bounds.size.x, bounds.size.z);
            float terrainHeight = bounds.size.y;
            
            // Calculate camera position
            float distance = terrainSize * viewDistanceMultiplier;
            Vector3 offset = new Vector3(
                -distance * sideOffset,
                distance * heightMultiplier + terrainHeight * 0.5f,
                -distance * sideOffset
            );
            
            transform.position = terrainCenter + offset;
            transform.LookAt(terrainCenter);
            
            // Adjust clipping planes
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = distance * 3f;
            
            if (showDebugInfo)
            {
                Debug.Log($"📷 Camera positioned for terrain:");
                Debug.Log($"   Position: {transform.position}");
                Debug.Log($"   Looking at: {terrainCenter}");
                Debug.Log($"   Terrain size: {terrainSize:F1}");
                Debug.Log($"   Distance: {distance:F1}");
            }
        }
        else
        {
            // Terrain not generated yet, use estimated position
            Debug.LogWarning("📷 Terrain mesh not found, using estimated position. Generate terrain first!");
            PositionForDefaultView();
        }
    }

    private void PositionForDefaultView()
    {
        // Default view position
        transform.position = new Vector3(100, 80, 100);
        transform.LookAt(new Vector3(128, 0, 128));
        
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        
        Debug.Log("📷 Camera set to default position. Generate terrain for better view.");
    }

    /// <summary>
    /// Check if camera can see anything
    /// </summary>
    [ContextMenu("Debug Camera View")]
    public void DebugCameraView()
    {
        Debug.Log("=== CAMERA DEBUG INFO ===");
        Debug.Log($"Camera Position: {transform.position}");
        Debug.Log($"Camera Rotation: {transform.rotation.eulerAngles}");
        Debug.Log($"Camera Forward: {transform.forward}");
        Debug.Log($"Near Clip: {cam.nearClipPlane}");
        Debug.Log($"Far Clip: {cam.farClipPlane}");
        Debug.Log($"Field of View: {cam.fieldOfView}");
        
        // Check for terrain
        ProceduralTerrainGenerator[] terrains = FindObjectsOfType<ProceduralTerrainGenerator>();
        Debug.Log($"Terrains in scene: {terrains.Length}");
        
        foreach (var t in terrains)
        {
            MeshFilter mf = t.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                Bounds b = mf.sharedMesh.bounds;
                Vector3 center = t.transform.position + b.center;
                float dist = Vector3.Distance(transform.position, center);
                Debug.Log($"  Terrain at {t.transform.position}");
                Debug.Log($"  Bounds: {b.size}");
                Debug.Log($"  Center: {center}");
                Debug.Log($"  Distance from camera: {dist:F1}");
                
                // Check if in view frustum
                Vector3 viewportPoint = cam.WorldToViewportPoint(center);
                bool inView = viewportPoint.z > 0 && 
                             viewportPoint.x >= 0 && viewportPoint.x <= 1 && 
                             viewportPoint.y >= 0 && viewportPoint.y <= 1;
                Debug.Log($"  In camera view: {inView}");
            }
            else
            {
                Debug.Log($"  Terrain has no mesh generated!");
            }
        }
        
        // Check for lights
        Light[] lights = FindObjectsOfType<Light>();
        Debug.Log($"Lights in scene: {lights.Length}");
        
        // Check skybox
        Debug.Log($"Camera clear flags: {cam.clearFlags}");
        Debug.Log($"Background color: {cam.backgroundColor}");
    }

    private void OnDrawGizmos()
    {
        if (!showDebugInfo || terrain == null) return;
        
        MeshFilter meshFilter = terrain.GetComponent<MeshFilter>();
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            Bounds bounds = meshFilter.sharedMesh.bounds;
            Vector3 terrainCenter = terrain.transform.position + bounds.center;
            
            // Draw line from camera to terrain center
            Gizmos.color = gizmoColor;
            Gizmos.DrawLine(transform.position, terrainCenter);
            Gizmos.DrawWireSphere(terrainCenter, 5f);
        }
    }
}

