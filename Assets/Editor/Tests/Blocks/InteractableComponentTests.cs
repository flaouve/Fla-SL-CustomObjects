using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class InteractableComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_PreservesProperties()
        {
            GameObject target = CreateObject("DoorAnimatorTarget");
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Interactable.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            InteractableComponent source = sourceGo.GetComponent<InteractableComponent>();
            source.Shape = ColliderShape.Sphere;
            source.InteractionDuration = 1.5f;
            source.IsLocked = true;
            source.TargetObject = target;
            source.AnimationStateName = "Open";
            source.AnimationStateName2 = "Close";

            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            Assert.AreEqual(target.transform.GetInstanceID(), data.Properties["TargetAnimatorId"]);
            Assert.AreEqual("Open", data.Properties["AnimationStateName"]);
            Assert.AreEqual("Close", data.Properties["AnimationStateName2"]);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            InteractableComponent restored = decompiledGo.GetComponent<InteractableComponent>();
            Assert.AreEqual(ColliderShape.Sphere, restored.Shape);
            Assert.AreEqual(1.5f, restored.InteractionDuration, 0.01f);
            Assert.IsTrue(restored.IsLocked);
            Assert.AreEqual("Open", restored.AnimationStateName);
            Assert.AreEqual("Close", restored.AnimationStateName2);
        }
    }
}
