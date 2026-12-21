using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class WorkstationComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_PreservesIsInteractable()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Workstation.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            WorkstationComponent source = sourceGo.GetComponent<WorkstationComponent>();
            source.IsInteractable = false;

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(false, data.Properties["IsInteractable"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            Assert.IsFalse(decompiledGo.GetComponent<WorkstationComponent>().IsInteractable);
        }
    }
}
