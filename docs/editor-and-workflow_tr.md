# Editör ve İş Akışı

[← Dizin'e Dön](./README_tr.md) · [English](./editor-and-workflow.md)

---

## 1. `SchematicManager` Üst Menüsü

| Menü Öğesi | Kısayol | Ne yapar? |
| :--- | :--- | :--- |
| `SchematicManager/Compile all` | **`F6`** | Sahnedeki tüm `Schematic` nesnelerini derler. `ArrayModifier` veya `MirrorModifier` varsa Unity **Play Mode**'a girer, modifier'ları uygulayıp siler ve sonra derler. |
| `SchematicManager/Open schematics directory` | — | `ExportPath` klasörünü dosya yöneticisinde açar (yoksa oluşturur). |
| `SchematicManager/Settings` | — | Ayarlar penceresini açar (`Assets/config.json` dosyasına otomatik kaydeder). |
| `SchematicManager/Import Schematic/JSON` | — | Tek bir `<Name>.json` dosyasını içeri alır (sadece bloklar + teleport bağlantıları). |
| `SchematicManager/Import Schematic/Folder` | — | Tüm klasörü içeri alır (bloklar, teleportlar, Rigidbody'ler ve Animator AssetBundle'ları). |

### Ayarlar (`Assets/config.json`)
- **`OpenDirectoryAfterCompiling`** (varsayılan `false`): `Compile all` sonrası çıktı klasörünü açar.
- **`ZipCompiledSchematics`** (varsayılan `false`): `<Name>.zip` üretir ve açık klasörü siler.
- **`ExportPath`** (varsayılan `<Desktop>/MapEditorReborn_CompiledSchematics`): Çıktıların yazılacağı ana klasör.

---

## 2. Sağ Tık Menüsü (`GameObject/🛠️ MER Blocks`)

- `Empty (Schematic)` — Seçim yoksa **kök `Schematic`**, bir ebeveyn seçiliyse **`Empty` blok** oluşturur.
- `Primitives/` — `Cube`, `Sphere`, `Capsule`, `Cylinder`, `Plane`, `Quad`, `Cone`, `Triangle`, `Triangle Solid`, `Triangle 90°`, `Triangle 90° Solid`.
- `Lights/` — `Directional`, `Point`, `Spot`, `Area`.
- `Pickup`, `Workstation`, `Teleport`, `Text`, `Interactable`, `Waypoint`.

> Locker prefab'ları bu menüde yoktur; doğrudan `Assets/Resources/Blocks/Lockers/` klasöründen sürükleyin.

---

## 3. Kök `Schematic` ve Inspector Butonları

Kök `Schematic` seçildiğinde `SchematicEditor` kontrolleri görünür:
- **`Number of blocks`**: Alt `SchematicBlock` sayısı.
- **`Apply Rotation to Empty Objects`**: Sadece `Transform` içeren boş nesnelerin `localEulerAngles` değerini sıfırlar, alt `PrimitiveComponent` konumlarını korur.
- **`Apply Scale to Empty Objects`**: Sadece `Transform` içeren boş nesnelerin `localScale` değerini `(1,1,1)` yapar, alt `PrimitiveComponent` konumlarını korur.
- **`Compile`**: Sadece bu schematic'i derler.

### Otomatik zorlanan kurallar
- **Kök adında boşluk olamaz**: `Update()` boşlukları otomatik siler.
- **Kök scale `(1, 1, 1)` kalır**: `Update()` değiştirildiğinde geri alır.
- **Geçersiz yol karakterleri** (`/`, `\`, `..`, `.`) kullanılamaz.
- **Kök nesneye `Animator` koymayın**: Kök blok olarak dışa aktarılmaz — `Animator`'ü alt bir `Empty` veya `Primitive`'e ekleyin.
- **`EditorOnly` etiketi**: Nesneyi derleme ve teleport ID doğrulamasından hariç tutar.

---

## 4. Schematic Geri Alma (Decompile / Import)

Rigidbody ve Animator AssetBundle'larının da yüklenmesi için mümkün olduğunda **Import Schematic → Folder** kullanın.

**Mevcut kısıtlamalar:**
- `InteractableComponent.TargetObject` otomatik yeniden bağlanmaz — içe aktardıktan sonra elle atayın.
- `LockerComponent` için henüz `Decompile()` override'ı yoktur.

---

## 5. Serbest Kamera (`CameraComponent`)

Play Mode'da haritada uçmak için bir `Camera`'ya `Assets/DONT TOUCH/Scripts/CameraComponent.cs` ekleyin:
- **`Mouse`**: Etrafa bakma (dikey `-90°..+90°`, `Start()`'ta imleç kilitlenir).
- **`WASD` / Ok tuşları**: Hareket (`MoveSpeed`, varsayılan `4.0`).
- **`Left Shift` basılı tutma**: `10×` hız.
- **`TurnSpeed`** (varsayılan `5.0`): Fare hassasiyeti.
