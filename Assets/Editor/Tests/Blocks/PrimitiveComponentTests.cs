using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class PrimitiveComponentTests : BlockTestBase
    {
        [TestCase("#FF0000FF", 1f, 0f, 0f, 1f)]
        [TestCase("00FF0080", 0f, 1f, 0f, 128f / 255f)]
        [TestCase("510:0:255:0.5", 2f, 0f, 1f, 0.5f)]
        public void GetColorFromString_ParsesHexAndHdr(string input, float r, float g, float b, float a)
        {
            Color parsed = PrimitiveComponent.GetColorFromString(input);

            Assert.AreEqual(r, parsed.r, 0.01f);
            Assert.AreEqual(g, parsed.g, 0.01f);
            Assert.AreEqual(b, parsed.b, 0.01f);
            Assert.AreEqual(a, parsed.a, 0.01f);
        }

        [TestCase("not-a-color")]
        [TestCase("")]
        [TestCase(null)]
        public void GetColorFromString_InvalidOrEmpty_ReturnsFallbackMagenta(string input)
        {
            Color parsed = PrimitiveComponent.GetColorFromString(input);

            Assert.AreEqual(Color.magenta * 3f, parsed);
        }

        [Test]
        public void CompileAndDecompile_PreservesFlagsAndHdrColor()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Primitives/Cube.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            PrimitiveComponent source = sourceGo.GetComponent<PrimitiveComponent>();
            source.Color = new Color(2f, 0.5f, 0.25f, 0.8f);
            source.Collidable = false;
            source.Visible = true;

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(BlockType.Primitive, data.BlockType);
            Assert.AreEqual(PrimitiveFlags.Visible, data.Properties["PrimitiveFlags"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            PrimitiveComponent restored = decompiledGo.GetComponent<PrimitiveComponent>();
            Assert.IsFalse(restored.Collidable);
            Assert.IsTrue(restored.Visible);
            Assert.AreEqual(2f, restored.Color.r, 0.02f);
            Assert.AreEqual(0.5f, restored.Color.g, 0.02f);
            Assert.AreEqual(0.25f, restored.Color.b, 0.02f);
            Assert.AreEqual(0.8f, restored.Color.a, 0.02f);
        }

        [TestCase(PrimitiveToyType.Cone)]
        [TestCase(PrimitiveToyType.Triangle)]
        [TestCase(PrimitiveToyType.TriangleSolid)]
        [TestCase(PrimitiveToyType.Triangle90)]
        [TestCase(PrimitiveToyType.Triangle90Solid)]
        public void CompileAndDecompile_SupportsNew150PrimitiveTypes(PrimitiveToyType expectedType)
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>($"Assets/Resources/Blocks/Primitives/{expectedType}.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            PrimitiveComponent source = sourceGo.GetComponent<PrimitiveComponent>();

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(BlockType.Primitive, data.BlockType);
            Assert.AreEqual(expectedType, data.Properties["PrimitiveType"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            Assert.IsNotNull(decompiledGo);
            Assert.AreEqual(expectedType.ToString(), decompiledGo.tag);
        }
    }
}
