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
        [TestCase("Assets/Resources/Blocks/Teleporter.prefab")]
        [TestCase("Assets/Resources/Blocks/Text.prefab")]
        [TestCase("Assets/Resources/Blocks/Waypoint.prefab")]
        [TestCase("Assets/Resources/Blocks/Workstation.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Cube.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Sphere.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Capsule.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Cylinder.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Plane.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Quad.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Cone.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Triangle.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/TriangleSolid.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Triangle90.prefab")]
        [TestCase("Assets/Resources/Blocks/Primitives/Triangle90Solid.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Directional Light.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Point Light.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Spot Light.prefab")]
        [TestCase("Assets/Resources/Blocks/Lights/Area Light.prefab")]
        public void Prefabs_ExpectedPathsExist(string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.IsNotNull(prefab, $"Missing prefab at path: {prefabPath}");
        }

        [TestCase("Assets/Resources/Meshes/Cone.fbx")]
        [TestCase("Assets/Resources/Meshes/Triangle.fbx")]
        [TestCase("Assets/Resources/Meshes/TriangleSolid.fbx")]
        [TestCase("Assets/Resources/Meshes/Triangle90.fbx")]
        [TestCase("Assets/Resources/Meshes/Triangle90Solid.fbx")]
        public void Meshes_ExpectedPrimitiveMeshesExist(string meshPath)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            Assert.IsNotNull(mesh, $"Missing primitive mesh at path: {meshPath}");
        }
    }
}
