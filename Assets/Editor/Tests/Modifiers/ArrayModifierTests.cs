using System.Reflection;
using DONT_TOUCH.Scripts.Modifiers;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Modifiers
{
    public class ArrayModifierTests
    {
        private GameObject _root;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
                Object.DestroyImmediate(_root);
        }

        [Test]
        public void ApplyModifier_CreatesExpectedClonesAndRemovesSelf()
        {
            _root = new GameObject("ArrayParent");
            GameObject item = new GameObject("Item");
            item.transform.SetParent(_root.transform);
            item.transform.localPosition = Vector3.zero;

            ArrayModifier modifier = item.AddComponent<ArrayModifier>();
            modifier.Count = 3;
            modifier.RelativeOffset = new Vector3(2f, 0f, 0f);

            MethodInfo applyMethod = typeof(ArrayModifier).GetMethod("ApplyModifier", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(applyMethod);
            applyMethod.Invoke(modifier, null);

            Assert.AreEqual(3, _root.transform.childCount);
            Assert.IsNull(item.GetComponent<ArrayModifier>());
            Assert.AreEqual(new Vector3(0f, 0f, 0f), _root.transform.GetChild(0).localPosition);
            Assert.AreEqual(new Vector3(2f, 0f, 0f), _root.transform.GetChild(1).localPosition);
            Assert.AreEqual(new Vector3(4f, 0f, 0f), _root.transform.GetChild(2).localPosition);
        }
    }
}
