# SL-CustomObjects Dokümantasyonu

**Fla-SL-CustomObjects** (Unity **`6000.0.67f1`**) için modüler dokümantasyon — *SCP: Secret Laboratory* **MapEditorReborn / ProjectMER** eklentisi için özel schematic tasarlama, anime etme, modifier kullanma, derleme ve geri alma rehberi.

> English version: [README.md](./README.md)

---

## Kısa Özet

Unity'de tek bir kök `Schematic` nesnesi altında `GameObject` hiyerarşisi kurarsınız ve JSON (artı isteğe bağlı fizik JSON'u ve Animator AssetBundle'ları) olarak derlersiniz. Oluşan klasörü sunucuda şu konuma kopyalayın:

```text
LabAPI/configs/ProjectMER/Schematics/<SchematicName>/
```

| Çıktı Dosyası | Ne zaman oluşur? | İçeriği |
| :--- | :--- | :--- |
| `<Name>.json` | Her zaman | `RootObjectId` ve `Blocks` (birleştirilmiş `Teleport` blokları dahil) |
| `<Name>-Rigidbodies.json` | En az bir nesnede `Rigidbody` varsa | `ObjectId` başına fizik ayarları |
| `<ControllerName>` (uzantısız) | Herhangi bir alt blokta `Animator` varsa | Controller + klipleri içeren AssetBundle |
| `<Name>.zip` | `ZipCompiledSchematics` açıksa | Sıkıştırılmış çıktı klasörü (açık klasör silinir) |

> **0.3.0+:** Eski `-Teleports.json` artık oluşturulmaz. Teleportlar doğrudan `<Name>.json` içinde `BlockType.Teleport` (`6`) olarak dışa aktarılır.

---

## Rehberler

| Konu | Açıklama |
| :--- | :--- |
| [Editör ve İş Akışı](./editor-and-workflow_tr.md) | Menüler, `F6` kısayolu, Ayarlar (`Assets/config.json`), kök kuralları, geri alma (decompile) ve Play Mode kamera. |
| [Blok Türleri Referansı](./blocks_tr.md) | 10 blok türünün tamamı (`Empty`, `Primitive`, `Light`, `Text`, `Interactable`, `Pickup`, `Teleport`, `Waypoint`, `Workstation`, `Locker`) ve Inspector ayarları. |
| [Fizik, Modifier'lar ve Animasyonlar](./physics-modifiers-animations_tr.md) | `Rigidbody` ihracı, `ArrayModifier` / `MirrorModifier` ve `Animator` AssetBundle kurulumu. |
| [Tarifler ve Sorun Giderme](./recipes-and-troubleshooting_tr.md) | Pratik adım adım tarifler ("şunu böyle yap") ve sık karşılaşılan hataların çözümleri. |
