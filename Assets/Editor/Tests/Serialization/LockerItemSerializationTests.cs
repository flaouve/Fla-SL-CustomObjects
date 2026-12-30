using Newtonsoft.Json;
using NUnit.Framework;

namespace FlaSLCustomObjects.Tests.EditMode.Serialization
{
    public class LockerItemSerializationTests
    {
        [Test]
        public void LockerLoot_RoundTripsThroughJson()
        {
            LockerLoot original = new LockerLoot
            {
                TargetItem = ItemType.Medkit,
                RemainingUses = 2,
                MinPerChamber = 1,
                MaxPerChamber = 3,
                ProbabilityPoints = 10,
            };

            string json = JsonConvert.SerializeObject(original);
            LockerLoot restored = JsonConvert.DeserializeObject<LockerLoot>(json);

            Assert.AreEqual(ItemType.Medkit, restored.TargetItem);
            Assert.AreEqual(2, restored.RemainingUses);
            Assert.AreEqual(1, restored.MinPerChamber);
            Assert.AreEqual(3, restored.MaxPerChamber);
            Assert.AreEqual(10, restored.ProbabilityPoints);
        }

        [Test]
        public void LockerChamber_RoundTripsThroughJson()
        {
            LockerChamber original = new LockerChamber
            {
                AcceptableItems = { ItemType.Coin, ItemType.KeycardJanitor },
                RequiredPermissions = KeycardPermissions.Checkpoints,
                IsOpen = true,
            };

            string json = JsonConvert.SerializeObject(original);
            LockerChamber restored = JsonConvert.DeserializeObject<LockerChamber>(json);

            CollectionAssert.AreEqual(original.AcceptableItems, restored.AcceptableItems);
            Assert.AreEqual(KeycardPermissions.Checkpoints, restored.RequiredPermissions);
            Assert.IsTrue(restored.IsOpen);
        }
    }
}
