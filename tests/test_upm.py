import json
import re
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


class PackageContract(unittest.TestCase):
    def setUp(self):
        self.component = json.loads((ROOT / "config/component.json").read_text())
        self.package = ROOT / self.component["source_paths"][0]
        self.manifest = json.loads((self.package / "package.json").read_text())
        self.contract = json.loads((ROOT / "config/api.json").read_text())

    def test_upm(self):
        self.assertEqual(self.contract["name"], self.manifest["name"])
        self.assertEqual(self.component["version"], self.manifest["version"])
        self.assertEqual(self.component["package_identifier"], self.manifest["name"])
        self.assertEqual(self.manifest["dependencies"], {
            d["name"]: d["version"] for d in self.component["dependencies"]})
        self.assertEqual({"com.unity.modules.animation", "com.unity.modules.physics"},
                         set(self.manifest["dependencies"]))
        self.assertIn("Pomianek", self.manifest["author"]["name"])

    def test_runtime_editor_boundary(self):
        runtime = json.loads((self.package / "Runtime/MatPom.Vehicles.Runtime.asmdef").read_text())
        editor = json.loads((self.package / "Editor/MatPom.Vehicles.Editor.asmdef").read_text())
        tests = json.loads((self.package / "Tests/Editor/MatPom.Vehicles.Editor.Tests.asmdef").read_text())
        self.assertNotIn("includePlatforms", runtime)
        self.assertEqual(["Editor"], editor["includePlatforms"])
        self.assertEqual(["Editor"], tests["includePlatforms"])
        self.assertIn(runtime["name"], editor["references"])
        self.assertIn(runtime["name"], tests["references"])
        text = "\n".join(p.read_text() for p in (self.package / "Runtime").glob("*.cs"))
        self.assertNotIn("using UnityEditor", text)
        self.assertNotRegex(text, r"\b(?:Rigidbody|WheelCollider|NavMeshAgent|Physics\.)\b")
        self.assertIn("TryApplyPose", text)

    def test_asset_metadata(self):
        guids = set()
        for meta in self.package.rglob("*.meta"):
            guid = re.search(r"^guid: ([a-f0-9]{32})$", meta.read_text(), re.M).group(1)
            self.assertNotIn(guid, guids)
            guids.add(guid)
            self.assertTrue(meta.with_suffix("").exists())
        for path in self.package.rglob("*"):
            if not path.name.endswith(".meta"):
                self.assertTrue(path.with_name(path.name + ".meta").is_file(), str(path))
        self.assertLessEqual(len((self.package / "README.md").read_text()), 10000)
