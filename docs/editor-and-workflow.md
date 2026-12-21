# Editor & Workflow

[← Back to Index](./README.md) · [Türkçe](./editor-and-workflow_tr.md)

---

## 1. `SchematicManager` Top Menu

| Menu Item | Shortcut | What it does |
| :--- | :--- | :--- |
| `SchematicManager/Compile all` | **`F6`** | Compiles all `Schematic` objects in the scene. If any `ArrayModifier` or `MirrorModifier` exists, Unity enters **Play Mode**, applies and removes all modifiers, then compiles. |
| `SchematicManager/Open schematics directory` | — | Opens `ExportPath` in your file explorer (creates it if missing). |
| `SchematicManager/Settings` | — | Opens the Settings window (auto-saved to `Assets/config.json`). |
| `SchematicManager/Import Schematic/JSON` | — | Imports a single `<Name>.json` (blocks + teleport links only). |
| `SchematicManager/Import Schematic/Folder` | — | Imports a full folder (blocks, teleport links, Rigidbodies, and Animator AssetBundles). |

### Settings (`Assets/config.json`)
- **`OpenDirectoryAfterCompiling`** (default `false`): Opens the output folder after `Compile all`.
- **`ZipCompiledSchematics`** (default `false`): Outputs `<Name>.zip` and deletes the unzipped folder.
- **`ExportPath`** (default `<Desktop>/MapEditorReborn_CompiledSchematics`): Root output directory.

---

## 2. Right-Click Menu (`GameObject/🛠️ MER Blocks`)

- `Empty (Schematic)` — Spawns a **root `Schematic`** if nothing is selected, or an **`Empty` block** under the selected parent.
- `Primitives/` — `Cube`, `Sphere`, `Capsule`, `Cylinder`, `Plane`, `Quad`, `Cone`, `Triangle`, `Triangle Solid`, `Triangle 90°`, `Triangle 90° Solid`.
- `Lights/` — `Directional`, `Point`, `Spot`, `Area`.
- `Pickup`, `Workstation`, `Teleport`, `Text`, `Interactable`, `Waypoint`.

> Locker prefabs are not in this menu; drag them directly from `Assets/Resources/Blocks/Lockers/`.

---

## 3. Root `Schematic` & Inspector Buttons

Select your root `Schematic` object to access `SchematicEditor` controls:
- **`Number of blocks`**: Live count of child `SchematicBlock` components.
- **`Apply Rotation to Empty Objects`**: Resets `localEulerAngles` on transform-only empties while keeping child `PrimitiveComponent` world positions intact.
- **`Apply Scale to Empty Objects`**: Resets `localScale` to `(1,1,1)` on transform-only empties while keeping child `PrimitiveComponent` world positions intact.
- **`Compile`**: Compiles only this schematic.

### Rules enforced automatically
- **No spaces in the root name**: Stripped automatically by `Update()`.
- **Root scale stays `(1, 1, 1)`**: Reset automatically by `Update()`.
- **No invalid path characters** (`/`, `\`, `..`, `.`) in the name.
- **No `Animator` on the root**: Root isn't exported as a block — put `Animator` on a child `Empty` or `Primitive`.
- **`EditorOnly` tag**: Skips the object during compilation and teleport ID validation.

---

## 4. Importing (Decompiling) Schematics

Use **Import Schematic → Folder** whenever possible so Rigidbodies and Animator AssetBundles are restored alongside the JSON.

**Known limitations on import:**
- `InteractableComponent.TargetObject` is not auto-relinked — re-assign it manually after importing.
- `LockerComponent` has no `Decompile()` override yet.

---

## 5. Free-Fly Camera (`CameraComponent`)

Attach `Assets/DONT TOUCH/Scripts/CameraComponent.cs` to a `Camera` to fly around in Play Mode:
- **`Mouse`**: Look around (vertical clamped to `-90°..+90°`, cursor locked on `Start()`).
- **`WASD` / Arrows**: Move (`MoveSpeed`, default `4.0`).
- **Hold `Left Shift`**: `10×` speed boost.
- **`TurnSpeed`** (default `5.0`): Mouse sensitivity.
