# Blok Türleri Referansı

[← Dizin'e Dön](./README_tr.md) · [English](./blocks.md)

Tüm bloklar `SchematicBlock` sınıfından türer ve otomatik olarak `Name`, `ObjectId`, `ParentId`, `Position`, `Rotation`, `Scale` ve `Static` (`gameObject.isStatic`) değerlerini kaydeder.

---

## Empty (`EmptyComponent`, tip `0`)
Mesh'i olmayan görünmez kapsayıcı/pivot. Nesneleri gruplamak, dönüş ekseni (ör. kapı menteşesi) kurmak veya birden fazla alt primitive için `Animator` tutmak amacıyla kullanılır.

## Primitive (`PrimitiveComponent`, tip `1`)
- **Şekiller (`PrimitiveToyType`)**: `Sphere`, `Capsule`, `Cylinder`, `Cube`, `Plane`, `Quad` ve **15.0 şekilleri**: `Cone`, `Triangle`, `TriangleSolid`, `Triangle90`, `Triangle90Solid`.
- **Alanlar**: `Color` (alfa + `1.0` üstü HDR), `Collidable` (varsayılan `true`), `Visible` (varsayılan `true`).
- **Renkler**: Normal renkler RGBA hex (`FF0000FF`) olarak, HDR renkler (`r/g/b > 1`) 255 ile çarpılmış `R:G:B:A` (ör. `765:0:0:1`) olarak dışa aktarılır.
- **Kombinasyonlar**:
  - `Collidable=true, Visible=false` → Görünmez bariyer (Unity'de tel kafes gizmo çizilir).
  - `Collidable=false, Visible=true` → İçinden geçilebilir hologram/dekor.
- **Dikkat**: Şekil, GameObject'in **Unity Tag** değerinden okunur. Tag'i geçerli bir `PrimitiveToyType` dışına çıkarmayın.

## Light (`LightComponent`, tip `2`)
- **Türler**: `Directional`, `Point`, `Spot`, `Area`.
- **Çarpanlar**: `GameIntensityMultiplier` (`100f`) ve `GameRangeMultiplier` (`100f`), dışa aktarırken Unity `intensity` ve `range` değerlerini çarpar.
- **Aktarılan özellikler**: `LightType`, `Color` (HDR `R:G:B:A` destekler), `Intensity`, `Range`, `Shape`, `SpotAngle`, `InnerSpotAngle`, `ShadowStrength`, `ShadowType`.

## Text (`TextComponent`, tip `8`)
`TMP_Text` kullanır. Derlemede Inspector ayarları otomatik etiketlerle sarılır:
```text
<align=center><color=#00FFFFFF><size=36>SECTOR 7</size></color></align>
```
`DisplaySize` alanı `rectTransform.sizeDelta` değerinden alınır. Decompile sırasında bu etiketler okunup `TMP_Text` özelliklerine geri yüklenir ve metinden temizlenir.

## Interactable (`InteractableComponent`, tip `9`)
**E** tuşuna basarak/basılı tutarak tetiklenen görünmez etkileşim alanı.
- **Alanlar**: `Shape` (`Box`, `Sphere`, `Capsule`), `InteractionDuration` (`0` = anında), `IsLocked`, `TargetObject` (`Animator` içeren GameObject), `AnimationStateName` (ör. `open`), `AnimationStateName2` (isteğe bağlı geçiş state'i, ör. `close`).
- **Uyarı**: `PrimitiveComponent` ve `InteractableComponent`'i **aynı** GameObject üzerine eklemeyin.

## Pickup (`PickupComponent`, tip `3`)
Yere düşmüş eşya veya etkileşimli buton oluşturur.
- **Alanlar**: `ItemType`, `CustomItem`, `AttachmentsCode` (rastgele için `"-1"`), `Chance` (`0–100`), `NumberOfUses` (varsayılan `1`, **`-1` = sonsuz**, JSON'a `"Uses"` olarak yazılır), `Locked` (yerden alınamaz; buton gibi çalışır).
- **`AttachmentsCode` alma**: Oyunda silahı elinize alın, `Tab` ile eklentileri seçin, RA konsolunda `forceatt` yazıp çıkan sayısal kodu kopyalayın.

## Teleport (`TeleportComponent`, tip `6`)
Aynı schematic içindeki başka bir teleporta veya harici bir harita teleport ID'sine bağlanır.
- **Alanlar**: `Id` (otomatik 8 karakterlik ID; bileşene sağ tık → **Regenerate Id**), `TargetTeleporters` (`Teleport` sürükle-bırak VEYA harici `Id` metni), `Cooldown` (varsayılan **`5`**).
- **Derleme doğrulaması**: Aktif bir teleportta boş/çift `Id`, boş hedef, kendini hedefleme veya çift hedef varsa derleme durur.
- **Decompile**: Schematic içi bağlantılar otomatik kurulur; harici ID'ler düz string kalır.

## Waypoint (`WaypointComponent`, tip `10`)
Yapay zeka / bot navigasyon noktası.
- **Alan**: `Priority` (`0–255`, varsayılan `255` = en yüksek öncelik).

## Workstation (`WorkstationComponent`, tip `4`)
Silah eklenti tezgahı.
- **Alan**: `IsInteractable` (varsayılan `true`).

## Locker (`LockerComponent`, tip `7`)
- **Prefab'lar** (`Assets/Resources/Blocks/Lockers/`): `Pedestal`, `LargeGunLocker`, `RifleRack`, `MiscLocker`, `CabinetMedkit`, `CabinetAdrenaline`.
- **Alanlar**: `Chambers` (`PossibleItems`: `ItemType`/`CustomItem`, `Count`, `Chance`), `AllowedRoleTypes` (varsayılan tüm 19 rol), `ShuffleChambers` (`true`), `KeycardPermissions` (bitflag), `OpenedChambers` (`ushort`), `InteractLock` (`false`), `Chance` (`100`).
- **Notlar**: Sağ tık `MER Blocks` menüsünde yoktur ve henüz `Decompile()` override'ı bulunmamaktadır.
