using UnityEditor;
using UnityEngine;

namespace MatPom.Vehicles.Editor
{
    [CustomEditor(typeof(VehicleChoreography))]
    public sealed class VehicleChoreographyEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var vehicle = (VehicleChoreography)target;
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Capture wheel rest rotations"))
                {
                    Undo.RecordObject(vehicle, "Capture wheel rest");
                    vehicle.CaptureWheelRestRotations();
                    EditorUtility.SetDirty(vehicle);
                }
                if (GUILayout.Button("Apply authored pose"))
                {
                    if (vehicle.visualRoot && vehicle.visualRoot.IsChildOf(vehicle.transform))
                        Undo.RegisterFullObjectHierarchyUndo(vehicle.visualRoot.gameObject, "Apply vehicle pose");
                    vehicle.ApplyPose();
                }
            }
        }
    }
}
