using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class LockerComponentTests : BlockTestBase
    {
        [Test]
        public void Compile_DefaultSettings_SerializesOnlyLockerTypeAndChance()
        {
            GameObject lockerGo = CreateObject("DefaultLocker");
            lockerGo.transform.SetParent(ParentObject.transform);
            LockerComponent locker = lockerGo.AddComponent<LockerComponent>();
            locker.LockerType = LockerType.Misc;
            locker.Chance = 65f;
            locker.CustomSettings = false;

            SchematicBlockData data = new SchematicBlockData();
            locker.Compile(data);

            Assert.AreEqual(BlockType.Locker, data.BlockType);
            Assert.AreEqual(LockerType.Misc, data.Properties["LockerType"]);
            Assert.AreEqual(65f, data.Properties["Chance"]);
            Assert.IsFalse(data.Properties.ContainsKey("Loot"));
            Assert.IsFalse(data.Properties.ContainsKey("Chambers"));
            Assert.IsFalse(data.Properties.ContainsKey("MinChambersToFill"));
            Assert.IsFalse(data.Properties.ContainsKey("MaxChambersToFill"));
        }

        [Test]
        public void CompileAndDecompile_CustomSettings_RoundTripsLootAndChambers()
        {
            GameObject lockerGo = CreateObject("CustomLocker");
            lockerGo.transform.SetParent(ParentObject.transform);
            LockerComponent locker = lockerGo.AddComponent<LockerComponent>();
            locker.LockerType = LockerType.Misc;
            locker.Chance = 80f;
            locker.CustomSettings = true;
            locker.MinChambersToFill = 1;
            locker.MaxChambersToFill = 2;
            locker.Loot = new List<LockerLoot>
            {
                new LockerLoot
                {
                    TargetItem = ItemType.Medkit,
                    RemainingUses = 2,
                    MinPerChamber = 1,
                    MaxPerChamber = 1,
                    ProbabilityPoints = 5,
                }
            };
            locker.ChamberSettings = new List<LockerChamber>
            {
                new LockerChamber
                {
                    AcceptableItems = new List<ItemType> { ItemType.Medkit },
                    RequiredPermissions = KeycardPermissions.Checkpoints,
                    IsOpen = true,
                }
            };

            SchematicBlockData data = new SchematicBlockData();
            locker.Compile(data);

            Assert.AreEqual(BlockType.Locker, data.BlockType);
            Assert.AreEqual(LockerType.Misc, data.Properties["LockerType"]);
            Assert.AreEqual(80f, data.Properties["Chance"]);
            Assert.AreEqual(1, data.Properties["MinChambersToFill"]);
            Assert.AreEqual(2, data.Properties["MaxChambersToFill"]);
            Assert.IsTrue(data.Properties.ContainsKey("Loot"));
            Assert.IsTrue(data.Properties.ContainsKey("Chambers"));

            GameObject restoredGo = null;
            locker.Decompile(ref restoredGo, RoundTripJson(data), ParentObject.transform);
            Track(restoredGo);

            LockerComponent restored = restoredGo.GetComponent<LockerComponent>();
            Assert.AreEqual(LockerType.Misc, restored.LockerType);
            Assert.AreEqual(80f, restored.Chance, 0.001f);
            Assert.IsTrue(restored.CustomSettings);
            Assert.AreEqual(1, restored.MinChambersToFill);
            Assert.AreEqual(2, restored.MaxChambersToFill);
            Assert.AreEqual(1, restored.Loot.Count);
            Assert.AreEqual(ItemType.Medkit, restored.Loot[0].TargetItem);
            Assert.AreEqual(1, restored.ChamberSettings.Count);
            Assert.IsTrue(restored.ChamberSettings[0].IsOpen);
            Assert.AreEqual(KeycardPermissions.Checkpoints, restored.ChamberSettings[0].RequiredPermissions);
        }

        [Test]
        public void Decompile_LegacyDictionaryChambers_FallsBackWithoutThrowing()
        {
            GameObject lockerGo = CreateObject("LegacyLocker");
            lockerGo.transform.SetParent(ParentObject.transform);
            LockerComponent locker = lockerGo.AddComponent<LockerComponent>();

            SchematicBlockData data = new SchematicBlockData
            {
                BlockType = BlockType.Locker,
                Name = "LegacyLocker",
                Properties = new Dictionary<string, object>
                {
                    { "LockerType", (int)LockerType.Misc },
                    { "Chance", 50f },
                    { "Chambers", new JObject { { "0", new JArray() } } },
                },
            };

            GameObject restoredGo = null;
            Assert.DoesNotThrow(() => locker.Decompile(ref restoredGo, RoundTripJson(data), ParentObject.transform));
            Track(restoredGo);

            LockerComponent restored = restoredGo.GetComponent<LockerComponent>();
            Assert.IsFalse(restored.CustomSettings);
            Assert.AreEqual(50f, restored.Chance, 0.001f);
        }
    }
}
