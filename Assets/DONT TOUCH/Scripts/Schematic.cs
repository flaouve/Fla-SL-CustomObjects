using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

#pragma warning disable CS0618

[ExecuteInEditMode]
public class Schematic : SchematicBlock
{
    public override BlockType BlockType => BlockType.Schematic;

    public void CompileSchematic()
    {
        if (TryGetComponent(out Animator rootAnimator))
        {
            Debug.LogWarning("[MER] UYARI: Animator bileşeni Kök (Root) nesne üzerinde bulundu! Kök nesneler şematik bloğu olmadığı için animasyon derlenemez. Lütfen Animator bileşenini altındaki bir boş objeye (Empty block) taşıyın.");
        }

        ValidateTeleportIds();
        SetupOutput(out string schematicDirectoryPath);

        int rootObjectId = transform.GetInstanceID();
        BlockList.RootObjectId = rootObjectId;
        BlockList.Blocks.Clear();
        RigidbodyDictionary.Clear();

        if (TryGetComponent(out Rigidbody rigidbody))
            RigidbodyDictionary.Add(rootObjectId, new SerializableRigidbody(rigidbody));

        foreach (SchematicBlock block in GetComponentsInChildren<SchematicBlock>())
        {
            if (block.CompareTag("EditorOnly") || block == this)
                continue;

            SchematicBlockData data = new();
            block.Compile(data);

            if (block.TryGetComponent(out Animator animator) && animator.runtimeAnimatorController != null)
            {
                RuntimeAnimatorController runtimeAnimatorController = animator.runtimeAnimatorController;
                data.AnimatorName = runtimeAnimatorController.name;

                List<string> assetPaths = new List<string>();
                string controllerPath = AssetDatabase.GetAssetPath(runtimeAnimatorController);
                if (!string.IsNullOrEmpty(controllerPath))
                    assetPaths.Add(controllerPath);

                if (runtimeAnimatorController.animationClips != null)
                {
                    foreach (AnimationClip clip in runtimeAnimatorController.animationClips)
                    {
                        if (clip == null) continue;
                        string clipPath = AssetDatabase.GetAssetPath(clip);
                        if (!string.IsNullOrEmpty(clipPath) && !assetPaths.Contains(clipPath))
                            assetPaths.Add(clipPath);
                    }
                }

                AssetBundleBuild[] buildMap = new AssetBundleBuild[1];
                buildMap[0].assetBundleName = runtimeAnimatorController.name;
                buildMap[0].assetNames = assetPaths.ToArray();

                BuildPipeline.BuildAssetBundles(schematicDirectoryPath, buildMap, AssetBundleBuildOptions, EditorUserBuildSettings.activeBuildTarget);
            }

            if (block.TryGetComponent(out rigidbody))
                RigidbodyDictionary.Add(block.transform.GetInstanceID(), new SerializableRigidbody(rigidbody));

            BlockList.Blocks.Add(data);
        }

        File.WriteAllText(Path.Combine(schematicDirectoryPath, $"{name}.json"),
            JsonConvert.SerializeObject(BlockList, Formatting.Indented,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));

        if (RigidbodyDictionary.Count > 0)
            File.WriteAllText(Path.Combine(schematicDirectoryPath, $"{name}-Rigidbodies.json"),
                JsonConvert.SerializeObject(RigidbodyDictionary, Formatting.Indented,
                    new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));

        if (Config.ZipCompiledSchematics)
        {
            System.IO.Compression.ZipFile.CreateFromDirectory(schematicDirectoryPath, $"{schematicDirectoryPath}.zip",
                System.IO.Compression.CompressionLevel.Optimal, true);
            Directory.Delete(schematicDirectoryPath, true);
        }

        Debug.Log($"<color=#00FF00><b>{name}</b> has been successfully compiled!</color>");
    }

    public void Update()
    {
        if (transform.localScale != Vector3.one)
        {
            transform.localScale = Vector3.one;
            Debug.LogError("<color=red>Do not change the scale of the root object!</color>");
        }

        if (name.Contains(" "))
        {
            name = name.Replace(" ", string.Empty);
            Debug.LogError("<color=red>Schematic name cannot contain spaces!</color>");
        }
    }

    // This is only used in nested schematics (schematics inside other schematics)
    public override void Compile(SchematicBlockData block)
    {
        return;
        block.Rotation = transform.localEulerAngles;

        block.BlockType = BlockType.Schematic;
        block.Properties = new Dictionary<string, object>
        {
            { "SchematicName", name }
        };

        // return false;
    }

    private void ValidateTeleportIds()
    {
        Dictionary<string, TeleportComponent> seen = new Dictionary<string, TeleportComponent>();

        foreach (TeleportComponent teleport in GetComponentsInChildren<TeleportComponent>())
        {
            if (teleport.CompareTag("EditorOnly"))
                continue;

            if (string.IsNullOrEmpty(teleport.Id))
                throw new Exception($"Teleport {teleport.name} has an empty Id. Use \"Regenerate Id\" on it.");

            if (seen.TryGetValue(teleport.Id, out TeleportComponent other))
                throw new Exception($"Teleports {other.name} and {teleport.name} have the same Id ({teleport.Id}). Use \"Regenerate Id\" on one of them.");

            seen.Add(teleport.Id, teleport);
        }
    }

    private void SetupOutput(out string schematicDirectoryPath)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            name == "." || name == ".." ||
            name.Contains("..") || name.Contains("/") || name.Contains("\\"))
        {
            throw new ArgumentException($"Invalid schematic name for export path: '{name}'");
        }

        string parentDirectoryPath = Path.GetFullPath(
            Directory.Exists(Config.ExportPath)
                ? Config.ExportPath
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "MapEditorReborn_CompiledSchematics"));
        schematicDirectoryPath = Path.GetFullPath(Path.Combine(parentDirectoryPath, name));

        string parentPrefix = parentDirectoryPath.EndsWith(Path.DirectorySeparatorChar.ToString())
            ? parentDirectoryPath
            : parentDirectoryPath + Path.DirectorySeparatorChar;
        if (!schematicDirectoryPath.StartsWith(parentPrefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Resolved schematic output path escapes export root: '{schematicDirectoryPath}'");

        if (!Directory.Exists(parentDirectoryPath))
            Directory.CreateDirectory(parentDirectoryPath);

        if (Directory.Exists(schematicDirectoryPath))
            DeleteDirectory(schematicDirectoryPath);

        string zipPath = $"{schematicDirectoryPath}.zip";
        if (File.Exists(zipPath))
            File.Delete(zipPath);

        Directory.CreateDirectory(schematicDirectoryPath);
    }

    private static void DeleteDirectory(string path)
    {
        string[] files = Directory.GetFiles(path);
        string[] dirs = Directory.GetDirectories(path);

        foreach (string file in files)
        {
            File.SetAttributes(file, FileAttributes.Normal);
            File.Delete(file);
        }

        foreach (string dir in dirs)
        {
            DeleteDirectory(dir);
        }

        Directory.Delete(path, false);
    }

    internal readonly SchematicObjectDataList BlockList = new SchematicObjectDataList();
    internal readonly Dictionary<int, SerializableRigidbody> RigidbodyDictionary = new Dictionary<int, SerializableRigidbody>();

    private static BuildAssetBundleOptions AssetBundleBuildOptions => BuildAssetBundleOptions.ChunkBasedCompression |
                                                                      BuildAssetBundleOptions.ForceRebuildAssetBundle |
                                                                      BuildAssetBundleOptions.StrictMode;

    private static readonly Config Config = SchematicManager.Config;
}