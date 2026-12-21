# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.3.0]
- **Upstream 15.0 Sync:** Synced `Michal78900/SL-CustomObjects` (`a1aea8d`, `7b3a46a`, `7549298`, tag `2026.12.20`).
- **Primitives (15.0):** Added `PrimitiveToyType` enum and 5 new primitive prefabs/meshes (`Cone`, `Triangle`, `TriangleSolid`, `Triangle90`, `Triangle90Solid`). Updated `PrimitiveComponent` and `RightClickMenuExtended`.
- **Unified Teleports:** Re-enabled the `Teleport` menu item and exported teleports as `BlockType.Teleport` schematic blocks instead of legacy `-Teleports.json` (removed `SerializableTeleport.cs`). Added `Schematic.ValidateTeleportIds()` and `Decompiler.LinkTeleports()` with null/empty ID guards. Updated `Teleporter.prefab` default `Cooldown` from `10` to `5`.
- **Repo / CI:** Added `.gitattributes` and GitHub Actions static-check CI workflow (`.github/workflows/ci.yml`), plus `workflow_dispatch` on `release.yml`.
- **Tests:** Added per-unit EditMode tests for `TeleportComponent`, 15.0 primitives, teleport schematic export/validation, and asset integrity.

## [0.2.5]
- **Interactable:** Changed `TargetAnimator` property to `TargetObject` of type GameObject for simpler drag-and-drop operations in Unity Editor. The server-side component now dynamically resolves the Animator from the target object, its children, or its parents.
- **Waypoint:** Added Priority property support (0-255) for bot navigation node configurations.
- **Light:** Added HDR color serialization support (with ':' separated float format) to preserve emissive intensity in-game.
- **Text:** Added automatic rich text formatting tags conversion (FontSize, TextColor, TextAlignment) on Compile, and automatic tag parsing/stripping on Decompile.
- **Pickup:** Added `Locked` property support for converting normal pickups into interactable buttons.
- **Documentation:** Created comprehensive EN and TR guides and a dedicated step-by-step animation setup guide.

## [0.1.0]
- Initial release of the custom editor components for Unity 2022.3.22f1.
- Supported basic primitives, lights, custom text toys, interactable blocks, workstations, pickups, waypoints, and empty blocks.
- Integrated GitHub Actions automated packaging workflow.
