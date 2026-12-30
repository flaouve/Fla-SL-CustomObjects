using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class DoorComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_PreservesDoorProperties()
        {
            DoorComponent door = Track(DoorComponent.Create(DoorType.Hcz).gameObject).GetComponent<DoorComponent>();
            door.transform.SetParent(ParentObject.transform);
            door.DoorType = DoorType.Hcz;
            door.IsOpen = true;
            door.IsLocked = true;
            door.RequiredPermissions = KeycardPermissions.ArmoryLevelOne;
            door.RequireAll = false;

            SchematicBlockData data = new SchematicBlockData();
            door.Compile(data);

            Assert.AreEqual(BlockType.Door, data.BlockType);
            Assert.AreEqual(DoorType.Hcz, data.Properties["DoorType"]);
            Assert.AreEqual(true, data.Properties["IsOpen"]);
            Assert.AreEqual(true, data.Properties["IsLocked"]);
            Assert.AreEqual(KeycardPermissions.ArmoryLevelOne, data.Properties["RequiredPermissions"]);
            Assert.AreEqual(false, data.Properties["RequireAll"]);

            GameObject restoredGo = null;
            door.Decompile(ref restoredGo, RoundTripJson(data), ParentObject.transform);
            Track(restoredGo);

            DoorComponent restored = restoredGo.GetComponent<DoorComponent>();
            Assert.AreEqual(DoorType.Hcz, restored.DoorType);
            Assert.IsTrue(restored.IsOpen);
            Assert.IsTrue(restored.IsLocked);
            Assert.AreEqual(KeycardPermissions.ArmoryLevelOne, restored.RequiredPermissions);
            Assert.IsFalse(restored.RequireAll);
        }

        [Test]
        public void Decompile_UnknownDoorType_FallsBackToLcz()
        {
            DoorComponent door = Track(DoorComponent.Create(DoorType.Lcz).gameObject).GetComponent<DoorComponent>();
            door.transform.SetParent(ParentObject.transform);

            SchematicBlockData data = new SchematicBlockData
            {
                BlockType = BlockType.Door,
                Name = "UnknownDoor",
                Properties = new Dictionary<string, object>
                {
                    { "DoorType", 999 },
                },
            };

            GameObject restoredGo = null;
            Assert.DoesNotThrow(() => door.Decompile(ref restoredGo, RoundTripJson(data), ParentObject.transform));
            Track(restoredGo);

            DoorComponent restored = restoredGo.GetComponent<DoorComponent>();
            Assert.AreEqual(DoorType.Lcz, restored.DoorType);
            Assert.IsFalse(restored.IsOpen);
            Assert.IsFalse(restored.IsLocked);
            Assert.AreEqual(KeycardPermissions.None, restored.RequiredPermissions);
            Assert.IsTrue(restored.RequireAll);
        }
    }
}
