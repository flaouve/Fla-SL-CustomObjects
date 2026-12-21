using System.Reflection;
using DONT_TOUCH.Scripts.Modifiers;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Modifiers
{
    public class MirrorModifierTests
    {
        private GameObject _root;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
                Object.DestroyImmediate(_root);
        }

        [Test]
        public void ApplyModifier_MirrorsSelectedAxesAndRemovesSelf()
        {
            _root = new GameObject("MirrorParent");
            GameObject item = new GameObject("Item");
            item.transform.SetParent(_root.transform);
            item.transform.localPosition = new Vector3(3f, 4f, 5f);

            MirrorModifier modifier = item.AddComponent<MirrorModifier>();
            modifier.AxisX = true;
            modifier.AxisY = false;
            modifier.AxisZ = true;

            MethodInfo applyMethod = typeof(MirrorModifier).GetMethod("ApplyModifier", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(applyMethod);
            applyMethod.Invoke(modifier, null);

            Assert.AreEqual(2, _root.transform.childCount);
            Assert.IsNull(item.GetComponent<MirrorModifier>());
            Assert.AreEqual(new Vector3(-3f, 4f, -5f), _root.transform.GetChild(1).localPosition);
        }
    }
}
