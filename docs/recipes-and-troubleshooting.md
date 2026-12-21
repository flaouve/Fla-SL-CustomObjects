# Practical Recipes & Troubleshooting

[← Back to Index](./README.md) · [Türkçe](./recipes-and-troubleshooting_tr.md)

---

## Recipes ("Do X by Doing Y")

### Neon Glowing Sign
1. Create a dark `Cube` backboard (`#202020FF`).
2. Surround it with thin `Cube` strips and raise their HDR **Intensity** above `1` (exports as `R:G:B:A` > 255).
3. Place a `Text` block slightly in front (`Z = -0.06`) and style it in `TMP_Text`.
4. Optionally add a matching low-`Range` `Point Light`.

### Invisible Barrier
1. Spawn a `Cube` covering the doorway.
2. Uncheck **`Visible`**, keep **`Collidable`** checked (wireframe gizmo stays visible in Unity).

### Secret Button Using a Pickup
1. Spawn a `Pickup` (e.g., `Coin` or `KeycardO5`).
2. Check **`Locked`** so players can press `E` on it without picking it up.

### Timed Animated Door
1. Place an `Empty` (`DoorHinge`) at the hinge edge with an `Animator` (`open` / `close` states).
2. Parent a `Cube` (`DoorMesh`) under `DoorHinge`.
3. Add a **separate** `Interactable` block in front of the door (`Shape = Box`, `InteractionDuration = 2.0`, `TargetObject = DoorHinge`, `AnimationStateName = open`, `AnimationStateName2 = close`).

### Two-Way Teleporter Pair
1. Spawn `Teleport` A and B.
2. Add B into A's `TargetTeleporters[0].Teleport` and A into B's `TargetTeleporters[0].Teleport`.
3. Keep `Cooldown >= 5` to prevent rapid bounce-back.

### Staircase / Fence (`ArrayModifier`)
1. Build one step or fence section.
2. Add **`ArrayModifier`**, set `Count = 10` and `RelativeOffset = (0, 0.25, 0.35)` (stairs) or `(2, 0, 0)` (fence).
3. Check `Apply` or press **`F6`**.

### Symmetrical Hallway (`MirrorModifier`)
1. Build only the left half under an `Empty` relative to center `X = 0`.
2. Add **`MirrorModifier`** with `AxisX = true`.
3. Check `Apply` or press **`F6`**.

### Knockable Physics Crate
1. Spawn a `Cube` primitive.
2. Add a `Rigidbody` (`Use Gravity = true`, `Is Kinematic = false`, `Mass = 5`).
3. Compile — `<Name>-Rigidbodies.json` is exported automatically.

---

## Troubleshooting

| Symptom | Cause | Fix |
| :--- | :--- | :--- |
| Warning: Animator on Root | `Animator` placed on `Schematic` root | Move it to a child `Empty` or `Primitive`. |
| Empty / duplicate teleport Id error | Missing or copied `TeleportComponent.Id` | Right-click component → **Regenerate Id**. |
| `the teleport targets itself` | Teleport references its own `Id` | Remove the self-reference entry. |
| Server crash on interactable | `PrimitiveComponent` and `InteractableComponent` on the same object | Put them on separate child GameObjects. |
| Root scale snaps to `(1, 1, 1)` | Scaling the root `Schematic` | Scale child blocks instead. |
| Spaces disappear from name | `Schematic.Update()` strips spaces | Use `My_Room` or `MyRoom`. |
| Light too bright or dim in-game | `GameIntensityMultiplier` / `GameRangeMultiplier` | Adjust multipliers on `LightComponent` (default `100`). |
| Locker missing after import | `LockerComponent` has no `Decompile()` | Drag prefabs from `Assets/Resources/Blocks/Lockers/`. |
