using System;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Serialization
{
    public class SerializableVectorTests
    {
        [Test]
        public void FromVector3_PreservesAllAxesAndRoundTrips()
        {
            Vector3 source = new Vector3(1.5f, -2.25f, 3.75f);
            SerializableVector serialized = source;

            Assert.AreEqual(1.5f, serialized.x);
            Assert.AreEqual(-2.25f, serialized.y);
            Assert.AreEqual(3.75f, serialized.z);

            Vector3 roundTripped = serialized;
            Assert.AreEqual(source, roundTripped);
        }

        [Test]
        public void FromVector2_SetsZNullAndRoundTrips()
        {
            Vector2 source = new Vector2(10f, 20f);
            SerializableVector serialized = source;

            Assert.AreEqual(10f, serialized.x);
            Assert.AreEqual(20f, serialized.y);
            Assert.IsNull(serialized.z);

            Vector2 roundTripped = serialized;
            Assert.AreEqual(source, roundTripped);
        }

        [Test]
        public void ToVector3_WhenZIsNull_ThrowsInvalidOperationException()
        {
            SerializableVector vec2 = new SerializableVector(1f, 2f);

            Assert.Throws<InvalidOperationException>(() =>
            {
                Vector3 _ = vec2;
            });
        }
    }
}
