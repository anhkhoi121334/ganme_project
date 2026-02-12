# 🎮 Cập Nhật Tính Năng Mới - Witch Hunt

## ✨ **6 Tính Năng Mới Vừa Thêm**

---

### 1️⃣ **Combo System** 🔥
**File:** `ComboSystem.cs`

#### Chức Năng:
- ✓ Theo dõi số lần giết kẻ liên tiếp
- ✓ Nhân score với số combo (VD: x2, x3...)
- ✓ Combo hết hiệu lực sau 3 giây không giết
- ✓ Hiển thị UI khi đạt combo

#### Sử Dụng:
```csharp
ComboSystem.OnEnemyKilled(baseScore); // Gọi khi kẻ bị giết
int combo = ComboSystem.GetCurrentCombo(); // Lấy combo hiện tại
ComboSystem.ResetCombo(); // Reset combo
```

---

### 2️⃣ **Screen Shake** 📳
**File:** `ScreenShake.cs`

#### Chức Năng:
- ✓ Hiệu ứng rung màn hình khi chịu sát thương
- ✓ Độ lớn và thời lượng có thể tùy chỉnh
- ✓ Tự động khôi phục vị trí camera

#### Sử Dụng:
```csharp
ScreenShake.Shake(); // Rung với độ mặc định
ScreenShake.Shake(0.2f, 0.15f); // Rung custom (magnitude, duration)
```

---

### 3️⃣ **Hit Flash** ⚡
**File:** `HitFlash.cs`

#### Chức Năng:
- ✓ Nhấp nháy đối tượng khi bị đánh
- ✓ Hiệu ứng fade giữa 2 màu
- ✓ Tích hợp vào Health.cs tự động

#### Sử Dụng:
```csharp
HitFlash hitFlash = GetComponent<HitFlash>();
hitFlash.Flash(0.2f); // Nhấp nháy trong 0.2 giây
```

---

### 4️⃣ **Pause Manager** ⏸️
**File:** `PauseManager.cs`

#### Chức Năng:
- ✓ Tạm dừng/tiếp tục game bằng ESC
- ✓ Dừng thời gian (Time.timeScale = 0)
- ✓ Menu tạm dừng khi game paused
- ✓ Quay lại menu chính
- ✓ Thoát game

#### Sử Dụng:
```csharp
PauseManager.instance.Pause(); // Tạm dừng
PauseManager.instance.Resume(); // Tiếp tục
bool paused = PauseManager.IsPaused(); // Kiểm tra
```

#### Input:
- Nhấn **ESC** để tạm dừng/tiếp tục

---

### 5️⃣ **Settings Menu** ⚙️
**File:** `SettingsMenu.cs`

#### Chức Năng:
- ✓ Điều chỉnh âm lượng chủ, SFX, nhạc nền
- ✓ Toggle full screen
- ✓ Lưu cài đặt vào PlayerPrefs
- ✓ Tự động load cài đặt lần sau

#### Cài Đặt UI:
- Slider Master Volume
- Slider SFX Volume
- Slider Music Volume
- Toggle Fullscreen

#### Sử Dụng:
```csharp
settingsMenu.SaveSettings(); // Lưu cài đặt
float volume = PlayerPrefs.GetFloat("MasterVolume");
```

---

### 6️⃣ **Weapon Upgrade System** ⬆️
**File:** `WeaponUpgrade.cs`

#### Chức Năng:
- ✓ Nâng cấp sát thương projectile
- ✓ Nâng cấp tốc độ bắn
- ✓ Tối đa 5 cấp độ
- ✓ Công thức tính: `baseStat * (1 + upgradePercent * (level - 1))`

#### Tham Số:
- Damage Increase Per Level: 10% (mặc định)
- Fire Rate Increase Per Level: 5% (mặc định)
- Max Level: 5 (mặc định)

#### Sử Dụng:
```csharp
WeaponUpgrade upgrade = GetComponent<WeaponUpgrade>();
upgrade.Upgrade(); // Nâng cấp lên level tiếp theo
int level = upgrade.GetCurrentLevel(); // Lấy level hiện tại
bool canUpgrade = upgrade.CanUpgrade(); // Kiểm tra có thể nâng cấp
```

---

## 🔗 **Tích Hợp Tự Động**

### Health.cs Cập Nhật:
- Gọi `ScreenShake.Shake()` khi chịu sát thương
- Gọi `HitFlash.Flash()` khi chịu sát thương

### Enemy.cs Cập Nhật:
- Gọi `ComboSystem.OnEnemyKilled()` khi bị giết

---

## ⚙️ **Cách Sử Dụng Trong Scene**

### 1. **Combo System Setup:**
- Tạo empty GameObject → Thêm `ComboSystem.cs`
- Thêm  ComboDisplayPrefab (optional)

### 2. **Screen Shake Setup:**
- Thêm `ScreenShake.cs` vào Camera
- Tùy chỉnh shakeMagnitude và shakeDuration

### 3. **Hit Flash Setup:**
- Thêm `HitFlash.cs` vào player/enemies
- Tùy chỉnh flashSpeed và flashColor

### 4. **Pause Manager Setup:**
- Tạo empty GameObject → Thêm `PauseManager.cs`
- Gắn pauseMenuPanel (UI Panel)

### 5. **Settings Menu Setup:**
- Thêm `SettingsMenu.cs` vào Canvas
- Gắn các slider và toggle từ UI

### 6. **Weapon Upgrade Setup:**
- Thêm `WeaponUpgrade.cs` vào player
- Tùy chỉnh damageIncreasePerLevel, fireRateIncreasePerLevel

---

## 📊 **Hiệu Suất & Ưu Điểm**

| Feature | Lợi Ích | Performance |
|---------|---------|-------------|
| **Combo** | Tăng tính hấp dẫn | ✓ Slight |
| **Screen Shake** | Feedback mạnh hơn | ✓ Negligible |
| **Hit Flash** | Visual polish | ✓ Negligible |
| **Pause** | UX tốt hơn | ✓ None |
| **Settings** | Tùy chỉnh người dùng | ✓ None |
| **Upgrade** | Progression system | ✓ Slight |

---

## 🎯 **Tiếp Theo (Có Thể Thêm)**

- Boss battles
- More upgrade types (speed, health, spread)
- Particle effects for kills
- Sound effects per action
- Leaderboard system
- Tutorial/Help menu

---

**Tất cả file đều bằng tiếng Việt! 🇻🇳**
**Ready to use in Unity!** 🚀
