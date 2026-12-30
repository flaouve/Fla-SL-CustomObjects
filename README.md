# SL-CustomObjects

Unity Editor tools and framework to create, manage, and compile custom schematics and maps for **MapEditorReborn (MER)** (available on LabAPI & EXILED) in *SCP: Secret Laboratory*.

This fork has been upgraded and optimized to work natively with **Unity 6 (6000.0.67f1)**.

---

## Documentation / Dokümantasyon

Modular documentation detailing the architecture, component classes, editor tools, and compile steps is available in both English and Turkish:

- [Documentation Index (docs/README.md)](docs/README.md)
- [English Documentation (docs/en/README.md)](docs/en/README.md)
- [Türkçe Dokümantasyon (docs/tr/README.md)](docs/tr/README.md)

---

## Main Features

- **MER Blocks Menu:** Easily spawn map components natively from Unity's right-click context menu.
- **Component-Based Architecture:** Primitive, Light, Teleport, Text, Interactable, Waypoint, Workstation, Pickup, Locker, Door, and Speaker blocks.
- **Schematic Manager:** Export/Import tabs, SFTP upload/download, export checks, and editable imported animations.

---

## License

SL-CustomObjects is available under the [MIT License](LICENSE), except for these folders:

- `Assets/DONT TOUCH/Models`: models and textures from SCP: Secret Laboratory by Northwood Studios, under [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/). See [ATTRIBUTION.md](Assets/DONT%20TOUCH/Models/ATTRIBUTION.md).
- `Assets/TextMesh Pro`: files from Unity's TextMesh Pro package, including fonts and emoji by other authors. They keep their own licenses.
- `Assets/DONT TOUCH/Plugins/SSH.NET`: the [SSH.NET](https://github.com/sshnet/SSH.NET) library, also under the MIT License. See [LICENSES.txt](Assets/DONT%20TOUCH/Plugins/SSH.NET/LICENSES.txt).
