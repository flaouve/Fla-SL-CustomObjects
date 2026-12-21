# Physics, Modifiers & Animations

[← Back to Index](./README.md) · [Türkçe](./physics-modifiers-animations_tr.md)

---

## 1. Physics (`Rigidbody`)

Add Unity's **Add Component → Physics → Rigidbody** to any block (or the root) and configure `Mass`, `Use Gravity`, `Is Kinematic`, and `Constraints`.

Compiling automatically creates `<Name>-Rigidbodies.json`:
```json
{
  "123456": {
    "IsKinematic": false,
    "UseGravity": true,
    "Constraints": 0,
    "Mass": 5.0
  }
}
```
Importing with **Import Schematic → Folder** automatically restores every `Rigidbody`.

---

## 2. Procedural Modifiers (`DONT_TOUCH.Scripts.Modifiers`)

Both modifiers render live **Gizmo previews** in the Scene view.

### `ArrayModifier`
Duplicates an object (and its children) `Count` times along `RelativeOffset`:
- `Count` (default `2`, min `1`)
- `RelativeOffset` (default `(1, 0, 0)`)

### `MirrorModifier`
Creates a mirrored copy by flipping children's `localPosition` (`× -1`) on selected axes:
- `AxisX` (default `true`), `AxisY`, `AxisZ`

### How to apply
- **Manual**: Check **`Apply`** in the Inspector. A disabled backup copy of the root schematic is saved automatically, then the modifier runs and removes itself.
- **Automatic on compile**: Press **`F6`** (`SchematicManager/Compile all`). Unity enters Play Mode, applies and removes all modifiers, then compiles every schematic.

---

## 3. Animations & AssetBundles

1. Select a **child** object (`Empty` pivot or `Primitive` — **not** the root `Schematic`).
2. Add **Animator** and assign a new **Animator Controller**.
3. Open **Window → Animation → Animation**, create clips (e.g., `open`, `close`), and animate transforms.
4. Make sure Animator state names match `InteractableComponent.AnimationStateName` / `AnimationStateName2` (case-sensitive).
5. Place a **separate** `Interactable` block, drag the animated object into **`TargetObject`**, and enter the state names.
6. Compile. The controller + clips are packed into an extensionless AssetBundle named `<ControllerName>` and referenced by `"AnimatorName"` in the JSON.
