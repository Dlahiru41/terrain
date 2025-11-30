using UnityEngine;

/// <summary>
/// Pre-configured terrain examples demonstrating different techniques
/// Attach to terrain GameObject and use context menu to apply presets
/// </summary>
public class TerrainExamples : MonoBehaviour
{
    private ProceduralTerrainGenerator generator;

    private void Awake()
    {
        generator = GetComponent<ProceduralTerrainGenerator>();
        if (generator == null)
        {
            Debug.LogError("ProceduralTerrainGenerator component required!");
        }
    }

    [ContextMenu("1. Rolling Hills (Basic Perlin)")]
    public void ApplyRollingHills()
    {
        Debug.Log("Rolling Hills: Basic Perlin noise with gentle features");
        Debug.Log("Configure manually: Base Perlin (scale 60), Detail Simplex (scale 30)");
        Debug.Log("Height Multiplier: 8");
    }

    [ContextMenu("2. Mountain Range (Ridged Noise)")]
    public void ApplyMountainRange()
    {
        Debug.Log("Mountain Range: Uses ridged noise for sharp peaks");
        Debug.Log("Configure manually: Base Perlin (scale 80), Ridged Simplex (scale 40)");
        Debug.Log("Height Multiplier: 20, Enable Slope Coloring");
    }

    [ContextMenu("3. Island Terrain (Domain Warp)")]
    public void ApplyIslandTerrain()
    {
        Debug.Log("Island Terrain: Domain warping for organic shapes");
        Debug.Log("Configure manually: Simplex with Domain Warp (strength 0.15)");
        Debug.Log("Enable Voronoi (20 points, influence 0.3)");
    }

    [ContextMenu("4. Alien World (Worley + Billowed)")]
    public void ApplyAlienWorld()
    {
        Debug.Log("Alien World: Worley and billowed noise for exotic terrain");
        Debug.Log("Configure manually: Worley base, Billowed Simplex detail");
        Debug.Log("Customize colors for alien appearance");
    }

    [ContextMenu("5. Canyon Terrain (Inverted + Ridged)")]
    public void ApplyCanyonTerrain()
    {
        Debug.Log("Canyon Terrain: Inverted and ridged noise");
        Debug.Log("Configure manually: Inverted base layer, Ridged detail");
        Debug.Log("Adjust height curve for canyon shapes");
    }

    [ContextMenu("Generate Random Terrain")]
    public void GenerateRandom()
    {
        if (generator != null)
        {
            generator.RandomizeSeed();
            Debug.Log("Generated new random terrain!");
        }
    }
}

