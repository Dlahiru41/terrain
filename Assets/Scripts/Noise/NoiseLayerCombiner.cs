using UnityEngine;
using System;

/// <summary>
/// Settings for a single noise layer in terrain generation
/// </summary>
[Serializable]
public class NoiseLayer
{
    public bool enabled = true;
    public string name = "Layer";
    public FractalNoise.NoiseType noiseType = FractalNoise.NoiseType.Perlin;
    
    [Header("Fractal Settings")]
    public int octaves = 4;
    [Range(0f, 1f)]
    public float persistence = 0.5f;
    public float lacunarity = 2.0f;
    public float scale = 50f;
    
    [Header("Layer Influence")]
    [Range(0f, 2f)]
    public float strength = 1.0f;
    
    [Header("Special Effects")]
    public bool useRidged = false;
    public bool useBillowed = false;
    public bool invert = false;
    
    [Header("Domain Warping")]
    public bool useDomainWarp = false;
    public float warpStrength = 0.1f;
}

/// <summary>
/// Combines multiple noise layers with various blending modes
/// </summary>
public class NoiseLayerCombiner
{
    public enum BlendMode
    {
        Add,
        Multiply,
        Subtract,
        Min,
        Max,
        Overlay,
        Screen
    }

    /// <summary>
    /// Generate combined noise from multiple layers
    /// </summary>
    public static float CombineNoise(float x, float y, NoiseLayer[] layers, int seed = 0)
    {
        if (layers == null || layers.Length == 0)
            return 0f;

        SimplexNoise.Initialize(seed);
        WorleyNoise.Initialize(seed);

        float result = 0f;
        bool firstLayer = true;

        foreach (NoiseLayer layer in layers)
        {
            if (!layer.enabled)
                continue;

            float layerX = x;
            float layerY = y;

            // Domain warping - distort the sampling coordinates
            if (layer.useDomainWarp)
            {
                float warpX = FractalNoise.Generate(x + 1000, y, 2, 0.5f, 2f, layer.scale * 0.5f, FractalNoise.NoiseType.Perlin);
                float warpY = FractalNoise.Generate(x, y + 1000, 2, 0.5f, 2f, layer.scale * 0.5f, FractalNoise.NoiseType.Perlin);
                
                layerX += warpX * layer.warpStrength * layer.scale;
                layerY += warpY * layer.warpStrength * layer.scale;
            }

            float noiseValue = 0f;

            // Generate noise based on special effects
            if (layer.useRidged)
            {
                noiseValue = FractalNoise.GenerateRidged(
                    layerX, layerY, 
                    layer.octaves, 
                    layer.persistence, 
                    layer.lacunarity, 
                    layer.scale, 
                    layer.noiseType
                );
            }
            else if (layer.useBillowed)
            {
                noiseValue = FractalNoise.GenerateBillowed(
                    layerX, layerY, 
                    layer.octaves, 
                    layer.persistence, 
                    layer.lacunarity, 
                    layer.scale, 
                    layer.noiseType
                );
            }
            else
            {
                noiseValue = FractalNoise.Generate(
                    layerX, layerY, 
                    layer.octaves, 
                    layer.persistence, 
                    layer.lacunarity, 
                    layer.scale, 
                    layer.noiseType
                );
            }

            // Invert if needed
            if (layer.invert)
                noiseValue = 1.0f - noiseValue;

            // Apply strength
            noiseValue *= layer.strength;

            // Combine with previous result
            if (firstLayer)
            {
                result = noiseValue;
                firstLayer = false;
            }
            else
            {
                result = Blend(result, noiseValue, BlendMode.Add);
            }
        }

        return Mathf.Clamp01(result);
    }

    /// <summary>
    /// Blend two values using specified mode
    /// </summary>
    public static float Blend(float a, float b, BlendMode mode)
    {
        switch (mode)
        {
            case BlendMode.Add:
                return a + b;
            case BlendMode.Multiply:
                return a * b;
            case BlendMode.Subtract:
                return a - b;
            case BlendMode.Min:
                return Mathf.Min(a, b);
            case BlendMode.Max:
                return Mathf.Max(a, b);
            case BlendMode.Overlay:
                return a < 0.5f ? 2f * a * b : 1f - 2f * (1f - a) * (1f - b);
            case BlendMode.Screen:
                return 1f - (1f - a) * (1f - b);
            default:
                return a + b;
        }
    }
}

