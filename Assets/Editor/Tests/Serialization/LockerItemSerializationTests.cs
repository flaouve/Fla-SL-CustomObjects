using NUnit.Framework;

namespace FlaSLCustomObjects.Tests.EditMode.Serialization
{
    public class LockerItemSerializationTests
    {
        [Test]
        public void StandardItem_RoundTripsThroughSerializableLockerItem()
        {
            LockerItem original = new LockerItem
            {
                ItemType = ItemType.Medkit,
                CustomItem = string.Empty,
                Count = 3,
                Chance = 75f
            };

            SerializableLockerItem serialized = new SerializableLockerItem(original);

            Assert.AreEqual(nameof(ItemType.Medkit), serialized.Item);
            Assert.AreEqual(3u, serialized.Count);
            Assert.AreEqual(75f, serialized.Chance);

            LockerItem restored = new LockerItem(serialized);

            Assert.AreEqual(ItemType.Medkit, restored.ItemType);
            Assert.IsNull(restored.CustomItem);
            Assert.AreEqual(3u, restored.Count);
            Assert.AreEqual(75f, restored.Chance);
        }

        [Test]
        public void CustomItem_TakesPrecedenceAndRoundTrips()
        {
            LockerItem original = new LockerItem
            {
                ItemType = ItemType.KeycardJanitor,
                CustomItem = "CustomSuperCard",
                Count = 1,
                Chance = 50f
            };

            SerializableLockerItem serialized = new SerializableLockerItem(original);
            Assert.AreEqual("CustomSuperCard", serialized.Item);

            LockerItem restored = new LockerItem(serialized);
            Assert.AreEqual("CustomSuperCard", restored.CustomItem);
            Assert.AreEqual(1u, restored.Count);
            Assert.AreEqual(50f, restored.Chance);
        }
    }
}
