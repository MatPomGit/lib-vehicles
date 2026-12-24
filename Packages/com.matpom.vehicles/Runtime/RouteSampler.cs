using System.Collections.Generic;
using UnityEngine;

namespace MatPom.Vehicles
{
    /// <summary>Samples an authored visual path by distance, without physics or navigation.</summary>
    public static class RouteSampler
    {
        public readonly struct Sample
        {
            public readonly Vector3 position;
            public readonly Vector3 forward;
            public readonly float distance;
            public readonly float length;

            public Sample(Vector3 position, Vector3 forward, float distance, float length)
            {
                this.position = position;
                this.forward = forward;
                this.distance = distance;
                this.length = length;
            }
        }

        public static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        public static bool IsFinite(Vector3 value) =>
            IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);

        public static bool TrySample(IReadOnlyList<Vector3> points, float progress, float turnBlend, out Sample sample)
        {
            sample = default;
            if (points == null || points.Count < 2 || !IsFinite(progress) ||
                !IsFinite(turnBlend) || turnBlend < 0f) return false;

            float length = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                if (!IsFinite(points[i])) return false;
                if (i == 0) continue;
                float segment = Vector3.Distance(points[i - 1], points[i]);
                if (!IsFinite(segment) || segment <= 0.0001f) return false;
                length += segment;
                if (!IsFinite(length)) return false;
            }

            float distance = Mathf.Clamp01(progress) * length;
            Vector3 position = PositionAt(points, distance, out Vector3 forward);
            if (turnBlend > 0f)
            {
                Vector3 before = PositionAt(points, Mathf.Max(0f, distance - turnBlend), out _);
                Vector3 after = PositionAt(points, Mathf.Min(length, distance + turnBlend), out _);
                Vector3 blend = after - before;
                if (IsFinite(blend) && blend.sqrMagnitude > 0.000001f) forward = blend.normalized;
            }
            if (!IsFinite(position) || !IsFinite(forward) || forward.sqrMagnitude < 0.99f) return false;
            sample = new Sample(position, forward, distance, length);
            return true;
        }

        private static Vector3 PositionAt(IReadOnlyList<Vector3> points, float distance, out Vector3 forward)
        {
            for (int i = 1; i < points.Count; i++)
            {
                Vector3 a = points[i - 1], b = points[i];
                float segment = Vector3.Distance(a, b);
                if (distance <= segment || i == points.Count - 1)
                {
                    forward = (b - a) / segment;
                    return Vector3.Lerp(a, b, Mathf.Clamp01(distance / segment));
                }
                distance -= segment;
            }
            forward = Vector3.zero;
            return points[0];
        }
    }
}
