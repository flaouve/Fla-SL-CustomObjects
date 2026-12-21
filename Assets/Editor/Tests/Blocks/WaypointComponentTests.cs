using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class WaypointComponentTests : BlockTestBase
    {
        [Test]
        public void Compile_PreservesPriorityAndStaticProperty()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Waypoint.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            sourceGo.isStatic = true;
            WaypointComponent source = sourceGo.GetComponent<WaypointComponent>();
            source.Priority = 128;

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(128, data.Properties["Priority"]);
            Assert.IsTrue(data.Properties.ContainsKey("Static"));
            Assert.AreEqual(true, data.Properties["Static"]);
        }

        [Test]
        public void Decompile_WritesPriorityToSpawnedInstanceNotBuilder()
        {
            GameObject builderGo = CreateObject("BuilderWaypoint");
            WaypointComponent builder = builderGo.AddComponent<WaypointComponent>();
            builder.Priority = 255;

            SchematicBlockData data = new SchematicBlockData
            {
                Name = "RestoredWaypoint",
                Position = Vector3.zero,
                Rotation = Vector3.zero,
                Scale = Vector3.one,
                BlockType = BlockType.Waypoint,
                Properties = new Dictionary<string, object> { { "Priority", 42 } }
            };

            GameObject decompiledGo = null;
            builder.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            Assert.AreEqual(255, builder.Priority);
            Assert.AreEqual(42, decompiledGo.GetComponent<WaypointComponent>().Priority);
        }
    }
}
