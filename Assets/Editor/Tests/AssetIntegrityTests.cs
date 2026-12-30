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
        [TestCase("Assets/Resources/Blocks/Doors/Bulkdoor.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Checkpoint.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/CheckpointGate.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Ez.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/EzKeycard.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/GarageWhite.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/GarageWhiteTall.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/GarageYellow.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Gate.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/GateKeycard.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Hcz.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Lcz.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/LczKeycard.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Prison.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/Scp914.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/SzExterior.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/SzExteriorDouble.prefab")]
        [TestCase("Assets/Resources/Blocks/Doors/SzInterior.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/CabinetAdrenaline.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/CabinetMedkit.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/ExperimentalWeaponLocker.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/LargeGunLocker.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/MiscLocker.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/Pedestal.prefab")]
        [TestCase("Assets/Resources/Blocks/Lockers/RifleRack.prefab")]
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
