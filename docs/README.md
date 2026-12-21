# SL-CustomObjects Documentation

Modular documentation for **Fla-SL-CustomObjects** (Unity **`6000.0.67f1`**) — creating, animating, modifying, compiling, and importing custom schematics for **MapEditorReborn / ProjectMER** in *SCP: Secret Laboratory*.

> Türkçe sürüm: [README_tr.md](./README_tr.md)

---

## Quick Overview

You build a hierarchy of `GameObject`s under a single root `Schematic` object in Unity, then compile it to JSON (plus optional physics JSON and Animator AssetBundles). Copy the resulting folder to:

```text
LabAPI/configs/ProjectMER/Schematics/<SchematicName>/
```

| Output File | Created when | Contents |
| :--- | :--- | :--- |
| `<Name>.json` | Always | `RootObjectId` and `Blocks` (including unified `Teleport` blocks) |
| `<Name>-Rigidbodies.json` | Any object has a `Rigidbody` | Physics settings per `ObjectId` |
| `<ControllerName>` (no ext.) | Any child block has an `Animator` | AssetBundle with controller + clips |
| `<Name>.zip` | `ZipCompiledSchematics` is enabled | Zipped output folder (raw folder removed) |

> **0.3.0+:** Legacy `-Teleports.json` is no longer created. Teleporters are exported inside `<Name>.json` as `BlockType.Teleport` (`6`).

---

## Guides

| Topic | Description |
| :--- | :--- |
| [Editor & Workflow](./editor-and-workflow.md) | Menus, `F6` shortcut, Settings (`Assets/config.json`), root rules, importing (decompiling), and Play Mode camera. |
| [Block Types Reference](./blocks.md) | All 10 blocks (`Empty`, `Primitive`, `Light`, `Text`, `Interactable`, `Pickup`, `Teleport`, `Waypoint`, `Workstation`, `Locker`) and their Inspector settings. |
| [Physics, Modifiers & Animations](./physics-modifiers-animations.md) | `Rigidbody` export, `ArrayModifier` / `MirrorModifier`, and `Animator` AssetBundle setup. |
| [Recipes & Troubleshooting](./recipes-and-troubleshooting.md) | Practical step-by-step recipes ("do X by doing Y") and common error fixes. |
