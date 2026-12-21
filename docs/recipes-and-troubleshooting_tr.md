# Pratik Tarifler ve Sorun Giderme

[← Dizin'e Dön](./README_tr.md) · [English](./recipes-and-troubleshooting.md)

---

## Tarifler ("Şunu Yapmak İçin Bunu Yap")

### Neon Parlak Tabela
1. Koyu gri bir arka plan `Cube`'u oluşturun (`#202020FF`).
2. Etrafına ince `Cube` şeritler koyup HDR **Intensity** değerini `1` üstüne çıkarın (`R:G:B:A` > 255 olarak dışa aktarılır).
3. Panonun biraz önüne (`Z = -0.06`) bir `Text` bloğu koyup `TMP_Text` üzerinden biçimlendirin.
4. İsterseniz aynı renkte düşük `Range`'li bir `Point Light` ekleyin.

### Görünmez Bariyer
1. Geçidi kapatacak bir `Cube` ekleyin.
2. **`Visible`** kutusunu kapatın, **`Collidable`** açık kalsın (Unity'de tel kafes gizmo görünmeye devam eder).

### Pickup ile Gizli Buton
1. Bir `Pickup` ekleyin (ör. `Coin` veya `KeycardO5`).
2. **`Locked`** işaretleyin; oyuncular eşyayı alamadan `E` ile buton gibi tetikler.

### Süreli Animasyonlu Kapı
1. Menteşe kenarına `open` / `close` state'li `Animator` içeren `DoorHinge` (`Empty`) koyun.
2. `DoorMesh` (`Cube`) nesnesini `DoorHinge` içine alt nesne olarak alın.
3. Kapının önüne **ayrı** bir `Interactable` ekleyin (`Shape = Box`, `InteractionDuration = 2.0`, `TargetObject = DoorHinge`, `AnimationStateName = open`, `AnimationStateName2 = close`).

### Çift Yönlü Teleport Çifti
1. `Teleport` A ve B oluşturun.
2. A'da `TargetTeleporters[0].Teleport` alanına B'yi, B'de A'yı sürükleyin.
3. Sonsuz geri-ışınlanmayı önlemek için `Cooldown >= 5` bırakın.

### Merdiven / Çit (`ArrayModifier`)
1. Tek bir basamak veya çit bölmesi yapın.
2. **`ArrayModifier`** ekleyip merdiven için `Count = 10`, `RelativeOffset = (0, 0.25, 0.35)` (çit için `(2, 0, 0)`) verin.
3. `Apply` işaretleyin veya **`F6`**'ya basın.

### Simetrik Koridor (`MirrorModifier`)
1. Koridorun sadece sol yarısını merkeze (`X = 0`) göre bir `Empty` altında yapın.
2. `AxisX = true` olan **`MirrorModifier`** ekleyin.
3. `Apply` işaretleyin veya **`F6`**'ya basın.

### Devrilebilir Fizikli Kutu
1. Bir `Cube` primitive ekleyin.
2. `Rigidbody` (`Use Gravity = true`, `Is Kinematic = false`, `Mass = 5`) ekleyin.
3. Derleyin — `<Name>-Rigidbodies.json` otomatik oluşur.

---

## Sorun Giderme

| Belirti | Sebep | Çözüm |
| :--- | :--- | :--- |
| Uyarı: Kök nesnede Animator var | `Animator` `Schematic` kökünde | Alt bir `Empty` veya `Primitive`'e taşıyın. |
| Boş / çift teleport Id hatası | Eksik veya kopya `TeleportComponent.Id` | Bileşene sağ tık → **Regenerate Id**. |
| `the teleport targets itself` | Teleport kendi `Id`'sini hedefliyor | Kendini gösteren satırı silin. |
| Interactable'da sunucu çökmesi | `PrimitiveComponent` ve `InteractableComponent` aynı nesnede | Ayrı alt GameObject'lere ayırın. |
| Kök scale `(1, 1, 1)`'e dönüyor | Kök `Schematic` ölçekleniyor | Alt blokları ölçekleyin. |
| İsimdeki boşluklar siliniyor | `Schematic.Update()` boşluğu siler | `My_Room` veya `MyRoom` kullanın. |
| Işık oyunda çok parlak/sönük | `GameIntensityMultiplier` / `GameRangeMultiplier` | `LightComponent` çarpanlarını ayarlayın (varsayılan `100`). |
| İçe aktarımda Locker gelmedi | `LockerComponent` için `Decompile()` yok | `Assets/Resources/Blocks/Lockers/` altından sürükleyin. |
