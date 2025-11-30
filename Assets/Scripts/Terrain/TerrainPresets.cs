using UnityEngine;

/// <summary>
/// Example terrain configurations demonstrating different noise techniques
/// </summary>
public class TerrainPresets : MonoBehaviour
{
    private ProceduralTerrainGenerator generator;

    private void Awake()
    {
        generator = GetComponent<ProceduralTerrainGenerator>();
    }

    /// <summary>
    /// Rolling hills using standard Perlin noise
    /// </summary>
    public void ApplyRollingHillsPreset()
    {
        // Configuration will be applied through editor
        Debug.Log("Apply Rolling Hills preset manually in inspector");
    }

    /// <summary>
    /// Mountain ranges using ridged noise
    /// </summary>
    public void ApplyMountainRangePreset()
    {
        Debug.Log("Apply Mountain Range preset manually in inspector");
    }

    /// <summary>
    /// Island terrain with Voronoi segmentation
    /// </summary>
    public void ApplyIslandPreset()
    {
        Debug.Log("Apply Island preset manually in inspector");
    }

    [ContextMenu("Generate New Terrain")]
    public void GenerateNewTerrain()
    {
        if (generator != null)
        {
            generator.RandomizeSeed();
        }
    }
}

