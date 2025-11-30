using UnityEngine;

/// <summary>
/// Fractal Brownian Motion (fBm) - Layered octave-based noise
/// Combines multiple noise frequencies for complex, natural-looking terrain
/// </summary>
public static class FractalNoise
{
    public enum NoiseType
    {
        Perlin,
        Simplex,
        Worley
    }

    /// <summary>
    /// Generate fractal noise using multiple octaves
    /// </summary>
    /// <param name="x">X coordinate</param>
    /// <param name="y">Y coordinate</param>
    /// <param name="octaves">Number of noise layers (more = more detail)</param>
    /// <param name="persistence">How much each octave contributes (0.5 = each octave is half as strong)</param>
    /// <param name="lacunarity">Frequency multiplier between octaves (2.0 = each octave is twice as frequent)</param>
    /// <param name="scale">Initial scale of the noise</param>
    public static float Generate(
        float x, 
        float y, 
        int octaves = 4, 
        float persistence = 0.5f, 
        float lacunarity = 2.0f, 
        float scale = 1.0f,
        NoiseType noiseType = NoiseType.Perlin)
    {
        float total = 0f;
        float frequency = 1f;
        float amplitude = 1f;
        float maxValue = 0f;  // Used for normalizing result to 0.0 - 1.0

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = x / scale * frequency;
            float sampleY = y / scale * frequency;

            float noiseValue = 0f;
            switch (noiseType)
            {
                case NoiseType.Perlin:
                    noiseValue = Mathf.PerlinNoise(sampleX, sampleY);
                    break;
                case NoiseType.Simplex:
                    noiseValue = SimplexNoise.Generate(sampleX, sampleY);
                    break;
                case NoiseType.Worley:
                    noiseValue = WorleyNoise.Generate(sampleX, sampleY, 0, 1);
                    break;
            }

            total += noiseValue * amplitude;
            maxValue += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxValue;
    }

    /// <summary>
    /// Generate ridged fractal noise (inverted and sharpened for mountain ridges)
    /// </summary>
    public static float GenerateRidged(
        float x, 
        float y, 
        int octaves = 4, 
        float persistence = 0.5f, 
        float lacunarity = 2.0f, 
        float scale = 1.0f,
        NoiseType noiseType = NoiseType.Perlin)
    {
        float total = 0f;
        float frequency = 1f;
        float amplitude = 1f;
        float maxValue = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = x / scale * frequency;
            float sampleY = y / scale * frequency;

            float noiseValue = 0f;
            switch (noiseType)
            {
                case NoiseType.Perlin:
                    noiseValue = Mathf.PerlinNoise(sampleX, sampleY);
                    break;
                case NoiseType.Simplex:
                    noiseValue = SimplexNoise.Generate(sampleX, sampleY);
                    break;
                case NoiseType.Worley:
                    noiseValue = WorleyNoise.Generate(sampleX, sampleY, 0, 1);
                    break;
            }

            // Invert and sharpen
            noiseValue = 1.0f - Mathf.Abs(noiseValue * 2.0f - 1.0f);
            noiseValue = noiseValue * noiseValue;

            total += noiseValue * amplitude;
            maxValue += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxValue;
    }

    /// <summary>
    /// Generate billowed fractal noise (abs value for billowy clouds/terrain)
    /// </summary>
    public static float GenerateBillowed(
        float x, 
        float y, 
        int octaves = 4, 
        float persistence = 0.5f, 
        float lacunarity = 2.0f, 
        float scale = 1.0f,
        NoiseType noiseType = NoiseType.Perlin)
    {
        float total = 0f;
        float frequency = 1f;
        float amplitude = 1f;
        float maxValue = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = x / scale * frequency;
            float sampleY = y / scale * frequency;

            float noiseValue = 0f;
            switch (noiseType)
            {
                case NoiseType.Perlin:
                    noiseValue = Mathf.PerlinNoise(sampleX, sampleY);
                    break;
                case NoiseType.Simplex:
                    noiseValue = SimplexNoise.Generate(sampleX, sampleY);
                    break;
                case NoiseType.Worley:
                    noiseValue = WorleyNoise.Generate(sampleX, sampleY, 0, 1);
                    break;
            }

            // Billowing effect
            noiseValue = Mathf.Abs(noiseValue * 2.0f - 1.0f);

            total += noiseValue * amplitude;
            maxValue += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxValue;
    }
}

