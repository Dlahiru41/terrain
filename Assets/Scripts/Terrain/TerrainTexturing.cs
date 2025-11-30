using UnityEngine;
using System;

/// <summary>
/// Defines a terrain texture region based on height
/// </summary>
[Serializable]
public class TerrainTextureRegion
{
    public string name = "Region";
    public Color color = Color.white;
    
    [Header("Height Range")]
    [Range(0f, 1f)]
    public float heightStart = 0f;
    [Range(0f, 1f)]
    public float heightEnd = 1f;
    
    [Header("Blending")]
    [Range(0f, 0.3f)]
    public float blendRange = 0.05f;
    
    [Header("Texture Modulation")]
    public bool useTextureNoise = false;
    public float textureNoiseScale = 10f;
    [Range(0f, 1f)]
    public float textureNoiseStrength = 0.1f;
}

/// <summary>
/// Height-based terrain texturing system
/// Assigns colors/textures based on terrain height with smooth blending
/// </summary>
public static class TerrainTexturing
{
    /// <summary>
    /// Get color for a given height value with smooth blending between regions
    /// </summary>
    public static Color GetColorForHeight(float height, TerrainTextureRegion[] regions, float worldX = 0, float worldY = 0)
    {
        if (regions == null || regions.Length == 0)
            return Color.gray;

        // Sort regions by height start (should be pre-sorted but safety check)
        Color resultColor = regions[0].color;
        float totalWeight = 0f;
        Color blendedColor = Color.black;

        foreach (TerrainTextureRegion region in regions)
        {
            float weight = GetRegionWeight(height, region, worldX, worldY);
            
            if (weight > 0f)
            {
                blendedColor += region.color * weight;
                totalWeight += weight;
            }
        }

        if (totalWeight > 0f)
        {
            resultColor = blendedColor / totalWeight;
        }

        return resultColor;
    }

    /// <summary>
    /// Calculate weight/influence of a region at given height
    /// </summary>
    private static float GetRegionWeight(float height, TerrainTextureRegion region, float worldX, float worldY)
    {
        float weight = 0f;

        // Within region
        if (height >= region.heightStart && height <= region.heightEnd)
        {
            // Calculate blend weights at boundaries
            float distanceFromStart = height - region.heightStart;
            float distanceFromEnd = region.heightEnd - height;
            
            float startBlend = region.blendRange > 0 ? Mathf.Clamp01(distanceFromStart / region.blendRange) : 1f;
            float endBlend = region.blendRange > 0 ? Mathf.Clamp01(distanceFromEnd / region.blendRange) : 1f;
            
            weight = Mathf.Min(startBlend, endBlend);
        }
        // In blend range below region
        else if (height < region.heightStart && height >= region.heightStart - region.blendRange)
        {
            float blend = (height - (region.heightStart - region.blendRange)) / region.blendRange;
            weight = Mathf.Clamp01(blend);
        }
        // In blend range above region
        else if (height > region.heightEnd && height <= region.heightEnd + region.blendRange)
        {
            float blend = (region.heightEnd + region.blendRange - height) / region.blendRange;
            weight = Mathf.Clamp01(blend);
        }

        // Apply texture noise modulation
        if (region.useTextureNoise && weight > 0f)
        {
            float noise = Mathf.PerlinNoise(worldX / region.textureNoiseScale, worldY / region.textureNoiseScale);
            float modulation = 1f + (noise - 0.5f) * region.textureNoiseStrength * 2f;
            weight *= modulation;
        }

        return weight;
    }

    /// <summary>
    /// Get slope at a position (requires neighbor heights)
    /// </summary>
    public static float CalculateSlope(float centerHeight, float rightHeight, float upHeight, float scale = 1f)
    {
        float dx = (rightHeight - centerHeight) / scale;
        float dy = (upHeight - centerHeight) / scale;
        float slope = Mathf.Sqrt(dx * dx + dy * dy);
        return slope;
    }

    /// <summary>
    /// Combine height-based and slope-based coloring
    /// </summary>
    public static Color GetColorWithSlope(
        float height, 
        float slope, 
        TerrainTextureRegion[] regions, 
        Color cliffColor, 
        float cliffThreshold = 0.5f,
        float worldX = 0, 
        float worldY = 0)
    {
        Color heightColor = GetColorForHeight(height, regions, worldX, worldY);
        
        // Blend with cliff color based on slope
        if (slope > cliffThreshold)
        {
            float cliffBlend = Mathf.Clamp01((slope - cliffThreshold) / cliffThreshold);
            return Color.Lerp(heightColor, cliffColor, cliffBlend);
        }
        
        return heightColor;
    }
}

