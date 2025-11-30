using UnityEngine;
using UnityEditor;

/// <summary>
/// Custom editor for ProceduralTerrainGenerator
/// Adds convenient buttons and preview options
/// </summary>
[CustomEditor(typeof(ProceduralTerrainGenerator))]
public class ProceduralTerrainGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ProceduralTerrainGenerator generator = (ProceduralTerrainGenerator)target;

        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Generate Terrain", GUILayout.Height(30)))
        {
            generator.GenerateTerrain();
        }
        
        if (GUILayout.Button("Randomize Seed", GUILayout.Height(30)))
        {
            generator.RandomizeSeed();
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space(5);
        
        EditorGUILayout.HelpBox(
            "Terrain Generation Features:\n\n" +
            "• Multiple Noise Types: Perlin, Simplex, Worley\n" +
            "• Fractal Noise (fBm): Octave-based layering\n" +
            "• Voronoi Segmentation: Biome-like regions\n" +
            "• Height-Based Texturing: Automatic coloring\n" +
            "• Domain Warping: Organic terrain shapes\n" +
            "• Slope-Based Coloring: Cliff detection\n" +
            "• Ridged & Billowed Noise: Mountain ridges",
            MessageType.Info
        );
    }
}

