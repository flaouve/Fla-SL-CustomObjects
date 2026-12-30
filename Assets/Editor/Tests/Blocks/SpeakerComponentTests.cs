using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class SpeakerComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_PreservesAudioSourceSettings()
        {
            SpeakerComponent speaker = Track(SpeakerComponent.Create().gameObject).GetComponent<SpeakerComponent>();
            speaker.transform.SetParent(ParentObject.transform);
            AudioSource source = speaker.GetComponent<AudioSource>();
            source.volume = 0.42f;
            source.loop = false;
            source.spatialBlend = 0f;
            source.minDistance = 2.5f;
            source.maxDistance = 30f;

            SchematicBlockData data = new SchematicBlockData();
            speaker.Compile(data);

            Assert.AreEqual(BlockType.Speaker, data.BlockType);
            Assert.AreEqual(0.42f, (float)data.Properties["Volume"], 0.001f);
            Assert.AreEqual(false, data.Properties["Loop"]);
            Assert.AreEqual(false, data.Properties["IsSpatial"]);
            Assert.AreEqual(2.5f, (float)data.Properties["MinDistance"], 0.001f);
            Assert.AreEqual(30f, (float)data.Properties["MaxDistance"], 0.001f);

            GameObject restoredGo = null;
            speaker.Decompile(ref restoredGo, RoundTripJson(data), ParentObject.transform);
            Track(restoredGo);

            AudioSource restored = restoredGo.GetComponent<AudioSource>();
            Assert.AreEqual(0.42f, restored.volume, 0.001f);
            Assert.IsFalse(restored.loop);
            Assert.AreEqual(0f, restored.spatialBlend, 0.001f);
            Assert.AreEqual(2.5f, restored.minDistance, 0.001f);
            Assert.AreEqual(30f, restored.maxDistance, 0.001f);
        }
    }
}
