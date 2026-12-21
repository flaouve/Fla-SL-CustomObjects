using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class LockerComponentTests : BlockTestBase
    {
        [Test]
        public void Compile_SerializesChambersAndMetadata()
        {
            GameObject lockerGo = CreateObject("TestLocker");
            lockerGo.transform.SetParent(ParentObject.transform);
            LockerComponent locker = lockerGo.AddComponent<LockerComponent>();
            locker.LockerType = LockerType.Misc;
            locker.ShuffleChambers = false;
            locker.KeycardPermissions = KeycardPermissions.Checkpoints;
            locker.OpenedChambers = 1;
            locker.InteractLock = true;
            locker.Chance = 65f;
            locker.Chambers = new[]
            {
                new LockerChamber
                {
                    PossibleItems = new List<LockerItem>
                    {
                        new LockerItem { ItemType = ItemType.Coin, Count = 2, Chance = 100f }
                    }
                }
            };

            SchematicBlockData data = new SchematicBlockData();
            locker.Compile(data);

            Assert.AreEqual(BlockType.Locker, data.BlockType);
            Assert.AreEqual(LockerType.Misc, data.Properties["LockerType"]);
            Assert.AreEqual(false, data.Properties["ShuffleChambers"]);
            Assert.AreEqual(KeycardPermissions.Checkpoints, data.Properties["KeycardPermissions"]);
            Assert.AreEqual((ushort)1, data.Properties["OpenedChambers"]);
            Assert.AreEqual(true, data.Properties["InteractLock"]);
            Assert.AreEqual(65f, data.Properties["Chance"]);
            Assert.IsTrue(data.Properties.ContainsKey("Static"));
        }
    }
}
