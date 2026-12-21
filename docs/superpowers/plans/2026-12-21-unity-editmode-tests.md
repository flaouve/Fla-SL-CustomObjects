# Fla-SL-CustomObjects EditMode Test Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a comprehensive Unity EditMode NUnit test suite under `Assets/Editor/Tests/` covering serialization models, block component compile/decompile round-trips, modifiers, config behavior, and known bug/edge-case regressions without modifying production code under `Assets/DONT TOUCH/`.

**Architecture:** Tests live in `Assets/Editor/Tests/` without a custom `.asmdef` so they compile into `Assembly-CSharp-Editor` and can directly reference the un-assembled classes in `Assets/DONT TOUCH/Scripts/` (`Schematic`, `SchematicBlock`, `Config`, `Decompiler`, `DONT_TOUCH.Scripts.Modifiers`, etc.). Each test file focuses on one cohesive area and cleans up created `GameObject`s via `Object.DestroyImmediate` in `[TearDown]`.

**Tech Stack:** Unity 6 (`6000.0.67f1`), `com.unity.test-framework` `1.6.0` (NUnit), `com.unity.nuget.newtonsoft-json` `3.2.1`, `com.unity.ugui` `2.0.0` (TextMeshPro).

**Spec:** User request to analyze the repository (architecture, bugs, code quality, security) and write test scripts.

## Global Constraints

- Do NOT modify any file under `Assets/DONT TOUCH/` in this task (analysis + test scripts only).
- Put all new test files under `Assets/Editor/Tests/` using `[Test]` / `[TestCase]` from `NUnit.Framework`.
- Every test that instantiates a `GameObject` or temp directory MUST clean it up in `[TearDown]` using `Object.DestroyImmediate` / `Directory.Delete`.
- Tests documenting **currently broken** production behavior should clearly mark the expected contract (or assert the bug with a clear message/comment) so they act as actionable TDD RED tests once the user approves fixing production code.
- Note environment limit: this Linux container has no Unity/dotnet/mono compiler, so static validation (Python) runs locally while Unity Test Runner executes the C# suite.

## Review Focus

1. `PrimitiveComponent.GetColorFromString("")` throws `IndexOutOfRangeException` on `colorText[0]`.
2. `WaypointComponent.Compile` overwrites `block.Properties` after `base.Compile`, dropping `"Static"`, and `WaypointComponent.Decompile` writes `Priority` to `this` instead of the spawned prefab component.
3. `LightComponent.GetColorString` / `PrimitiveComponent.ColorString` locale/HDR round-trip formatting and `GameIntensityMultiplier` / `GameRangeMultiplier` scaling (including division by zero guard if multiplier is 0).
4. `TextComponent.Compile` / `Decompile` rich-text tag wrapping and regex parsing with hex colors, floats, alignments, and special characters.
5. `RightClickMenuExtended.CreateAreaLight` requests `Lights/Rectangle Light.prefab` while the actual prefab on disk is `Assets/Resources/Blocks/Lights/Area Light.prefab`.

---

### Task 1: Serialization & Config Tests
**Files:**
- Create: `Assets/Editor/Tests/SerializationAndConfigTests.cs`

**Coverage:**
- `SerializableVector` implicit conversions (`Vector3`, `Vector2`, nullable `z` behavior)
- `SerializableRigidbody` default values and copying from `Rigidbody`
- `SerializableLockerItem` & `LockerItem` round-trip (`ItemType` vs `CustomItem`, `Count`, `Chance`)
- `Config` copy constructor, `CopyProperties`, `==` / `!=` operators (and null-safety behavior)

### Task 2: Block Component Compile/Decompile Tests
**Files:**
- Create: `Assets/Editor/Tests/BlockComponentsTests.cs`

**Coverage:**
- `EmptyComponent` compile/decompile round-trip and `"Static"` property
- `PrimitiveComponent` flags (`Collidable`, `Visible`, `None`), HDR/RGBA `ColorString` and `GetColorFromString` (hex with/without `#`, colon HDR format, invalid string fallback, empty string edge case)
- `LightComponent` compile/decompile with `GameIntensityMultiplier` & `GameRangeMultiplier`, HDR color, `LightShadows` backward compatibility (`Shadows` bool vs `ShadowType`)
- `TextComponent` compile/decompile rich-text tag formatting and regex parsing (`left`, `right`, `center`, `justified`, hex color, float size)
- `PickupComponent` compile/decompile including `Locked` flag presence/absence and `AttachmentsCode` validation
- `WorkstationComponent` compile/decompile `IsInteractable`
- `InteractableComponent` compile/decompile properties (`Shape`, `InteractionDuration`, `IsLocked`, `TargetAnimatorId`, `AnimationStateName`, `AnimationStateName2`)
- `WaypointComponent` compile/decompile `Priority` (0–255) and `"Static"` preservation check
- `LockerComponent` compile `Chambers`, `ShuffleChambers`, `KeycardPermissions`, `OpenedChambers`, `InteractLock`, `Chance`

### Task 3: Schematic, Modifiers & Asset Integrity Tests
**Files:**
- Create: `Assets/Editor/Tests/SchematicAndModifiersTests.cs`

**Coverage:**
- `Schematic.Update()` enforces `localScale == Vector3.one` and strips spaces from `name`
- `Schematic.CompileSchematic()` end-to-end JSON output (mocking/setting `Config.ExportPath` to a temp directory, checking `RootObjectId`, `EditorOnly` skipping, `Blocks` list, `-Rigidbodies.json` creation when Rigidbody present, restoring `Config.ExportPath` in `[TearDown]`)
- `ArrayModifier.ApplyModifier()` creates `Count - 1` clones at expected local offsets and removes the modifier component
- `MirrorModifier.ApplyModifier()` mirrors child local positions across selected axes and removes the modifier component
- Prefab path existence checks in Unity Editor (`Assets/Resources/Blocks/*.prefab`, `Primitives/*.prefab`, `Lights/*.prefab` including the `Rectangle Light.prefab` vs `Area Light.prefab` check)

### Task 4: Static Verification Script (Runnable Locally)
**Files:**
- Run Python validation against `Assets/DONT TOUCH/Scripts/` and `Assets/Editor/Tests/` (brace/paren balance, prefab path verification, meta file checks, basic security grep).
