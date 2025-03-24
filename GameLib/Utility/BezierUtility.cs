using OpenTK.Mathematics;
using System;
using System.Collections.Generic;

namespace GameLib_CS.GameLib.Utility
{
    public static class BezierUtility
    {
        public static Vector2 Quadratic(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            float u = 1 - t;
            return u * u * p0 + 2 * u * t * p1 + t * t * p2;
        }

        public static Vector2 QuadraticDerivative(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            return 2 * (1 - t) * (p1 - p0) + 2 * t * (p2 - p1);
        }

        public static List<Vector2> GeneratePoints(Vector2 p0, Vector2 p1, Vector2 p2, int resolution)
        {
            var list = new List<Vector2>();
            for (int i = 0; i <= resolution; i++)
            {
                float t = i / (float)resolution;
                list.Add(Quadratic(p0, p1, p2, t));
            }
            return list;
        }

        public static float EstimateLength(Vector2 p0, Vector2 p1, Vector2 p2, int resolution = 20)
        {
            var points = GeneratePoints(p0, p1, p2, resolution);
            float length = 0f;
            for (int i = 1; i < points.Count; i++)
            {
                length += (points[i] - points[i - 1]).Length;
            }
            return length;
        }
    }
}
