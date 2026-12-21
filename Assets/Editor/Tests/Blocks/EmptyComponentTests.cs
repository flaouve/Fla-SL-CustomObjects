using UnityEngine;
using NUnit.Framework;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class EmptyComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_PreservesTransformAndStatic()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Empty.prefab"));
            sourceGo.name = "MyEmpty";
            sourceGo.isStatic = true;
            sourceGo.transform.SetParent(ParentObject.transform);
            sourceGo.transform.localPosition = new Vector3(1f, 2f, 3f);
            sourceGo.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
            sourceGo.transform.localScale = new Vector3(2f, 2f, 2f);

            EmptyComponent source = sourceGo.GetComponent<EmptyComponent>();
            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(BlockType.Empty, data.BlockType);
            Assert.AreEqual("MyEmpty", data.Name);
            Assert.AreEqual(true, data.Properties["Static"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            Assert.AreEqual("MyEmpty", decompiledGo.name);
            Assert.IsTrue(decompiledGo.isStatic);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), decompiledGo.transform.localPosition);
            Assert.AreEqual(new Vector3(2f, 2f, 2f), decompiledGo.transform.localScale);
        }
    }
}
