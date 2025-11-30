using UnityEngine;

/// <summary>
/// Simplex Noise implementation - faster and has fewer directional artifacts than Perlin
/// </summary>
public static class SimplexNoise
{
    private static int[] perm = new int[512];
    private static bool initialized = false;

    // Gradients for 2D
    private static Vector2[] grad2 = new Vector2[]
    {
        new Vector2(1, 1), new Vector2(-1, 1), new Vector2(1, -1), new Vector2(-1, -1),
        new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1)
    };

    public static void Initialize(int seed)
    {
        Random.InitState(seed);
        int[] p = new int[256];
        for (int i = 0; i < 256; i++)
            p[i] = i;

        // Shuffle
        for (int i = 255; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = p[i];
            p[i] = p[j];
            p[j] = temp;
        }

        for (int i = 0; i < 512; i++)
            perm[i] = p[i & 255];

        initialized = true;
    }

    public static float Generate(float x, float y)
    {
        if (!initialized)
            Initialize(0);

        const float F2 = 0.366025403f; // (sqrt(3) - 1) / 2
        const float G2 = 0.211324865f; // (3 - sqrt(3)) / 6

        float n0, n1, n2;

        // Skew input space
        float s = (x + y) * F2;
        int i = Mathf.FloorToInt(x + s);
        int j = Mathf.FloorToInt(y + s);

        float t = (i + j) * G2;
        float X0 = i - t;
        float Y0 = j - t;
        float x0 = x - X0;
        float y0 = y - Y0;

        // Determine which simplex
        int i1, j1;
        if (x0 > y0) { i1 = 1; j1 = 0; }
        else { i1 = 0; j1 = 1; }

        float x1 = x0 - i1 + G2;
        float y1 = y0 - j1 + G2;
        float x2 = x0 - 1.0f + 2.0f * G2;
        float y2 = y0 - 1.0f + 2.0f * G2;

        // Hash coordinates
        int ii = i & 255;
        int jj = j & 255;
        int gi0 = perm[ii + perm[jj]] % 8;
        int gi1 = perm[ii + i1 + perm[jj + j1]] % 8;
        int gi2 = perm[ii + 1 + perm[jj + 1]] % 8;

        // Calculate contribution from corners
        float t0 = 0.5f - x0 * x0 - y0 * y0;
        if (t0 < 0) n0 = 0.0f;
        else
        {
            t0 *= t0;
            n0 = t0 * t0 * Vector2.Dot(grad2[gi0], new Vector2(x0, y0));
        }

        float t1 = 0.5f - x1 * x1 - y1 * y1;
        if (t1 < 0) n1 = 0.0f;
        else
        {
            t1 *= t1;
            n1 = t1 * t1 * Vector2.Dot(grad2[gi1], new Vector2(x1, y1));
        }

        float t2 = 0.5f - x2 * x2 - y2 * y2;
        if (t2 < 0) n2 = 0.0f;
        else
        {
            t2 *= t2;
            n2 = t2 * t2 * Vector2.Dot(grad2[gi2], new Vector2(x2, y2));
        }

        // Return value in range [-1, 1], normalized to [0, 1]
        return (70.0f * (n0 + n1 + n2) + 1.0f) * 0.5f;
    }
}

