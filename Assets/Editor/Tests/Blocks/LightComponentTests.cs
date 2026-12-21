using System;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class LightComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_AppliesMultipliersAndPreservesProperties()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Lights/Point Light.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            Light sourceLight = sourceGo.GetComponent<Light>();
            sourceLight.color = new Color(1f, 0.5f, 0.25f, 1f);
            sourceLight.intensity = 2f;
            sourceLight.range = 5f;
            sourceLight.shadows = LightShadows.Soft;

            LightComponent source = sourceGo.GetComponent<LightComponent>();
            source.GameIntensityMultiplier = 100f;
            source.GameRangeMultiplier = 10f;

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(BlockType.Light, data.BlockType);
            Assert.AreEqual(200f, Convert.ToSingle(data.Properties["Intensity"]), 0.01f);
            Assert.AreEqual(50f, Convert.ToSingle(data.Properties["Range"]), 0.01f);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            Light restoredLight = decompiledGo.GetComponent<Light>();
            Assert.AreEqual(2f, restoredLight.intensity, 0.01f);
            Assert.AreEqual(5f, restoredLight.range, 0.01f);
            Assert.AreEqual(LightShadows.Soft, restoredLight.shadows);
        }

        [Test]
        public void Decompile_ZeroMultiplier_DoesNotProduceNaNOrInfinity()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Lights/Point Light.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            LightComponent source = sourceGo.GetComponent<LightComponent>();

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            source.GameIntensityMultiplier = 0f;
            source.GameRangeMultiplier = 0f;

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            Light restoredLight = decompiledGo.GetComponent<Light>();
            Assert.IsFalse(float.IsNaN(restoredLight.intensity) || float.IsInfinity(restoredLight.intensity));
            Assert.IsFalse(float.IsNaN(restoredLight.range) || float.IsInfinity(restoredLight.range));
        }
    }
}
