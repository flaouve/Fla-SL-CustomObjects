# Block Types Reference

[← Back to Index](./README.md) · [Türkçe](./blocks_tr.md)

Every block inherits from `SchematicBlock` and automatically saves `Name`, `ObjectId`, `ParentId`, `Position`, `Rotation`, `Scale`, and `Static` (`gameObject.isStatic`).

---

## Empty (`EmptyComponent`, type `0`)
Invisible container/pivot with no mesh. Use it to group objects, create rotation pivots (like door hinges), or hold an `Animator` for multiple child primitives.

## Primitive (`PrimitiveComponent`, type `1`)
- **Shapes (`PrimitiveToyType`)**: `Sphere`, `Capsule`, `Cylinder`, `Cube`, `Plane`, `Quad`, plus **15.0 shapes**: `Cone`, `Triangle`, `TriangleSolid`, `Triangle90`, `Triangle90Solid`.
- **Fields**: `Color` (alpha + HDR > 1.0), `Collidable` (default `true`), `Visible` (default `true`).
- **Colors**: Standard colors export as RGBA hex (`FF0000FF`). HDR colors (`r/g/b > 1`) export as `R:G:B:A` scaled by 255 (e.g., `765:0:0:1`).
- **Combinations**:
  - `Collidable=true, Visible=false` → Invisible wall (shown as wireframe gizmo in Unity).
  - `Collidable=false, Visible=true` → Pass-through hologram/decoration.
- **Gotcha**: Shape is read from the GameObject's **Unity Tag**. Never change a primitive's tag away from a valid `PrimitiveToyType`.

## Light (`LightComponent`, type `2`)
- **Types**: `Directional`, `Point`, `Spot`, `Area`.
- **Multipliers**: `GameIntensityMultiplier` (`100f`) and `GameRangeMultiplier` (`100f`) multiply Unity's `intensity` and `range` on export.
- **Exported properties**: `LightType`, `Color` (supports HDR `R:G:B:A`), `Intensity`, `Range`, `Shape`, `SpotAngle`, `InnerSpotAngle`, `ShadowStrength`, `ShadowType`.

## Text (`TextComponent`, type `8`)
Uses `TMP_Text`. On compile, Inspector settings are auto-wrapped in tags:
```text
<align=center><color=#00FFFFFF><size=36>SECTOR 7</size></color></align>
```
`DisplaySize` comes from `rectTransform.sizeDelta`. On decompile, these tags are parsed back into `TMP_Text` and stripped from the text field.

## Interactable (`InteractableComponent`, type `9`)
Invisible trigger collider activated by pressing/holding **E**.
- **Fields**: `Shape` (`Box`, `Sphere`, `Capsule`), `InteractionDuration` (`0` = instant), `IsLocked`, `TargetObject` (GameObject containing `Animator`), `AnimationStateName` (e.g., `open`), `AnimationStateName2` (optional toggle, e.g., `close`).
- **Warning**: Never put `PrimitiveComponent` and `InteractableComponent` on the **same** GameObject.

## Pickup (`PickupComponent`, type `3`)
Spawns a dropped item or an interactable button.
- **Fields**: `ItemType`, `CustomItem`, `AttachmentsCode` (`"-1"` for random), `Chance` (`0–100`), `NumberOfUses` (`1` default, **`-1` = infinite**, exported as `"Uses"`), `Locked` (cannot be picked up; acts as a button).
- **Getting `AttachmentsCode`**: Hold the weapon in-game, pick attachments (`Tab`), run `forceatt` in RA console, copy the numeric code.

## Teleport (`TeleportComponent`, type `6`)
Links to another schematic teleporter or an external map teleporter ID.
- **Fields**: `Id` (auto-generated 8-char ID; right-click component → **Regenerate Id**), `TargetTeleporters` (`Teleport` drag-and-drop OR external `Id` string), `Cooldown` (default **`5`**).
- **Validation on Compile**: Fails if any active teleport has an empty/duplicate `Id`, empty target, self-target, or duplicate target entry.
- **On Decompile**: Internal links are restored automatically; external IDs stay as plain strings.

## Waypoint (`WaypointComponent`, type `10`)
AI/bot navigation node.
- **Field**: `Priority` (`0–255`, default `255` = highest priority).

## Workstation (`WorkstationComponent`, type `4`)
Weapon modification bench.
- **Field**: `IsInteractable` (default `true`).

## Locker (`LockerComponent`, type `7`)
- **Prefabs** (`Assets/Resources/Blocks/Lockers/`): `Pedestal`, `LargeGunLocker`, `RifleRack`, `MiscLocker`, `CabinetMedkit`, `CabinetAdrenaline`.
- **Fields**: `Chambers` (`PossibleItems`: `ItemType`/`CustomItem`, `Count`, `Chance`), `AllowedRoleTypes` (defaults to all 19 roles), `ShuffleChambers` (`true`), `KeycardPermissions` (bitflags), `OpenedChambers` (`ushort`), `InteractLock` (`false`), `Chance` (`100`).
- **Notes**: Not in the right-click `MER Blocks` menu, and has no `Decompile()` override yet.
