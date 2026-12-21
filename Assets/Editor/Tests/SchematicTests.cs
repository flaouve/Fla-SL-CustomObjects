using System;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FlaSLCustomObjects.Tests.EditMode
{
    public class SchematicTests
    {
        private GameObject _root;
        private string _tempExportDir;
        private string _originalExportPath;
        private bool _originalZip;

        [SetUp]
        public void SetUp()
        {
            _originalExportPath = SchematicManager.Config.ExportPath;
            _originalZip = SchematicManager.Config.ZipCompiledSchematics;
            _tempExportDir = Path.Combine(Path.GetTempPath(), "FlaSLTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempExportDir);

            SchematicManager.Config.ExportPath = _tempExportDir;
            SchematicManager.Config.ZipCompiledSchematics = false;
        }

        [TearDown]
        public void TearDown()
        {
            SchematicManager.Config.ExportPath = _originalExportPath;
            SchematicManager.Config.ZipCompiledSchematics = _originalZip;

            if (_root != null)
                UnityEngine.Object.DestroyImmediate(_root);

            if (!string.IsNullOrEmpty(_tempExportDir) && Directory.Exists(_tempExportDir))
                Directory.Delete(_tempExportDir, true);
        }

        [Test]
        public void Update_StripsSpacesAndResetsScale()
        {
            _root = new GameObject("My Schematic Name");
            Schematic schematic = _root.AddComponent<Schematic>();
            _root.transform.localScale = new Vector3(2f, 3f, 4f);

            LogAssert.Expect(LogType.Error, "<color=red>Do not change the scale of the root object!</color>");
            LogAssert.Expect(LogType.Error, "<color=red>Schematic name cannot contain spaces!</color>");

            schematic.Update();

            Assert.AreEqual(Vector3.one, _root.transform.localScale);
            Assert.AreEqual("MySchematicName", _root.name);
        }

        [Test]
        public void CompileSchematic_ExportsJsonAndSkipsEditorOnly()
        {
            _root = new GameObject("SampleSchematic");
            Schematic schematic = _root.AddComponent<Schematic>();

            GameObject included = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Empty.prefab");
            included.name = "IncludedBlock";
            included.transform.SetParent(_root.transform);

            GameObject ignored = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Empty.prefab");
            ignored.name = "IgnoredBlock";
            ignored.tag = "EditorOnly";
            ignored.transform.SetParent(_root.transform);

            schematic.CompileSchematic();

            string jsonPath = Path.Combine(_tempExportDir, "SampleSchematic", "SampleSchematic.json");
            Assert.IsTrue(File.Exists(jsonPath), "Expected compiled schematic JSON file to exist.");

            SchematicObjectDataList list = JsonConvert.DeserializeObject<SchematicObjectDataList>(File.ReadAllText(jsonPath));
            Assert.AreEqual(_root.transform.GetInstanceID(), list.RootObjectId);
            Assert.AreEqual(1, list.Blocks.Count);
            Assert.AreEqual("IncludedBlock", list.Blocks[0].Name);
        }

        [Test]
        public void CompileSchematic_WithRigidbody_WritesRigidbodiesJson()
        {
            _root = new GameObject("PhysicsSchematic");
            Schematic schematic = _root.AddComponent<Schematic>();
            Rigidbody rb = _root.AddComponent<Rigidbody>();
            rb.mass = 15f;

            schematic.CompileSchematic();

            string rbPath = Path.Combine(_tempExportDir, "PhysicsSchematic", "PhysicsSchematic-Rigidbodies.json");
            Assert.IsTrue(File.Exists(rbPath), "Expected Rigidbodies JSON file to exist.");
        }

        [TestCase("../escape")]
        [TestCase("..\\escape")]
        [TestCase("..")]
        public void CompileSchematic_InvalidPathTraversalName_ThrowsArgumentException(string unsafeName)
        {
            _root = new GameObject(unsafeName);
            Schematic schematic = _root.AddComponent<Schematic>();

            Assert.Throws<ArgumentException>(() => schematic.CompileSchematic());
        }

        [Test]
        public void CompileSchematic_ExportsTeleportsAsBlocksWithoutLegacyFile()
        {
            _root = new GameObject("TeleportSchematic");
            Schematic schematic = _root.AddComponent<Schematic>();

            GameObject tpA = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpA.name = "TeleportA";
            tpA.transform.SetParent(_root.transform);
            TeleportComponent compA = tpA.GetComponent<TeleportComponent>();
            compA.Id = "tp_a";

            GameObject tpB = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpB.name = "TeleportB";
            tpB.transform.SetParent(_root.transform);
            TeleportComponent compB = tpB.GetComponent<TeleportComponent>();
            compB.Id = "tp_b";

            compA.TargetTeleporters = new[] { new TargetTeleport { Teleport = compB } };

            schematic.CompileSchematic();

            string jsonPath = Path.Combine(_tempExportDir, "TeleportSchematic", "TeleportSchematic.json");
            string legacyPath = Path.Combine(_tempExportDir, "TeleportSchematic", "TeleportSchematic-Teleports.json");
            Assert.IsTrue(File.Exists(jsonPath), "Expected compiled schematic JSON file to exist.");
            Assert.IsFalse(File.Exists(legacyPath), "Legacy -Teleports.json should not be generated.");

            SchematicObjectDataList list = JsonConvert.DeserializeObject<SchematicObjectDataList>(File.ReadAllText(jsonPath));
            Assert.AreEqual(2, list.Blocks.Count);
            Assert.AreEqual(BlockType.Teleport, list.Blocks[0].BlockType);
            Assert.AreEqual(BlockType.Teleport, list.Blocks[1].BlockType);
        }

        [Test]
        public void CompileSchematic_DuplicateTeleportIds_ThrowsException()
        {
            _root = new GameObject("DupTeleportSchematic");
            Schematic schematic = _root.AddComponent<Schematic>();

            GameObject tpA = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpA.name = "TeleportA";
            tpA.transform.SetParent(_root.transform);
            tpA.GetComponent<TeleportComponent>().Id = "same_id";

            GameObject tpB = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpB.name = "TeleportB";
            tpB.transform.SetParent(_root.transform);
            tpB.GetComponent<TeleportComponent>().Id = "same_id";

            Assert.Throws<Exception>(() => schematic.CompileSchematic());
        }

        [Test]
        public void CompileSchematic_DuplicateTeleportIdOnEditorOnly_Succeeds()
        {
            _root = new GameObject("EditorOnlyTeleportSchematic");
            Schematic schematic = _root.AddComponent<Schematic>();

            GameObject tpA = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpA.name = "TeleportA";
            tpA.transform.SetParent(_root.transform);
            tpA.GetComponent<TeleportComponent>().Id = "same_id";

            GameObject tpB = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpB.name = "TeleportB";
            tpB.tag = "EditorOnly";
            tpB.transform.SetParent(_root.transform);
            tpB.GetComponent<TeleportComponent>().Id = "same_id";

            Assert.DoesNotThrow(() => schematic.CompileSchematic());
        }

        [Test]
        public void CompileSchematic_EmptyTeleportId_ThrowsException()
        {
            _root = new GameObject("EmptyIdTeleportSchematic");
            Schematic schematic = _root.AddComponent<Schematic>();

            GameObject tpA = SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab");
            tpA.name = "TeleportA";
            tpA.transform.SetParent(_root.transform);
            tpA.GetComponent<TeleportComponent>().Id = "";

            Assert.Throws<Exception>(() => schematic.CompileSchematic());
        }
    }
}
