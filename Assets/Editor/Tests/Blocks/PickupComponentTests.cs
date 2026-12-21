using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class PickupComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_PreservesLockedAndProperties()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Pickup.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            PickupComponent source = sourceGo.GetComponent<PickupComponent>();
            source.ItemType = ItemType.KeycardO5;
            source.CustomItem = "TestCard";
            source.AttachmentsCode = "-1";
            source.Chance = 80f;
            source.NumberOfUses = 3;
            source.Locked = true;

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.IsTrue(data.Properties.ContainsKey("Locked"));
            Assert.AreEqual(true, data.Properties["Locked"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            PickupComponent restored = decompiledGo.GetComponent<PickupComponent>();
            Assert.AreEqual(ItemType.KeycardO5, restored.ItemType);
            Assert.AreEqual("TestCard", restored.CustomItem);
            Assert.AreEqual("-1", restored.AttachmentsCode);
            Assert.AreEqual(80f, restored.Chance, 0.01f);
            Assert.AreEqual(3, restored.NumberOfUses);
            Assert.IsTrue(restored.Locked);
        }

        [Test]
        public void Compile_WhenUnlocked_OmitsLockedKey()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Pickup.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            PickupComponent source = sourceGo.GetComponent<PickupComponent>();
            source.Locked = false;

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.IsFalse(data.Properties.ContainsKey("Locked"));
        }
    }
}
