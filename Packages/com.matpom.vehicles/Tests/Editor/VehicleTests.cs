using System.IO;
using MatPom.Vehicles.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MatPom.Vehicles.Tests
{
    public sealed class VehicleTests
    {
        [Test]
        public void DistanceProgressUsesSegmentLengths()
        {
            var points = new[] { Vector3.zero, new Vector3(0, 0, 2), new Vector3(8, 0, 2) };
            Assert.That(RouteSampler.TrySample(points, .5f, 0f, out var sample), Is.True);
            Assert.That(sample.length, Is.EqualTo(10f));
            Assert.That(sample.distance, Is.EqualTo(5f));
            Assert.That(Vector3.Distance(sample.position, new Vector3(3, 0, 2)), Is.LessThan(.0001f));
            Assert.That(Vector3.Distance(sample.forward, Vector3.right), Is.LessThan(.0001f));
        }

        [TestCase(-2f, 0f)]
        [TestCase(2f, 10f)]
        public void ProgressIsClamped(float progress, float expected)
        {
            Assert.That(RouteSampler.TrySample(new[] { Vector3.zero, Vector3.forward * 10 },
                progress, 1f, out var sample), Is.True);
            Assert.That(sample.distance, Is.EqualTo(expected));
            Assert.That(sample.position.z, Is.EqualTo(expected));
        }

        [Test]
        public void InvalidInputsFailClosed()
        {
            Assert.That(RouteSampler.TrySample(null, 0f, 0f, out _), Is.False);
            Assert.That(RouteSampler.TrySample(new[] { Vector3.zero }, 0f, 0f, out _), Is.False);
            Assert.That(RouteSampler.TrySample(new[] { Vector3.zero, Vector3.zero }, .5f, 1f, out _), Is.False);
            Assert.That(RouteSampler.TrySample(new[] { Vector3.zero, Vector3.forward }, float.NaN, 0f, out _), Is.False);
            Assert.That(RouteSampler.TrySample(new[] { Vector3.zero, new Vector3(float.PositiveInfinity, 0, 0) }, .5f, 0f, out _), Is.False);
            Assert.That(RouteSampler.TrySample(new[] { Vector3.zero, Vector3.forward }, .5f, -1f, out _), Is.False);
        }

        [Test]
        public void CornerHeadingBlendsVisualTangents()
        {
            var points = new[] { Vector3.zero, Vector3.forward * 5, Vector3.forward * 5 + Vector3.right * 5 };
            Assert.That(RouteSampler.TrySample(points, .5f, 1f, out var sample), Is.True);
            Assert.That(Vector3.Angle(sample.forward, (Vector3.forward + Vector3.right).normalized), Is.LessThan(.01f));
            Assert.That(Vector3.Distance(sample.position, points[1]), Is.LessThan(.0001f));
        }

        [Test]
        public void AuthoredPoseCanBeScrubbedOutOfOrder()
        {
            var root = new GameObject("Route");
            try
            {
                var visual = new GameObject("Visual").transform;
                visual.SetParent(root.transform, false);
                var wheel = new GameObject("Wheel").transform;
                wheel.SetParent(visual, false);
                var driver = root.AddComponent<VehicleChoreography>();
                driver.visualRoot = visual;
                driver.points = new[] { Vector3.zero, Vector3.forward * 10 };
                driver.wheels = new[] { new VehicleChoreography.WheelVisual {
                    pivot = wheel, radius = .5f, localAxis = Vector3.right
                }};
                root.transform.position = new Vector3(5, 0, 4);
                driver.progress = .25f;
                Assert.That(driver.TryApplyPose(), Is.True);
                var firstPosition = visual.position;
                var firstRotation = wheel.localRotation;
                Assert.That(Vector3.Distance(firstPosition, new Vector3(5, 0, 6.5f)), Is.LessThan(.0001f));
                Assert.That(Quaternion.Angle(firstRotation, Quaternion.AngleAxis(5 * Mathf.Rad2Deg, Vector3.right)), Is.LessThan(.1f));
                driver.progress = 1;
                Assert.That(driver.TryApplyPose(), Is.True);
                driver.progress = .25f;
                Assert.That(driver.TryApplyPose(), Is.True);
                Assert.That(Vector3.Distance(firstPosition, visual.position), Is.LessThan(.0001f));
                Assert.That(Quaternion.Angle(firstRotation, wheel.localRotation), Is.LessThan(.1f));

                // Invalid binding cannot move even the valid part of the vehicle.
                driver.wheels[0].radius = 0;
                driver.progress = .8f;
                Assert.That(driver.TryApplyPose(), Is.False);
                Assert.That(Vector3.Distance(firstPosition, visual.position), Is.LessThan(.0001f));
            }
            finally { Object.DestroyImmediate(root); }
        }

        [Test]
        public void DemoGenerationDoesNotSaveUnrelatedOrOverwriteExistingAssets()
        {
            string fixturePath = "Assets/VehicleIsolation-" + System.Guid.NewGuid().ToString("N") + ".anim";
            var unrelated = new AnimationClip { frameRate = 24f };
            string firstFolder = null, secondFolder = null;
            try
            {
                AssetDatabase.CreateAsset(unrelated, fixturePath);
                AssetDatabase.SaveAssetIfDirty(unrelated);
                byte[] original = File.ReadAllBytes(fixturePath);
                unrelated.frameRate = 48f;
                EditorUtility.SetDirty(unrelated);
                Assert.That(EditorUtility.IsDirty(unrelated), Is.True);

                firstFolder = Path.GetDirectoryName(VehicleDemoBuilder.CreateDemoAsset());
                Assert.That(EditorUtility.IsDirty(unrelated), Is.True);
                CollectionAssert.AreEqual(original, File.ReadAllBytes(fixturePath));

                // Preserve both authored edits and every other asset of the first generation.
                string firstClipPath = firstFolder.Replace('\\', '/') + "/Drive.anim";
                var firstClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(firstClipPath);
                firstClip.frameRate = 15f;
                EditorUtility.SetDirty(firstClip);
                AssetDatabase.SaveAssetIfDirty(firstClip);
                string[] files = Directory.GetFiles(firstFolder);
                byte[][] bytes = System.Array.ConvertAll(files, File.ReadAllBytes);

                secondFolder = Path.GetDirectoryName(VehicleDemoBuilder.CreateDemoAsset());
                Assert.That(secondFolder, Is.Not.EqualTo(firstFolder));
                Assert.That(EditorUtility.IsDirty(unrelated), Is.True);
                Assert.That(unrelated.frameRate, Is.EqualTo(48f));
                CollectionAssert.AreEqual(original, File.ReadAllBytes(fixturePath));
                CollectionAssert.AreEquivalent(files, Directory.GetFiles(firstFolder));
                for (int i = 0; i < files.Length; i++)
                    CollectionAssert.AreEqual(bytes[i], File.ReadAllBytes(files[i]), files[i]);
            }
            finally
            {
                if (secondFolder != null) AssetDatabase.DeleteAsset(secondFolder.Replace('\\', '/'));
                if (firstFolder != null) AssetDatabase.DeleteAsset(firstFolder.Replace('\\', '/'));
                AssetDatabase.DeleteAsset(fixturePath);
                if (unrelated && !AssetDatabase.Contains(unrelated)) Object.DestroyImmediate(unrelated);
            }
        }

        [Test]
        public void DemoPrefabAndClipAreLocalAndPassive()
        {
            string prefabPath = VehicleDemoBuilder.CreateDemoAsset();
            string folder = Path.GetDirectoryName(prefabPath).Replace('\\', '/');
            GameObject instance = null;
            try
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(folder + "/Drive.anim");
                Assert.That(prefab, Is.Not.Null);
                Assert.That(clip, Is.Not.Null);
                Assert.That(clip.length, Is.EqualTo(8f).Within(.01f));
                Assert.That(prefab.GetComponentsInChildren<Collider>(true), Is.Empty);
                Assert.That(prefab.GetComponentsInChildren<Rigidbody>(true), Is.Empty);
                Assert.That(prefab.GetComponent<Animator>().runtimeAnimatorController, Is.Null);
                instance = Object.Instantiate(prefab);
                var driver = instance.GetComponent<VehicleChoreography>();
                Assert.That(driver.wheels.Length, Is.EqualTo(4));
                Assert.That(driver.visualRoot.Find("CameraAnchor"), Is.Not.Null);
                clip.SampleAnimation(instance, 4f);
                Assert.That(driver.progress, Is.EqualTo(.5f).Within(.001f));
                Assert.That(driver.TryApplyPose(), Is.True);
                Assert.That(Vector3.Distance(driver.visualRoot.position, instance.transform.position), Is.GreaterThan(1f));
            }
            finally
            {
                if (instance) Object.DestroyImmediate(instance);
                AssetDatabase.DeleteAsset(folder);
            }
        }
    }
}
