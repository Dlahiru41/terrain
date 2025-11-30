using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Worley (Cellular) Noise - creates cell-like patterns useful for terrain features
/// </summary>
public static class WorleyNoise
{
    private static Dictionary<Vector2Int, List<Vector2>> cellPoints = new Dictionary<Vector2Int, List<Vector2>>();
    private static int currentSeed = 0;

    public static void Initialize(int seed)
    {
        if (currentSeed != seed)
        {
            currentSeed = seed;
            cellPoints.Clear();
        }
    }

    private static List<Vector2> GetCellPoints(int cellX, int cellY, int pointsPerCell = 1)
    {
        Vector2Int cellKey = new Vector2Int(cellX, cellY);
        
        if (!cellPoints.ContainsKey(cellKey))
        {
            List<Vector2> points = new List<Vector2>();
            Random.InitState(currentSeed + cellX * 73856093 + cellY * 19349663);
            
            for (int i = 0; i < pointsPerCell; i++)
            {
                float px = cellX + Random.value;
                float py = cellY + Random.value;
                points.Add(new Vector2(px, py));
            }
            
            cellPoints[cellKey] = points;
        }
        
        return cellPoints[cellKey];
    }

    /// <summary>
    /// Generate Worley noise value at given coordinates
    /// </summary>
    /// <param name="distanceType">0 = F1 (closest), 1 = F2-F1 (cell edges), 2 = F2 (second closest)</param>
    public static float Generate(float x, float y, int distanceType = 0, int pointsPerCell = 1)
    {
        int cellX = Mathf.FloorToInt(x);
        int cellY = Mathf.FloorToInt(y);

        float minDist1 = float.MaxValue;
        float minDist2 = float.MaxValue;

        // Check neighboring cells
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                List<Vector2> points = GetCellPoints(cellX + i, cellY + j, pointsPerCell);
                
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
            }
        }

        float value = 0f;
        switch (distanceType)
        {
            case 0: // F1 - closest point
                value = 1.0f - Mathf.Clamp01(minDist1);
                break;
            case 1: // F2 - F1 - cell edges
                value = Mathf.Clamp01(minDist2 - minDist1);
                break;
            case 2: // F2 - second closest
                value = 1.0f - Mathf.Clamp01(minDist2);
                break;
        }

        return value;
    }

    public static void ClearCache()
    {
        cellPoints.Clear();
    }
}

