using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace MatPom.Vehicles.Editor
{
    /// <summary>Local, neutral demonstration prefab and authored animation.</summary>
    public static class VehicleDemoBuilder
    {
        public const string Output = "Assets/GeneratedVehicles";

        [MenuItem("Tools/Vehicles/Create Demo Prefab")]
        public static void GenerateDemo()
        {
            string path = CreateDemoAsset();
            Debug.Log("Vehicle demo prefab: " + path + "; companion Drive.anim in the same folder.");
            if (!Application.isBatchMode) Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        [MenuItem("Tools/Vehicles/Place Demo In Scene")]
        public static void PlaceDemo()
        {
            string path = CreateDemoAsset();
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            if (!instance) throw new IOException("Cannot instantiate generated vehicle prefab.");
            Undo.RegisterCreatedObjectUndo(instance, "Place vehicle demo");
            Selection.activeGameObject = instance;
        }

        public static string CreateDemoAsset()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Create the demo in Edit Mode.");
            if (!AssetDatabase.IsValidFolder(Output) && string.IsNullOrEmpty(AssetDatabase.CreateFolder("Assets", "GeneratedVehicles")))
                throw new IOException("Cannot create " + Output);
            string id = Guid.NewGuid().ToString("N");
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(Output, id)))
                throw new IOException("Cannot create vehicle demo folder.");
            string folder = Output + "/" + id;
            string prefabPath = folder + "/DeliveryVan.prefab";
            string clipPath = folder + "/Drive.anim";
            var scene = default(Scene);
            GameObject root = null;
            AnimationClip clip = null;
            bool complete = false;
            try
            {
                scene = EditorSceneManager.NewPreviewScene();
                var body = MaterialAsset(folder, "Body", new Color(.15f, .43f, .64f));
                var glass = MaterialAsset(folder, "Windows", new Color(.09f, .13f, .18f));
                var tire = MaterialAsset(folder, "Tires", new Color(.045f, .045f, .045f));
                var trim = MaterialAsset(folder, "Trim", new Color(.65f, .65f, .68f));
                root = new GameObject("DeliveryVanRoute");
                SceneManager.MoveGameObjectToScene(root, scene);
                root.AddComponent<Animator>().applyRootMotion = false;
                var choreography = root.AddComponent<VehicleChoreography>();
                var visual = Child(root.transform, scene, "Vehicle");
                choreography.visualRoot = visual;
                choreography.points = new[] { Vector3.zero, new Vector3(0, 0, 8), new Vector3(2, 0, 12), new Vector3(8, 0, 14), new Vector3(16, 0, 14) };
                choreography.turnBlend = 1.25f;

                Part(visual, scene, PrimitiveType.Cube, "Body", new Vector3(0, .84f, 0), new Vector3(1.7f, .75f, 3.8f), body);
                Part(visual, scene, PrimitiveType.Cube, "Cargo", new Vector3(0, 1.40f, -.65f), new Vector3(1.7f, .95f, 2.45f), body);
                Part(visual, scene, PrimitiveType.Cube, "Cabin", new Vector3(0, 1.33f, 1.03f), new Vector3(1.6f, .8f, .95f), glass);
                Part(visual, scene, PrimitiveType.Cube, "FrontTrim", new Vector3(0, .64f, 1.91f), new Vector3(1.65f, .16f, .1f), trim);
                var anchor = Child(visual, scene, "CameraAnchor");
                anchor.localPosition = new Vector3(0, 1.25f, 0);

                choreography.wheels = new VehicleChoreography.WheelVisual[4];
                int index = 0;
                foreach (float x in new[] { -.86f, .86f })
                foreach (float z in new[] { -1.32f, 1.32f })
                {
                    var wheel = Part(visual, scene, PrimitiveType.Cylinder, "Wheel" + index,
                        new Vector3(x, .4f, z), new Vector3(.8f, .13f, .8f), tire);
                    wheel.localRotation = Quaternion.Euler(0, 0, 90);
                    choreography.wheels[index++] = new VehicleChoreography.WheelVisual {
                        pivot = wheel, radius = .4f, localAxis = Vector3.down, restLocalEuler = wheel.localEulerAngles
                    };
                }
                if (!choreography.TryApplyPose()) throw new InvalidOperationException("Invalid generated vehicle pose.");
                if (!PrefabUtility.SaveAsPrefabAsset(root, prefabPath))
                    throw new IOException("Cannot save vehicle demo prefab.");
                clip = new AnimationClip { name = "Drive", frameRate = 30 };
                AnimationUtility.SetEditorCurve(clip,
                    EditorCurveBinding.FloatCurve("", typeof(VehicleChoreography), nameof(VehicleChoreography.progress)),
                    AnimationCurve.Linear(0f, 0f, 8f, 1f));
                AssetDatabase.CreateAsset(clip, clipPath);
                // CreateAsset and SaveAsPrefabAsset persist only the newly generated assets.
                complete = true;
                return prefabPath;
            }
            finally
            {
                try
                {
                    if (root) Object.DestroyImmediate(root);
                    if (clip && !AssetDatabase.Contains(clip)) Object.DestroyImmediate(clip);
                }
                finally
                {
                    if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
                    if (!complete) AssetDatabase.DeleteAsset(folder);
                }
            }
        }

        private static Material MaterialAsset(string folder, string name, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (!shader) throw new InvalidOperationException("No compatible Lit shader.");
            var material = new Material(shader) { name = name, color = color };
            AssetDatabase.CreateAsset(material, folder + "/" + name + ".mat");
            return material;
        }

        private static Transform Child(Transform parent, Scene scene, string name)
        {
            var child = new GameObject(name);
            SceneManager.MoveGameObjectToScene(child, scene);
            child.transform.SetParent(parent, false);
            return child.transform;
        }

        private static Transform Part(Transform parent, Scene scene, PrimitiveType type,
            string name, Vector3 position, Vector3 scale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            SceneManager.MoveGameObjectToScene(part, scene);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            var collider = part.GetComponent<Collider>();
            if (collider) Object.DestroyImmediate(collider);
            return part.transform;
        }
    }
}
