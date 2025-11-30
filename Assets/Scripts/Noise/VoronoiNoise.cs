using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Voronoi diagram generator for terrain segmentation
/// Creates distinct regions useful for biome separation
/// </summary>
public static class VoronoiNoise
{
    private static Dictionary<int, List<Vector2>> regionPoints = new Dictionary<int, List<Vector2>>();
    private static int currentSeed = 0;
    private static int currentPointCount = 0;

    public static void Initialize(int seed, int pointCount = 50)
    {
        if (currentSeed != seed || currentPointCount != pointCount)
        {
            currentSeed = seed;
            currentPointCount = pointCount;
            regionPoints.Clear();
            GeneratePoints(pointCount);
        }
    }

    private static void GeneratePoints(int count)
    {
        Random.InitState(currentSeed);
        List<Vector2> points = new List<Vector2>();
        
        for (int i = 0; i < count; i++)
        {
            float x = Random.Range(0f, 1000f);
            float y = Random.Range(0f, 1000f);
            points.Add(new Vector2(x, y));
        }
        
        regionPoints[currentSeed] = points;
    }

    /// <summary>
    /// Returns the index of the closest Voronoi cell
    /// </summary>
    public static int GetCellIndex(float x, float y)
    {
        if (!regionPoints.ContainsKey(currentSeed))
            Initialize(currentSeed, currentPointCount);

        List<Vector2> points = regionPoints[currentSeed];
        float minDist = float.MaxValue;
        int closestIndex = 0;

        for (int i = 0; i < points.Count; i++)
        {
            float dist = Vector2.Distance(new Vector2(x, y), points[i]);
            if (dist < minDist)
            {
                minDist = dist;
                closestIndex = i;
            }
        }

        return closestIndex;
    }

    /// <summary>
    /// Returns normalized distance to nearest cell point
    /// </summary>
    public static float GetCellValue(float x, float y, float maxDistance = 100f)
    {
        if (!regionPoints.ContainsKey(currentSeed))
            Initialize(currentSeed, currentPointCount);

        List<Vector2> points = regionPoints[currentSeed];
        float minDist = float.MaxValue;

        foreach (Vector2 point in points)
        {
            float dist = Vector2.Distance(new Vector2(x, y), point);
            if (dist < minDist)
                minDist = dist;
        }

        return 1.0f - Mathf.Clamp01(minDist / maxDistance);
    }

    /// <summary>
    /// Returns edge strength (useful for creating borders between regions)
    /// </summary>
    public static float GetEdgeValue(float x, float y)
    {
        if (!regionPoints.ContainsKey(currentSeed))
            Initialize(currentSeed, currentPointCount);

        List<Vector2> points = regionPoints[currentSeed];
        float minDist1 = float.MaxValue;
        float minDist2 = float.MaxValue;

        foreach (Vector2 point in points)
        {
            float dist = Vector2.Distance(new Vector2(x, y), point);
            
            if (dist < minDist1)
            {
                minDist2 = minDist1;
                minDist1 = dist;
            }
            else if (dist < minDist2)
            {
                minDist2 = dist;
            }
        }

        // Edge is where distances are similar
        float edgeStrength = minDist2 - minDist1;
        return 1.0f - Mathf.Clamp01(edgeStrength / 10f);
    }

    public static void ClearCache()
    {
        regionPoints.Clear();
    }
}

