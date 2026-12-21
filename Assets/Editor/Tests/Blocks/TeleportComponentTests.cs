using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class TeleportComponentTests : BlockTestBase
    {
        private TeleportComponent CreateTeleport(string name, string id)
        {
            GameObject go = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Teleporter.prefab"));
            go.name = name;
            go.transform.SetParent(ParentObject.transform);
            TeleportComponent teleport = go.GetComponent<TeleportComponent>();
            teleport.Id = id;
            return teleport;
        }

        [Test]
        public void CompileAndDecompile_PreservesIdCooldownAndTargets()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            TeleportComponent linkedTarget = CreateTeleport("TargetTp", "tp_linked");
            source.Cooldown = 12.5f;
            source.TargetTeleporters = new[]
            {
                new TargetTeleport { Teleport = linkedTarget, Id = "stale_id" },
                new TargetTeleport { Id = "map_external_tp" },
            };

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(BlockType.Teleport, data.BlockType);
            Assert.AreEqual("tp_source", data.Properties["Id"]);
            Assert.AreEqual(12.5f, data.Properties["Cooldown"]);
            CollectionAssert.AreEqual(new[] { "tp_linked", "map_external_tp" }, (List<string>)data.Properties["Targets"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            TeleportComponent restored = decompiledGo.GetComponent<TeleportComponent>();
            Assert.AreEqual("tp_source", restored.Id);
            Assert.AreEqual(12.5f, restored.Cooldown, 0.001f);
            Assert.AreEqual(2, restored.TargetTeleporters.Length);
            Assert.AreEqual("tp_linked", restored.TargetTeleporters[0].Id);
            Assert.AreEqual("map_external_tp", restored.TargetTeleporters[1].Id);
        }

        [Test]
        public void Decompile_MissingCooldown_DefaultsToFiveSeconds()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            SchematicBlockData data = new SchematicBlockData
            {
                BlockType = BlockType.Teleport,
                Properties = new Dictionary<string, object>
                {
                    { "Id", "tp_default" },
                    { "Targets", new JArray() },
                },
            };

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            TeleportComponent restored = decompiledGo.GetComponent<TeleportComponent>();
            Assert.AreEqual("tp_default", restored.Id);
            Assert.AreEqual(5f, restored.Cooldown, 0.001f);
            Assert.IsEmpty(restored.TargetTeleporters);
        }

        [Test]
        public void Compile_EmptyTarget_ThrowsException()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            source.TargetTeleporters = new[] { new TargetTeleport { Id = "" } };

            Assert.Throws<Exception>(() => source.Compile(new SchematicBlockData()));
        }

        [Test]
        public void Compile_SelfTargetByReference_ThrowsException()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            source.TargetTeleporters = new[] { new TargetTeleport { Teleport = source } };

            Assert.Throws<Exception>(() => source.Compile(new SchematicBlockData()));
        }

        [Test]
        public void Compile_SelfTargetById_ThrowsException()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            source.TargetTeleporters = new[] { new TargetTeleport { Id = "tp_source" } };

            Assert.Throws<Exception>(() => source.Compile(new SchematicBlockData()));
        }

        [Test]
        public void Compile_DuplicateTargetId_ThrowsException()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            source.TargetTeleporters = new[]
            {
                new TargetTeleport { Id = "dup_id" },
                new TargetTeleport { Id = "dup_id" },
            };

            Assert.Throws<Exception>(() => source.Compile(new SchematicBlockData()));
        }

        [Test]
        public void Compile_NullTargetTeleporters_ExportsEmptyTargetsList()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            source.TargetTeleporters = null;

            SchematicBlockData data = new SchematicBlockData();
            Assert.DoesNotThrow(() => source.Compile(data));
            Assert.IsEmpty((List<string>)data.Properties["Targets"]);
        }

        [Test]
        public void Decompile_NullCooldownValue_DefaultsToFiveSeconds()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            SchematicBlockData data = new SchematicBlockData
            {
                BlockType = BlockType.Teleport,
                Properties = new Dictionary<string, object>
                {
                    { "Id", null },
                    { "Cooldown", null },
                    { "Targets", new JArray() },
                },
            };

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            TeleportComponent restored = decompiledGo.GetComponent<TeleportComponent>();
            Assert.IsNull(restored.Id);
            Assert.AreEqual(5f, restored.Cooldown, 0.001f);
            Assert.IsEmpty(restored.TargetTeleporters);
        }

        [Test]
        public void Decompile_NullProperties_UsesDefaultsWithoutThrowing()
        {
            TeleportComponent source = CreateTeleport("SourceTp", "tp_source");
            SchematicBlockData data = new SchematicBlockData
            {
                BlockType = BlockType.Teleport,
                Properties = null,
            };

            GameObject decompiledGo = null;
            Assert.DoesNotThrow(() => source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform));
            Track(decompiledGo);

            TeleportComponent restored = decompiledGo.GetComponent<TeleportComponent>();
            Assert.IsNull(restored.Id);
            Assert.AreEqual(5f, restored.Cooldown, 0.001f);
            Assert.IsEmpty(restored.TargetTeleporters);
        }
    }
}
