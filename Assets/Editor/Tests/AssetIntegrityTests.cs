using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode
{
    public class AssetIntegrityTests
    {
        [TestCase("Assets/Resources/Blocks/Empty.prefab")]
        [TestCase("Assets/Resources/Blocks/Interactable.prefab")]
        [TestCase("Assets/Resources/Blocks/Pickup.prefab")]
        [TestCase("Assets/Resources/Blocks/Schematic.prefab")]
        [TestCase("Assets/Resources/Blocks/Text.prefab")]
        [TestCase("Assets/Resources/Blocks/Waypoint.prefab")]
        [TestCase("Assets/Resources/Blocks/Workstation.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Cube.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Sphere.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Capsule.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Cylinder.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Plane.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Quad.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Directional Light.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Point Light.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Spot Light.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Area Light.prefab")]
        public void Prefabs_ExpectedPathsExist(string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.IsNotNull(prefab, $"Missing prefab at path: {prefabPath}");
        }
    }
}
