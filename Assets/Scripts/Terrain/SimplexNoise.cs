using System;

public sealed class SimplexNoise
{
    private const double F2 = 0.3660254037844386; // 0.5 * (Math.Sqrt(3.0) - 1.0)
    private const double G2 = 0.21132486540518713; // (3.0 - Math.Sqrt(3.0)) / 6.0

    private static readonly (int X, int Y)[] Grad2 =
    {
        (1, 1), (-1, 1), (1, -1), (-1, -1),
        (1, 0), (-1, 0), (0, 1),  (0, -1)
    };

    private readonly byte[] _perm = new byte[512];
    private readonly byte[] _permMod8 = new byte[512];

    public SimplexNoise(int seed = 0)
    {
        var p = new byte[256];
        for (int i = 0; i < 256; i++)
            p[i] = (byte)i;

        // Deterministic Fisher-Yates shuffle
        var rng = new Random(seed);
        for (int i = 255; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (p[i], p[j]) = (p[j], p[i]);
        }

        for (int i = 0; i < 512; i++)
        {
            _perm[i] = p[i & 255];
            _permMod8[i] = (byte)(_perm[i] & 7);
        }
    }

    /// <summary>
    /// Evaluates 2D simplex noise, returning a value roughly in [-1, 1].
    /// </summary>
    public double Evaluate(double x, double y)
    {
        // 1. Skew input space to determine which simplex cell we're in
        double s = (x + y) * F2;
        int i = FastFloor(x + s);
        int j = FastFloor(y + s);

        // 2. Unskew back to (x, y) space to get distances from cell origin
        double t = (i + j) * G2;
        double x0 = x - (i - t);
        double y0 = y - (j - t);

        // 3. Determine which simplex triangle (upper or lower)
        int i1, j1;
        if (x0 > y0)
        {
            i1 = 1; j1 = 0;
        }
        else
        {
            i1 = 0; j1 = 1;
        }

        // Offsets for middle and last corners in unskewed coordinates
        double x1 = x0 - i1 + G2;
        double y1 = y0 - j1 + G2;
        double x2 = x0 - 1.0 + 2.0 * G2;
        double y2 = y0 - 1.0 + 2.0 * G2;

        // 4. Hash coordinates to pick gradients
        int ii = i & 255;
        int jj = j & 255;
        int gi0 = _permMod8[ii + _perm[jj]];
        int gi1 = _permMod8[ii + i1 + _perm[jj + j1]];
        int gi2 = _permMod8[ii + 1 + _perm[jj + 1]];

        // 5. Calculate contributions from the three corners
        double n0 = CornerContribution(x0, y0, Grad2[gi0]);
        double n1 = CornerContribution(x1, y1, Grad2[gi1]);
        double n2 = CornerContribution(x2, y2, Grad2[gi2]);

        // Scale to roughly [-1, 1]
        return 70.0 * (n0 + n1 + n2);
    }

    /// <summary>
    /// Multi-octave Fractal Brownian Motion (fBm) normalized to [-1, 1].
    /// </summary>
    public double EvaluateFbm(double x, double y, int octaves = 4, double lacunarity = 2.0, double persistence = 0.5)
    {
        double total = 0.0;
        double frequency = 1.0;
        double amplitude = 1.0;
        double maxAmplitude = 0.0;

        for (int o = 0; o < octaves; o++)
        {
            total += Evaluate(x * frequency, y * frequency) * amplitude;
            maxAmplitude += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxAmplitude;
    }

    private static double CornerContribution(double x, double y, (int X, int Y) grad)
    {
        double t = 0.5 - x * x - y * y;
        if (t < 0.0) return 0.0;

        t *= t;
        return t * t * (grad.X * x + grad.Y * y);
    }

    private static int FastFloor(double x)
    {
        int xi = (int)x;
        return x < xi ? xi - 1 : xi;
    }
}

