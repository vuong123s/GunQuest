# GunQuest 3D

[![Unity](https://img.shields.io/badge/Unity-6000.3.7f1%20(URP)-black?logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/C%23-.NET-239120?logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)
[![Render Pipeline](https://img.shields.io/badge/URP-17.3.0-blue)](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.3/)

**GunQuest** là tựa game bắn súng góc nhìn thứ nhất (**3D First-Person Shooter — Extraction Contract**) xây dựng trên **Unity 6 (URP)**. Người chơi nhận hợp đồng tại Trạm Nhiệm Vụ, trang bị kho vũ khí 4 slot, tiến vào chiến trường tiêu diệt **Boss Laser (`Monster1`)** cùng dàn quái vật canh gác, nhặt tiền xu nâng cấp trang bị và rút lui an toàn về điểm xuất phát để hoàn thành màn chơi.

---

## Tính năng nổi bật

* **Điều khiển FPS mượt mà & URP Weapon Camera Stack:** Di chuyển (`WASD`), chạy nhanh, nhảy, ngồi, xoay góc nhìn chuột có độ giật súng; tách riêng `WeaponCamera` (`Overlay`, Layer 6) chống vũ khí cắt xuyên tường kèm hiệu ứng head-bobbing và bóng đổ nhân vật (`ShadowsOnly`).
* **Kho đồ 4 Slot độc lập:**
  1. **Súng lục (Pistol):** Bán tự động, băng đạn `12` viên (`+2`/cấp), nạp đạn `1.4s`.
  2. **Súng trường (Rifle):** Liên thanh, băng đạn `30` viên (`+5`/cấp), nạp đạn `2.0s`.
  3. **Gậy bóng chày (Melee):** Cận chiến theo nhịp `ImpactTime`, chống đánh xuyên tường (`SphereCastAll`), hỗ trợ cận chiến nhanh bằng phím `F`.
  4. **Bình máu (Health Potion):** Hồi `50 HP`/bình (tối đa `5` bình), kèm VFX hồi phục và âm thanh tổng hợp.
* **Trí tuệ nhân tạo Quái vật (Enemy AI) & Boss Laser:** Tìm đường động trên **NavMesh**, phân tách quái cận chiến / bắn xa (giữ cự ly ưu tiên, tự lùi khi áp sát, strafe né đạn) và **Boss `Monster1`** chiếu tia Laser 3 lớp (`Monster1Laser.shadergraph`) bám theo mắt gây sát thương theo nhịp `0.2s`.
* **Vòng lặp Nhiệm vụ 6 pha & 2 Bản đồ 3D:** `Board` → `Hunting` → `Extracting` (nhấn `E` trong bán kính `2.5 m`) → `Won` (tự chuyển màn sau `5s`) / `Lost` / `Paused`.
* **Kinh tế, Cửa hàng 2 tab & Lưu tiến trình:** Quái chết bung tiền xu vật lý nảy 2 nhịp và **tự hút nam châm**; cửa hàng hỗ trợ nâng cấp **Sát thương / Băng đạn** (tối đa cấp 5) và mua **Quân nhu** (đạn, bình máu); dữ liệu tự động lưu JSON vào `PlayerPrefs`.
* **Giao diện Pixel UI động & Âm thanh tổng hợp PCM:** Toàn bộ HUD, Bảng nhiệm vụ, Cửa hàng, Cài đặt và hộp thoại About được dựng 100% bằng mã nguồn C# (tự co giãn tỷ lệ `16:9` / `4:3`), kết hợp tổng hợp sóng âm PCM `44.1 kHz` cho tiếng súng, hồi máu và nhặt xu.

---

## Bản đồ trong game

| Màn chơi | Scene | Kích thước Terrain | Đặc điểm | Thưởng |
|:---|:---|:---:|:---|:---:|
| **Map 1: Thung lũng lá đỏ** | `Assets/Scenes/AutumnValley.unity` | `144 × 144 m` | Địa hình rừng thu 4 lớp sơn, 2 tuyến đường đất nối liền từ trại Nam lên cổng tàn tích Bắc, 8 quái (gồm Boss Laser) | **300 xu** |
| **Map 2: Đèo băng giá** | `Assets/Scenes/IceboundPass.unity` | `160 × 160 m` | Địa hình núi tuyết 4 lớp sơn, đường mòn xuyên bãi tuyết có cụm tinh thể băng che chắn & nhánh bọc cánh sườn Đông, 7 quái (gồm Boss Laser) | **350 xu** |

---

## Điều khiển

| Phím / Chuột | Chức năng |
|:---|:---|
| `W / A / S / D` | Di chuyển |
| `Di chuyển chuột` | Xoay góc nhìn FPS |
| `Shift` (giữ) | Chạy nhanh |
| `Space` | Nhảy (hoặc Nhận nhiệm vụ khi ở Bảng) |
| `Ctrl` | Ngồi / Đứng |
| `Chuột trái` | Bắn súng / Đánh cận chiến / Uống bình máu |
| `F` | Đánh cận chiến nhanh (Quick Melee) |
| `R` | Nạp đạn |
| `1 – 4` / `Cuộn chuột` | Đổi giữa 4 slot trang bị |
| `E` | Rút lui nhận thưởng tại vòng xanh lá |
| `Enter` | Mở nhanh Bảng Nhiệm Vụ & Cửa Hàng |
| `Esc` | Tạm dừng / Cài đặt / Đóng hộp thoại |

---

## Công nghệ sử dụng

* **Engine:** Unity 6 LTS (`6000.3.7f1`)
* **Render Pipeline:** Universal Render Pipeline (`URP 17.3.0`) + URP Shader Graph + Post Processing (`3.5.4`)
* **Điều khiển:** Unity New Input System (`1.18.0`)
* **Điều hướng AI:** Unity AI Navigation (`2.0.11` — `NavMeshSurface`, `NavMeshAgent`)
* **Địa hình:** Unity Terrain (`513×513` heightmap, 4 Terrain Layers)
* **Giao diện & Lưu trữ:** uGUI + TextMesh Pro SDF (font tiếng Việt), `JsonUtility` + `PlayerPrefs`

---

## Cấu trúc thư mục

```text
GunQuest/
├── Assets/
│   ├── Scenes/          # AutumnValley.unity, IceboundPass.unity
│   ├── Maps/            # TerrainData, NavMeshData, TerrainLayers, Materials
│   ├── Scripts/         # 17 script Player, Weapons, Melee, ContractGame, UI, Settings
│   │   └── Enemy/       # EnemyAI, EnemyHealth, Bullet, MonsterEffects
│   ├── Input/           # PlayerInput.inputactions, ContractUI.inputactions
│   ├── Prefabs/         # Player, Weapons, Enemies, Bullet, Items
│   ├── Resources/       # PixelUI sprites, GunQuestUIFont, VFX prefabs, Animations
│   ├── VFX/             # Monster1Laser.shadergraph, laser materials & audio
│   └── DL/              # Bộ tài nguyên 3D Low-Poly & PBR
├── Documentation/
│   └── GunQuest_BaoCaoChiTiet_KyThuat.md   # Báo cáo kỹ thuật & giải thích chi tiết 21 script
├── Packages/manifest.json
└── ProjectSettings/
```

---

## Hướng dẫn cài đặt & chạy dự án

1. Cài đặt **Unity Hub** và phiên bản **Unity `6000.3.7f1`** (Unity 6 LTS).
2. Clone repository về máy:
   ```bash
   git clone https://github.com/vuong123s/GunQuest.git
   ```
3. Mở thư mục `GunQuest` bằng **Unity Hub** và chờ Unity import tài nguyên lần đầu.
4. Mở scene `Assets/Scenes/AutumnValley.unity` (hoặc `Assets/Scenes/IceboundPass.unity`) và nhấn **Play** để trải nghiệm.

> Xem chi tiết kiến trúc, công thức vật lý và giải thích từng file mã nguồn tại [Documentation/GunQuest_BaoCaoChiTiet_KyThuat.md](Documentation/GunQuest_BaoCaoChiTiet_KyThuat.md).

---

## Nhóm thực hiện

| MSSV | Họ và tên | Phân hệ phụ trách |
|:---:|:---|:---|
| `2312802` | **Phan Khánh Vương** | Nhân vật FPS, Súng & Hiệu ứng bắn |
| `2312585` | **Phùng Nguyễn Hoài Bo** | AI Quái vật, Sát thương–Rơi xu & 2 Bản đồ |
| `2312590` | **Nguyễn Ngọc Trường Dân** | Cận chiến, Game Loop, Cửa hàng & Pixel UI |
