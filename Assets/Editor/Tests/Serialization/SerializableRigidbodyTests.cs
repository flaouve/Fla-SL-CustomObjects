using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Serialization
{
    public class SerializableRigidbodyTests
    {
        private GameObject _tempObject;

        [TearDown]
        public void TearDown()
        {
            if (_tempObject != null)
                Object.DestroyImmediate(_tempObject);
        }

        [Test]
        public void DefaultConstructor_HasExpectedDefaults()
        {
            SerializableRigidbody data = new SerializableRigidbody();

            Assert.IsFalse(data.IsKinematic);
            Assert.IsTrue(data.UseGravity);
            Assert.AreEqual(RigidbodyConstraints.None, data.Constraints);
            Assert.AreEqual(1f, data.Mass);
        }

        [Test]
        public void FromRigidbody_CopiesProperties()
        {
            _tempObject = new GameObject("RigidbodyTest");
            Rigidbody rb = _tempObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationZ;
            rb.mass = 42.5f;

            SerializableRigidbody data = new SerializableRigidbody(rb);

            Assert.IsTrue(data.IsKinematic);
            Assert.IsFalse(data.UseGravity);
            Assert.AreEqual(rb.constraints, data.Constraints);
            Assert.AreEqual(42.5f, data.Mass);
        }
    }
}
