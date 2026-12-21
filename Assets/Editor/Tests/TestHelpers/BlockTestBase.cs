using System.Collections.Generic;
using Newtonsoft.Json;
using NUnit.Framework;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode
{
    public abstract class BlockTestBase
    {
        private readonly List<GameObject> _createdObjects = new List<GameObject>();
        protected GameObject ParentObject;

        [SetUp]
        public virtual void SetUp()
        {
            ParentObject = CreateObject("TestRoot");
        }

        [TearDown]
        public virtual void TearDown()
        {
            for (int i = _createdObjects.Count - 1; i >= 0; i--)
            {
                if (_createdObjects[i] != null)
                    Object.DestroyImmediate(_createdObjects[i]);
            }

            _createdObjects.Clear();
        }

        protected GameObject CreateObject(string name)
        {
            GameObject go = new GameObject(name);
            _createdObjects.Add(go);
            return go;
        }

        protected GameObject Track(GameObject go)
        {
            if (go != null)
                _createdObjects.Add(go);
            return go;
        }

        protected static T RoundTripJson<T>(T value)
        {
            string json = JsonConvert.SerializeObject(value);
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
