# Fizik, Modifier'lar ve Animasyonlar

[← Dizin'e Dön](./README_tr.md) · [English](./physics-modifiers-animations.md)

---

## 1. Fizik (`Rigidbody`)

Herhangi bir bloğa (veya köke) **Add Component → Physics → Rigidbody** ekleyip `Mass`, `Use Gravity`, `Is Kinematic` ve `Constraints` ayarlarını yapın.

Derleme otomatik olarak `<Name>-Rigidbodies.json` dosyasını üretir:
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
**Import Schematic → Folder** ile geri aldığınızda tüm `Rigidbody`'ler otomatik yüklenir.

---

## 2. Prosedürel Modifier'lar (`DONT_TOUCH.Scripts.Modifiers`)

İki modifier da Scene ekranında canlı **Gizmo önizlemesi** çizer.

### `ArrayModifier`
Nesneyi (ve alt nesnelerini) `RelativeOffset` boyunca `Count` kez çoğaltır:
- `Count` (varsayılan `2`, en az `1`)
- `RelativeOffset` (varsayılan `(1, 0, 0)`)

### `MirrorModifier`
Seçili eksenlerde alt nesnelerin `localPosition` değerini `-1` ile çarparak simetrik kopya oluşturur:
- `AxisX` (varsayılan `true`), `AxisY`, `AxisZ`

### Uygulama yöntemleri
- **Manuel**: Inspector'da **`Apply`** kutusunu işaretleyin. Kök schematic'in pasif (disabled) bir yedeği otomatik alınır, modifier çalışır ve kendini siler.
- **Derlerken otomatik**: **`F6`** (`SchematicManager/Compile all`) basın. Unity Play Mode'a geçer, tüm modifier'ları uygulayıp siler ve schematic'leri derler.

---

## 3. Animasyonlar ve AssetBundle

1. Bir **alt** nesne seçin (`Empty` pivot veya `Primitive` — kök `Schematic` **değil**).
2. **Animator** ekleyip yeni bir **Animator Controller** atayın.
3. **Window → Animation → Animation** penceresinde klipleri (ör. `open`, `close`) oluşturup transform değerlerini anime edin.
4. Animator state adlarının `InteractableComponent.AnimationStateName` / `AnimationStateName2` alanlarıyla birebir aynı (büyük/küçük harf duyarlı) olduğundan emin olun.
5. **Ayrı** bir `Interactable` bloğu koyup anime edilen nesneyi **`TargetObject`** alanına sürükleyin ve state adlarını yazın.
6. Derleyin. Controller ve klipler `<ControllerName>` adlı uzantısız bir AssetBundle'a paketlenir ve JSON'da `"AnimatorName"` ile referans verilir.
