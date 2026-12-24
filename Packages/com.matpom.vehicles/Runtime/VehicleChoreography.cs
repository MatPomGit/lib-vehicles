using System;
using System.Collections.Generic;
using UnityEngine;

namespace MatPom.Vehicles
{
    /// <summary>Reversible, time-independent visual pose for a civilian prop or scenic vehicle.</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class VehicleChoreography : MonoBehaviour
    {
        [Serializable]
        public sealed class WheelVisual
        {
            public Transform pivot;
            [Min(0.001f)] public float radius = 0.4f;
            public Vector3 localAxis = Vector3.right;
            public Vector3 restLocalEuler;
        }

        public Transform visualRoot;
        public Vector3[] points = { Vector3.zero, new Vector3(0f, 0f, 8f) };
        [Range(0f, 1f)] public float progress;
        [Min(0f)] public float turnBlend = 0.6f;
        public WheelVisual[] wheels = Array.Empty<WheelVisual>();

        private Vector3[] worldPoints;
        private readonly HashSet<Transform> seenWheels = new HashSet<Transform>();

        /// <summary>Apply a pose only when the entire authored configuration is valid.</summary>
        public bool TryApplyPose()
        {
            if (!visualRoot || visualRoot == transform || !visualRoot.IsChildOf(transform) ||
                points == null || points.Length < 2 || wheels == null) return false;

            if (worldPoints == null || worldPoints.Length != points.Length) worldPoints = new Vector3[points.Length];
            for (int i = 0; i < points.Length; i++) worldPoints[i] = transform.TransformPoint(points[i]);

            if (!RouteSampler.TrySample(worldPoints, progress, turnBlend, out var sample)) return false;
            Vector3 up = transform.up;
            if (Vector3.Cross(sample.forward, up).sqrMagnitude < 0.0001f) return false;

            seenWheels.Clear();
            foreach (var wheel in wheels)
            {
                if (wheel == null || !wheel.pivot || wheel.pivot == visualRoot ||
                    !wheel.pivot.IsChildOf(visualRoot) || !seenWheels.Add(wheel.pivot) ||
                    !RouteSampler.IsFinite(wheel.radius) || wheel.radius < 0.001f ||
                    !RouteSampler.IsFinite(wheel.localAxis) || !RouteSampler.IsFinite(wheel.restLocalEuler) ||
                    !RouteSampler.IsFinite(wheel.localAxis.sqrMagnitude) || wheel.localAxis.sqrMagnitude < 0.0001f ||
                    !RouteSampler.IsFinite(sample.distance / wheel.radius * Mathf.Rad2Deg))
                    return false;
            }

            visualRoot.SetPositionAndRotation(sample.position, Quaternion.LookRotation(sample.forward, up));
            foreach (var wheel in wheels)
            {
                float angle = (sample.distance / wheel.radius * Mathf.Rad2Deg) % 360f;
                wheel.pivot.localRotation = Quaternion.Euler(wheel.restLocalEuler) *
                    Quaternion.AngleAxis(angle, wheel.localAxis.normalized);
            }
            return true;
        }

        [ContextMenu("Apply authored pose")]
        public void ApplyPose()
        {
            if (!TryApplyPose()) Debug.LogWarning("Invalid vehicle choreography: check route, root and wheel bindings.", this);
        }

        [ContextMenu("Capture wheel rest rotations")]
        public void CaptureWheelRestRotations()
        {
            if (wheels == null) return;
            foreach (var wheel in wheels)
                if (wheel != null && wheel.pivot && visualRoot && wheel.pivot.IsChildOf(visualRoot))
                    wheel.restLocalEuler = wheel.pivot.localEulerAngles;
        }

        private void LateUpdate()
        {
            if (Application.IsPlaying(gameObject)) TryApplyPose();
        }

        private void OnDidApplyAnimationProperties() => TryApplyPose();

        private void OnDrawGizmosSelected()
        {
            if (points == null || points.Length < 2) return;
            Gizmos.color = Color.cyan;
            for (int i = 1; i < points.Length; i++)
                if (RouteSampler.IsFinite(points[i - 1]) && RouteSampler.IsFinite(points[i]))
                    Gizmos.DrawLine(transform.TransformPoint(points[i - 1]), transform.TransformPoint(points[i]));
        }
    }
}
