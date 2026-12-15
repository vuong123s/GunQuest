# BÁO CÁO CHI TIẾT KỸ THUẬT & GIẢI THÍCH MÃ NGUỒN DỰ ÁN GUNQUEST 3D

> **Đồ án Phát triển Game** — **GunQuest 3D**  
> **Engine:** Unity 6 (`6000.3.7f1`) · **Render Pipeline:** URP `17.3.0` · **Ngôn ngữ:** C#  
> **Quy mô mã nguồn tự viết:** 21 file C# (`4,120` dòng code) · **Bản đồ 3D:** 2 màn chơi (`AutumnValley`, `IceboundPass`)

---

## MỤC LỤC

1. [Tổng quan dự án & Phân công nhóm](#1-tổng-quan-dự-án--phân-công-nhóm)
2. [Công nghệ, Công cụ & Thư viện sử dụng](#2-công-nghệ-công-cụ--thư-viện-sử-dụng)
3. [Kiến trúc hệ thống, Design Patterns & Tối ưu hiệu năng](#3-kiến-trúc-hệ-thống-design-patterns--tối-ưu-hiệu-năng)
4. [Cấu trúc thư mục & Điều khiển trò chơi](#4-cấu-trúc-thư-mục--điều-khiển-trò-chơi)
5. [Giải thích chi tiết mã nguồn — Phần 1: Phan Khánh Vương](#5-giải-thích-chi-tiết-mã-nguồn--phần-1-phan-khánh-vương-2312802)
6. [Giải thích chi tiết mã nguồn & 2 Bản đồ — Phần 2: Phùng Nguyễn Hoài Bo](#6-giải-thích-chi-tiết-mã-nguồn--2-bản-đồ--phần-2-phùng-nguyễn-hoài-bo-2312585)
7. [Giải thích chi tiết mã nguồn — Phần 3: Nguyễn Ngọc Trường Dân](#7-giải-thích-chi-tiết-mã-nguồn--phần-3-nguyễn-ngọc-trường-dân-2312590)
8. [Hệ thống Đồ họa, VFX, Shader & Âm thanh tổng hợp](#8-hệ-thống-đồ-họa-vfx-shader--âm-thanh-tổng-hợp)
9. [Hướng dẫn chuẩn bị bảo vệ & Câu hỏi vấn đáp kỹ thuật](#9-hướng-dẫn-chuẩn-bị-bảo-vệ--câu-hỏi-vấn-đáp-kỹ-thuật)

---

## 1. TỔNG QUAN DỰ ÁN & PHÂN CÔNG NHÓM

### 1.1. Giới thiệu trò chơi
**GunQuest** là tựa game bắn súng góc nhìn thứ nhất (**3D First-Person Shooter — Extraction Contract**) phát triển trên **Unity 6**. Người chơi vào vai thợ săn nhận hợp đồng tại Trạm Nhiệm Vụ, trang bị kho vũ khí 4 slot (Súng lục, Súng trường, Gậy bóng chày, Bình máu), tiến sâu vào chiến trường để tiêu diệt **Boss Laser (`Monster1`)** cùng dàn quái vật canh gác, thu thập tiền xu rơi tự do, sau đó quay trở về điểm rút lui xanh lá để nhận thưởng, nâng cấp trang bị và chinh phục bản đồ tiếp theo.

### 1.2. Bảng phân công công việc 3 thành viên (21 script — 4,120 dòng code)

| STT | Họ và tên | MSSV | Vai trò & Phân hệ phụ trách | Số script | Số dòng code | Tỷ lệ code | Phần tài nguyên bổ sung |
|:---:|:---|:---:|:---|:---:|:---:|:---:|:---|
| **1** | **Phan Khánh Vương** | 2312802 | **Trưởng nhóm** — Điều khiển FPS, Camera/Rig nhân vật nữ, Kho đồ 4 slot & Bắn súng VFX/SFX | 9 script | **1,301 dòng** | **31.6%** | Input Actions, Animator/Rig nữ FPS, Quản trị Git/GitHub |
| **2** | **Phùng Nguyễn Hoài Bo** | 2312585 | **AI & Level Design** — Trí tuệ nhân tạo Quái vật, Sát thương–Rơi xu & Thiết kế 2 Bản đồ 3D | 6 script | **1,303 dòng** | **31.6%** | Dựng 2 Scene 3D (`AutumnValley`, `IceboundPass`), Terrain, Lighting & Bake NavMesh |
| **3** | **Nguyễn Ngọc Trường Dân** | 2312590 | **Hệ thống, Cận chiến & UI** — Chiến đấu cận chiến, Vòng lặp 6 pha, Cửa hàng/Lưu tiến trình, Cài đặt & Toàn bộ Pixel UI động | 6 script | **1,516 dòng** | **36.8%** | Font SDF tiếng Việt, Sprite Pixel UI 9-slice, toàn bộ HUD/Menu/Settings/About |

---

## 2. CÔNG NGHỆ, CÔNG CỤ & THƯ VIỆN SỬ DỤNG

Toàn bộ gói phần mềm được xác thực trực tiếp từ [Packages/manifest.json](file:///d:/Vuong/Nam%204/GunQuest/Packages/manifest.json) và [ProjectSettings/ProjectVersion.txt](file:///d:/Vuong/Nam%204/GunQuest/ProjectSettings/ProjectVersion.txt):

| Nhóm công nghệ | Tên công cụ / Package | Phiên bản | Vai trò trong GunQuest |
|:---|:---|:---:|:---|
| **Game Engine** | Unity 6 LTS | `6000.3.7f1` | Nền tảng xây dựng game 3D, vật lý, hoạt ảnh, âm thanh và build đa nền tảng |
| **Ngôn ngữ** | C# (.NET) | C# 9+ | Lập trình toàn bộ logic gameplay, AI, VFX runtime, âm thanh PCM và giao diện UI |
| **Đồ họa & Render** | Universal Render Pipeline (URP) | `17.3.0` | Kết xuất PBR tối ưu hiệu năng; hỗ trợ **Camera Stacking** (Base Camera + Overlay Weapon Camera) |
| **Shader tùy biến** | URP Shader Graph | Tích hợp URP | Thiết kế shader tia Laser năng lượng cho Boss (`Monster1Laser.shadergraph`) |
| **Hậu kỳ (Post-FX)** | URP Volume / Post Processing | `3.5.4` | Điều chỉnh màu sắc, độ tương phản, Bloom cho tia laser và hiệu ứng bắn |
| **Điều khiển Input** | Unity Input System | `1.18.0` | Quản lý Action Map `OnFoot` ([PlayerInput.inputactions](file:///d:/Vuong/Nam%204/GunQuest/Assets/Input/PlayerInput.inputactions)) và UI Input ([ContractUI.inputactions](file:///d:/Vuong/Nam%204/GunQuest/Assets/Input/ContractUI.inputactions)) |
| **Điều hướng AI** | Unity AI Navigation | `2.0.11` | `NavMeshSurface` + `NavMeshAgent` tìm đường động và tránh vật cản trên 2 bản đồ |
| **Địa hình 3D** | Unity Terrain & Terrain Physics | `1.0.0` | Nặn địa hình heightmap `513×513`, sơn 4 lớp Terrain Layer (`512×512`) kèm `TerrainCollider` |
| **Giao diện UI** | uGUI (`com.unity.ugui`) + TextMesh Pro | `2.0.0` | Dựng giao diện Pixel UI động hoàn toàn bằng code C# kết hợp font SDF tiếng Việt |
| **Lưu trữ dữ liệu** | `UnityEngine.JsonUtility` + `PlayerPrefs` | Built-in | Tuần tự hóa JSON lưu tiến trình nhiệm vụ, tiền xu, nâng cấp, kho đạn và cài đặt người chơi |
| **Quản lý mã nguồn** | Git & GitHub | — | Quản lý phiên bản nhánh `main`, hợp nhất công việc giữa 3 thành viên |
| **Bộ tài nguyên 3D/UI** | Palmov Island Low Poly Pack, Monster PBR Polyart, PixelUIFree | Asset Store | Mô hình môi trường rừng thu/đèo tuyết, quái vật PBR, vũ khí và bộ sprite Pixel UI |

---

## 3. KIẾN TRÚC HỆ THỐNG, DESIGN PATTERNS & TỐI ƯU HIỆU NĂNG

### 3.1. Sơ đồ kiến trúc tổng thể

```mermaid
flowchart LR
    subgraph InputLayer["Điều khiển & Cài đặt"]
        IM["InputManager"]
        GS["GameSettings (Singleton)"]
    end

    subgraph PlayerLayer["Phân hệ Nhân vật & Vũ khí"]
        PM["PlayerMotor (CharacterController)"]
        PL["PlayerLook"]
        PCF["PlayerCameraFollow (URP Stack)"]
        FAD["FemaleAnimationDriver"]
        PW["PlayerWeapons (4 Slots)"]
        PS["PlayerShoot (RaycastNonAlloc)"]
        WE["WeaponEffects (VFX + PCM Audio)"]
        PML["PlayerMelee + MeleeAttackTiming"]
        PH["PlayerHealth"]
    end

    subgraph EnemyLayer["Phân hệ AI & Bản đồ 3D"]
        EA["EnemyAI (NavMeshAgent + Laser)"]
        BL["Bullet"]
        EH["EnemyHealth (WorldSpace Bar)"]
        ME["MonsterEffects (3-Layer Beam)"]
        GC["GoldCoin (4-State Magnet)"]
    end

    subgraph SystemLayer["Vòng lặp Game & Giao diện"]
        CG["ContractGame (Singleton FSM)"]
        CP["ContractProgress (JSON Save)"]
        CUI["ContractUI (Dynamic Pixel UI)"]
    end

    IM --> PM
    IM --> PL
    IM --> PW
    GS --> PL
    GS --> PCF
    PW --> PS
    PW --> PML
    PW --> PH
    PS --> WE
    PS --> EH
    PML --> EH
    PW -.-> PCF
    PW -.-> FAD
    EA --> BL
    EA --> ME
    EA --> PH
    BL --> PH
    EH --> GC
    EH -. "Died event" .-> CG
    GC --> CG
    CG --> CP
    CG --> CUI
    CG --> PW
```

### 3.2. Sơ đồ máy trạng thái vòng lặp nhiệm vụ (`ContractGame.Phase`)

```mermaid
stateDiagram-v2
    [*] --> Board: Tải Scene (TimeScale = 0, mở chuột)
    Board --> Hunting: Nhấn [NHẬN NHIỆM VỤ] / Enter
    Hunting --> Extracting: Boss Monster1 chết (OnTargetDied)
    Extracting --> Won: Đứng trong bán kính 2.5m & nhấn E
    Hunting --> Lost: Player hết máu / rơi vực (y < -10)
    Extracting --> Lost: Player hết máu / rơi vực
    Hunting --> Paused: Nhấn ESC
    Extracting --> Paused: Nhấn ESC
    Paused --> Hunting: Tiếp tục (ESC)
    Paused --> Extracting: Tiếp tục (ESC)
    Hunting --> Board: Nhấn Enter (mở Tiệm đồ)
    Extracting --> Board: Nhấn Enter (mở Tiệm đồ)
    Won --> [*]: Đếm ngược 5s tự chuyển màn kế tiếp
    Lost --> Board: Về Bảng nhiệm vụ
    Lost --> Hunting: Chơi lại ngay (Retry)
```

### 3.3. Thứ tự thực thi (Execution Order)
Để tránh lỗi tham chiếu chưa khởi tạo giữa các thành phần, dự án thiết lập thứ tự chạy rõ ràng bằng `[DefaultExecutionOrder]`:
1. **`ContractGame` (`-200`):** Khởi tạo `Instance`, tải `ContractProgress`, đóng băng thời gian và thiết lập trạng thái `Board` trước tiên.
2. **`FemaleAnimationDriver` (`+100`):** Đồng bộ tham số Animator sau khi các component gameplay đã xử lý logic trong frame.
3. **`PlayerCameraFollow` (`+10000`):** Cập nhật vị trí mắt camera FPS và độ nảy/lắc mô hình vũ khí sau cùng trong `LateUpdate()` để không bị rung hình (jitter).
4. **`GameSettings.Init()` (`[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`):** Tự động áp dụng cấu hình âm lượng, độ nhạy, FOV và đồ họa ngay khi bất kỳ Scene nào được tải.

### 3.4. Các Design Patterns được áp dụng
* **Singleton:** `ContractGame.Instance` (quản lý trạng thái toàn cục & cờ `ControlsAllowed`), `GameSettings.Instance` (quản lý cấu hình toàn game).
* **Finite State Machine (FSM):**
  * Vòng lặp màn chơi 6 trạng thái trong `ContractGame.Phase`.
  * Hành vi quái vật trong `EnemyAI` (*Idle → Alert/Lock → Chase/Retreat/Strafe → Windup → Shoot/Laser/Melee → Dead*).
  * Vòng đời đồng xu 4 trạng thái trong `GoldCoin.CoinState` (*Bursting → Landed → Attracting → Collected*).
* **Observer / Event-Driven:** Giảm sự phụ thuộc cứng giữa các script thông qua C# `event`: `EnemyHealth.Died`, `ContractGame.CreditsAdded`, `PlayerWeapons.Changed` / `Attacked` / `QuickMeleeStarted` / `StatusMessage`, `GameSettings.Changed`.
* **Value Object (`readonly struct`):** `MeleeAttackTiming` đóng gói thời điểm chạm đòn và tổng thời lượng của từng loại vũ khí cận chiến; `MonsterEffects.BeamColors` lưu màu gốc của 3 lớp tia laser để làm mờ dần không cấp phát bộ nhớ heap.
* **Facade / Single Source of Truth:** `PlayerWeapons` là đầu mối duy nhất quản lý trạng thái slot, băng đạn, đạn dự trữ, hồi máu và khóa thao tác khi đang nạp đạn/đánh cận chiến.

### 3.5. Các kỹ thuật tối ưu hiệu năng trong mã nguồn
* **Zero-GC Raycasting (`Physics.RaycastNonAlloc`):** Cả `PlayerShoot.cs` và `EnemyAI.cs` đều cấp phát sẵn mảng `RaycastHit[16]` dùng lại mỗi lần bắn/quét tia laser, loại bỏ hoàn toàn rác bộ nhớ (Garbage Collection) trong giao tranh.
* **URP Camera Stacking chống xuyên tường:** `PlayerCameraFollow.cs` tạo thêm `WeaponCamera` (`CameraRenderType.Overlay`) chỉ render Layer 6 với `nearClipPlane = 0.01f`, xếp chồng lên `MainCamera` (`Base`), đảm bảo súng không bao giờ bị xuyên vào tường/đá khi đứng sát vật cản.
* **Bóng đổ tự nhiên cho FPS (`ShadowCastingMode.ShadowsOnly`):** Ẩn thân hình nhân vật nữ trước mắt camera FPS nhưng vẫn giữ bóng đổ chân thực xuống mặt đất.
* **Hash tham số Animator (`Animator.StringToHash` + `HashSet<int>`):** Băm sẵn toàn bộ tên biến Animator thành số nguyên `int` và kiểm tra tồn tại qua `HashSet` để tránh lỗi console khi dùng chung script cho nhiều loại quái có Animator khác nhau.
* **`MaterialPropertyBlock`:** Trong `MonsterEffects.cs`, hiệu ứng chớp đỏ khi trúng đòn và phát sáng tím khi chết ghi trực tiếp `_EmissionColor` qua `MaterialPropertyBlock`, không nhân bản `Material` tại runtime.
* **Caching tài nguyên tĩnh (`static`):** Bộ nhớ đệm dùng chung cho `Material`, `Sprite`, `AudioClip` và `GameObject` VFX Prefab trong `WeaponEffects`, `GoldCoin`, `EnemyHealth`, `Bullet`.

---

## 4. CẤU TRÚC THƯ MỤC & ĐIỀU KHIỂN TRÒ CHƠI

### 4.1. Cấu trúc thư mục chính của dự án

```text
GunQuest/
├── Assets/
│   ├── Scenes/
│   │   ├── AutumnValley.unity          # Map 1: Thung lũng lá đỏ (Build Index 0)
│   │   └── IceboundPass.unity          # Map 2: Đèo băng giá (Build Index 1)
│   ├── Maps/
│   │   ├── AutumnValley/               # TerrainData, NavMeshData, 4 TerrainLayers, Materials
│   │   └── IceboundPass/               # TerrainData, NavMeshData, 4 TerrainLayers, Crystals
│   ├── Scripts/                        # 17 script gốc (Player, Weapons, Contract, UI, Settings)
│   │   └── Enemy/                      # 4 script AI & Quái vật (EnemyAI, EnemyHealth, Bullet, MonsterEffects)
│   ├── Input/                          # PlayerInput.inputactions, PlayerInput.cs, ContractUI.inputactions
│   ├── Prefabs/                        # Player, Weapons, Enemies (12+ loại), Bullet, Items
│   ├── Resources/                      # PixelUI sprites, GunQuestUIFont.asset, VFX prefabs, Female animations
│   ├── VFX/                            # Monster1Laser.shadergraph, laser materials & audio
│   └── DL/                             # Asset packs bên thứ ba (Palmov Island, Monster PBR, PixelUIFree...)
├── Packages/manifest.json              # Danh sách package Unity
└── ProjectSettings/                    # Build Settings, Input, Graphics, URP
```

### 4.2. Bảng phím điều khiển

| Phím / Thao tác | Chức năng | Xử lý tại |
|:---|:---|:---|
| `W / A / S / D` | Di chuyển theo hướng nhìn Camera | `InputManager` → `PlayerMotor` |
| `Di chuyển chuột` | Xoay góc nhìn ngang (Yaw) & dọc (Pitch ±85°) | `InputManager` → `PlayerLook` |
| `Shift` (giữ) | Chạy nhanh (`8 m/s` thay vì `5 m/s`) | `InputManager` → `PlayerMotor` |
| `Space` | Nhảy (trong lúc chơi) / Nhận nhiệm vụ (khi ở Bảng) | `InputManager`, `ContractGame` |
| `Ctrl` | Ngồi / Đứng dậy (hạ chiều cao collider 2m ↔ 1m) | `InputManager` → `PlayerMotor` |
| `Chuột trái` | Bắn súng / Vung gậy / Uống bình máu (theo slot đang cầm) | `InputManager` → `PlayerWeapons` |
| `F` | Đánh cận chiến nhanh (Quick Melee) ngay cả khi đang cầm súng | `InputManager` → `PlayerWeapons` |
| `R` | Nạp đạn cho súng đang cầm | `InputManager` → `PlayerWeapons` |
| `1 – 4` hoặc `Cuộn chuột` | Đổi giữa 4 slot trang bị (*Súng lục, Súng trường, Gậy, Bình máu*) | `InputManager` → `PlayerWeapons` |
| `E` | Rút lui hoàn thành hợp đồng (khi đứng trong vòng xanh bán kính 2.5m) | `ContractGame` |
| `Enter` | Mở nhanh Bảng Nhiệm Vụ & Cửa Hàng bất kỳ lúc nào | `ContractGame` |
| `Esc` | Tạm dừng / Tiếp tục game, hoặc đóng/mở Cài đặt & hộp thoại About | `ContractGame`, `ContractUI` |

---

## 5. GIẢI THÍCH CHI TIẾT MÃ NGUỒN — PHẦN 1: PHAN KHÁNH VƯƠNG (2312802)

> **Phạm vi phụ trách:** 9 file script (`1,301` dòng code) — Điều khiển nhân vật FPS, Camera & ViewModel URP, Đồng bộ hoạt ảnh nhân vật nữ, Hệ thống kho đồ 4 slot, Bắn súng Hitscan và Hiệu ứng VFX/Âm thanh vũ khí.

---

### 5.1. Quản lý đầu vào bàn phím & chuột — [`InputManager.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/InputManager.cs) *(94 dòng)*

* **Khai báo & Yêu cầu:** `[RequireComponent(typeof(PlayerMotor))] public class InputManager : MonoBehaviour`
* **Thành phần liên kết:** `PlayerInput` (lớp C# sinh tự động từ `PlayerInput.inputactions`, đặt alias `InputActions`), `PlayerMotor`, `PlayerLook`, `PlayerMelee`, `PlayerWeapons`, `PlayerHealth`.
* **Biến trạng thái quan trọng:**
  * `private static readonly Key[] SlotKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };` — Ánh xạ 4 phím số đổi vũ khí trực tiếp.
  * `private bool firing;` — Ghi nhớ người chơi có đang giữ chuột trái hay không (phục vụ súng trường bắn liên thanh).
  * `private bool CanAct => ContractGame.ControlsAllowed && (health == null || !health.IsDead);` — Cổng bảo vệ toàn cục: chỉ cho nhận input khi đang trong trận (`Hunting`/`Extracting`) và nhân vật còn sống.

#### Luồng hoạt động & giải thích code cốt lõi
1. **Khởi tạo & Gỡ xung đột chuột phải (`Awake`):**
   ```csharp
   input = new InputActions();
   onFoot = input.OnFoot;
   for (int i = 0; i < onFoot.Melee.bindings.Count; i++)
       if (onFoot.Melee.bindings[i].path == "<Mouse>/rightButton")
           onFoot.Melee.ApplyBindingOverride(i, string.Empty);
   ```
   * *Giải thích:* Trong asset `PlayerInput.inputactions`, action `Melee` ban đầu có gán cả phím `F` lẫn chuột phải. Vòng lặp trên dùng `ApplyBindingOverride` vô hiệu hóa binding chuột phải ngay lúc khởi động để người chơi không lỡ đánh cận chiến khi click chuột phải, giữ `F` làm phím cận chiến nhanh chuẩn.
   * Đăng ký toàn bộ sự kiện theo mô hình **Event-Driven**: `Jump.performed`, `Crouch.performed`, `Sprint.started/canceled`, `Melee.performed`, `Reload.performed`, `Fire.started/canceled`. Riêng khi bấm `Melee` hoặc `Reload`, code chủ động đặt `firing = false` và `motor.SetFiring(false)` để cắt trạng thái đang xả đạn.
2. **Đổi slot vòng tròn & Bắn liên thanh (`Update`):**
   ```csharp
   float scroll = mouse.scroll.ReadValue().y;
   if (scroll > 0.5f) weapons.Equip((weapons.SelectedIndex - 1 + weapons.Count) % weapons.Count);
   else if (scroll < -0.5f) weapons.Equip((weapons.SelectedIndex + 1) % weapons.Count);

   if (firing && weapons.Current != null && weapons.Current.automatic) weapons.Attack();
   ```
   * *Giải thích:* Phép cộng `+ weapons.Count` trước khi chia lấy dư `% weapons.Count` tránh lỗi chỉ số âm trong C# khi cuộn lên từ slot `0` (quay vòng sang slot `3`). Với súng bán tự động (`Pistol`), phát bắn chỉ kích hoạt 1 lần trong `SetFiring(true)`; còn súng tự động (`Rifle`) tiếp tục gọi `weapons.Attack()` mỗi frame khi `firing == true` (tốc độ bắn do hồi chiêu trong `PlayerShoot` khống chế).
3. **Phân tách 3 vòng lặp Unity:**
   * `FixedUpdate()` → `motor.ProcessMove(...)`: Đồng bộ di chuyển với chu kỳ vật lý cố định.
   * `LateUpdate()` → `look?.ProcessLook(...)`: Xoay góc nhìn sau cùng trước khi `PlayerCameraFollow` đặt vị trí camera.
   * `OnDisable()` & `OnDestroy()`: Tắt action map `onFoot.Disable()`, reset cờ `firing`/`sprinting` (tránh kẹt phím chạy/bắn khi mở menu) và gọi `Destroy(input.Asset)` tránh rò rỉ bộ nhớ Input System.

---

### 5.2. Vật lý di chuyển & Đồng bộ Animation — [`PlayerMotor.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerMotor.cs) *(172 dòng)*

* **Khai báo:** `[RequireComponent(typeof(CharacterController))] public class PlayerMotor : MonoBehaviour`
* **Thông số cấu hình:** `speed = 5f`, `sprintSpeed = 8f`, `gravity = -20f`, `jumpHeight = 2f`, `crouchHeight = 1f`, `standingHeight = 2f`, `crouchDuration = 0.2f`, `animationDampTime = 0.1f`.
* **Tối ưu Animator:** Lưu sẵn 14 mã băm `Animator.StringToHash(...)` dạng `static readonly int` và danh sách hash tồn tại trong `HashSet<int> animatorParameters` ở `Awake()`, đồng thời tắt `animator.applyRootMotion = false` để chuyển động hoàn toàn do code vật lý kiểm soát.

#### Giải thích từng đoạn code cốt lõi
1. **Chuyển tư thế ngồi không bị giật/lún (`Update`):**
   ```csharp
   float targetHeight = crouching ? crouchHeight : standingHeight;
   float heightSpeed = standingHeight / Mathf.Max(crouchDuration, 0.01f);
   controller.height = Mathf.MoveTowards(controller.height, targetHeight, heightSpeed * Time.deltaTime);
   controller.center = Vector3.up * controller.height * 0.5f;
   ```
   * *Giải thích:* Mỗi frame, chiều cao hình trụ `CharacterController` thay đổi mượt về `1.0 m` hoặc `2.0 m`. Dòng `controller.center = Vector3.up * controller.height * 0.5f` giữ cố định điểm chân nhân vật tại `y = 0` cục bộ — nếu quên chỉnh `center`, đầu và chân sẽ co vào tâm khiến nhân vật bị lơ lửng rồi rơi xuống đất mỗi khi bấm `Ctrl`.
2. **Chiếu hướng di chuyển theo Camera (`GetMoveDirection`) & Trọng lực (`ProcessMove`):**
   ```csharp
   Vector3 forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
   Vector3 right = Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up).normalized;
   return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
   ```
   * *Giải thích:* `ProjectOnPlane(..., Vector3.up)` loại bỏ thành phần trục Y của camera (nếu người chơi đang nhìn xuống đất mà không chiếu phẳng, nhân vật sẽ bị chậm lại vì một phần lực đẩy đâm xuống sàn). `ClampMagnitude(..., 1f)` giữ độ dài vector ≤ 1 để đi chéo (`W+D`) không nhanh gấp $\sqrt{2}$ lần đi thẳng.
   * Trong `ProcessMove`:
     ```csharp
     if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
     verticalSpeed += gravity * Time.deltaTime;
     ```
     Đặt `verticalSpeed = -2f` (thay vì `0f`) tạo lực ép nhẹ xuống mặt đất, giúp `controller.isGrounded` luôn ổn định khi đi xuống dốc đồi Terrain mà không bị nhấp nháy rơi tự do.
3. **Công thức nhảy vật lý (`Jump`):**
   ```csharp
   if (dead || !controller.isGrounded || crouching) return;
   verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
   SetTrigger(JumpTrigger);
   ```
   * *Giải thích:* Áp dụng phương trình động học $v^2 - v_0^2 = 2gh \Rightarrow v_0 = \sqrt{-2gh}$ với $g = -20, h = 2 \Rightarrow v_0 \approx 8.94\text{ m/s}$, giúp nhân vật nhảy cao chính xác đúng `2.0 m`.
4. **Hàm an toàn đẩy biến sang Animator (`SetFloat`, `SetBool`, `SetTrigger`):** Kiểm tra `animatorParameters.Contains(parameter)` trước khi gọi `animator.Set...` giúp tái sử dụng script cho nhiều Animator khác nhau mà không bắn cảnh báo đỏ trên Console.

---

### 5.3. Xoay góc nhìn chuột FPS & Độ giật súng — [`PlayerLook.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerLook.cs) *(46 dòng)*

* **Biến chính:** `xSensitivity = 0.12f`, `ySensitivity = 0.12f`, `invertY = false`, góc hiện tại `pitch` (ngước/cúi) và `yaw` (xoay trái/phải) expose qua property chỉ đọc `Pitch`, `Yaw`.
* **Giải thích code cốt lõi (`ProcessLook` & `ApplyRecoil`):**
  ```csharp
  float sx = xSensitivity > 5f ? 0.12f : xSensitivity;
  float sy = ySensitivity > 5f ? 0.12f : ySensitivity;
  yaw += input.x * sx;
  float lookY = invertY ? (input.y * sy) : (-input.y * sy);
  pitch = Mathf.Clamp(pitch + lookY, -85f, 85f);
  transform.rotation = Quaternion.Euler(0, yaw, 0);
  ```
  * *Vì sao không nhân `Time.deltaTime`?* Trong Unity New Input System, `Mouse.delta` trả về độ dịch chuyển pixel giữa 2 frame (đã tích phân theo thời gian). Nếu nhân thêm `Time.deltaTime`, độ nhạy sẽ sai lệch khi FPS biến thiên.
  * *Guard `> 5f ? 0.12f`:* Chặn trường hợp Prefab/Scene cũ còn lưu giá trị độ nhạy kiểu cũ (ví dụ `30f` dùng với `deltaTime`) làm camera quay điên cuồng.
  * *Kẹp góc `[-85°, +85°]`:* Chỉ xoay thân nhân vật quanh trục Y (`yaw`), còn góc `pitch` được truyền sang `PlayerCameraFollow` để xoay riêng camera, tránh làm nghiêng cả `CharacterController` và loại bỏ hoàn toàn hiện tượng lật ngược camera (Gimbal Lock).

---

### 5.4. Camera góc nhìn thứ nhất & URP Weapon Overlay — [`PlayerCameraFollow.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerCameraFollow.cs) *(186 dòng)*

* **Khai báo:** `[DefaultExecutionOrder(10000)] public class PlayerCameraFollow : MonoBehaviour` — Chạy sau cùng trong vòng đời frame để camera bám mượt tuyệt đối theo vị trí nhân vật sau khi di chuyển xong.

#### Giải thích 4 cơ chế kỹ thuật quan trọng nhất
1. **URP Camera Stacking chống xuyên tường (`SetupWeaponCamera`):**
   ```csharp
   targetCamera.cullingMask &= ~(1 << 6); // MainCamera KHÔNG vẽ Layer 6 (vũ khí)
   weaponCamera.nearClipPlane = 0.01f;
   weaponCamera.cullingMask = 1 << 6;     // WeaponCamera CHỈ vẽ Layer 6
   weaponCamera.clearFlags = CameraClearFlags.Depth;

   var mainData = targetCamera.GetUniversalAdditionalCameraData();
   mainData.renderType = CameraRenderType.Base;
   var weaponData = weaponCamera.GetUniversalAdditionalCameraData();
   weaponData.renderType = CameraRenderType.Overlay;
   if (!mainData.cameraStack.Contains(weaponCamera))
       mainData.cameraStack.Add(weaponCamera);
   ```
   * *Giải thích:* Nếu vẽ súng chung bằng `MainCamera`, khi người chơi đứng sát đá/tường, nòng súng sẽ đâm xuyên vào mặt tường. Dùng kỹ thuật **Base + Overlay Camera Stack** của URP: `MainCamera` vẽ toàn bộ thế giới trước, sau đó `WeaponCamera` xóa depth buffer và vẽ đè riêng mô hình vũ khí trên Layer 6 với `nearClipPlane = 0.01 m` → vũ khí sắc nét và không bao giờ cắt xuyên vật cản.
   * Đồng thời tắt các component `Cinemachine` cũ trên `targetCamera` và gán `ShadowCastingMode.ShadowsOnly` cho toàn bộ renderer thân nhân vật để ẩn đầu/vai bên trong camera nhưng vẫn đổ bóng xuống đất.
2. **Dựng ViewModel FPS động từ mô hình gốc (`RebuildViewModel`):**
   ```csharp
   part.transform.localPosition = model.transform.InverseTransformPoint(source.transform.position);
   part.transform.localRotation = Quaternion.Inverse(model.transform.rotation) * source.transform.rotation;
   ```
   * *Giải thích:* Khi sự kiện `weapons.Changed` bắn ra (người chơi đổi slot), hàm hủy `viewModel` cũ, duyệt tất cả `MeshFilter` con trong model vũ khí của slot mới, chuyển đổi tọa độ world sang tọa độ cục bộ bằng `InverseTransformPoint` & `Quaternion.Inverse`, nhân tỷ lệ `lossyScale`, gán `shadowCastingMode = Off`, đặt toàn bộ cây con sang Layer 6 (`SetLayerRecursively`), rồi sinh `FirstPersonMuzzle` tại đầu nòng (`z = 1.05` với Rifle, `z = 0.46` với Pistol) và gọi `PlayerShoot.Configure(...)`.
3. **Chuyển động Head-bobbing, Recoil Kick & Nạp đạn (`LateUpdate`):**
   ```csharp
   targetCamera.transform.position = transform.position + Vector3.up * Mathf.Max(0.65f, height - 0.18f);
   kick = Mathf.MoveTowards(kick, 0, Time.deltaTime * 0.6f);
   Vector3 basePos = new Vector3(0.24f, -0.23f, 0.32f - kick);
   if (speed > 0.1f && controller.isGrounded) {
       bobTimer += Time.deltaTime * (speed > 5f ? 12f : 8f);
       basePos.x += Mathf.Cos(bobTimer) * 0.012f;
       basePos.y += Mathf.Sin(bobTimer * 2f) * 0.008f;
   }
   viewModel.transform.localRotation = Quaternion.Euler(
       weapons.IsReloading ? 25 : -kick * 80f,
       weapons.Current.melee ? -15 : 0,
       weapons.IsReloading ? -20 : 0);
   ```
   * *Giải thích:* Quỹ đạo hình số 8 (`Cos(t)` theo X, `Sin(2t)` theo Y) mô phỏng nhịp bước chân tự nhiên. Khi bắn/vung gậy, `OnAttack` gán `kick = 0.04f` (súng) hoặc `0.12f` (gậy) làm súng giật lùi về sau (`0.32 - kick`) và hất nòng lên (`-kick * 80°`). Khi nạp đạn, súng nghiêng chéo `(25°, 0°, -20°)`. Khi mở menu (`!ControlsAllowed`), ẩn `viewModel` cho thoáng màn hình.
4. **Dọn dẹp (`OnDestroy`):** Hủy đăng ký 3 event của `PlayerWeapons`, xóa `viewModel` và gỡ `weaponCamera` khỏi `mainData.cameraStack`.

---

### 5.5. Đồng bộ Hoạt ảnh Nhân vật Nữ — [`FemaleAnimationDriver.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/FemaleAnimationDriver.cs) *(71 dòng)*

* **Khai báo:** `[DefaultExecutionOrder(100)] public class FemaleAnimationDriver : MonoBehaviour`
* **Giải thích cơ chế 2 tầng Animator:**
  ```csharp
  var state = characterAnimator.GetCurrentAnimatorStateInfo(0);
  bool action = state.IsTag("FullBody");
  if (characterAnimator.layerCount > 1)
      characterAnimator.SetLayerWeight(1, dead || action ? 0f : 1f);
  if (look != null) characterAnimator.SetFloat("AimPitch", -look.Pitch / 85f);
  ```
  * *Giải thích:* `FemaleFirstPerson.controller` chia làm 2 layer: **Layer 0** (chân & các động tác toàn thân gắn tag `"FullBody"` như chết/nhảy) và **Layer 1** (thân trên cầm súng/nạp đạn/bắn). Nếu nhân vật chết hoặc đang thực hiện động tác `FullBody`, trọng số Layer 1 bị hạ về `0f` để hoạt ảnh thân trên không ghi đè làm cứng tay.
  * Tham số `AimPitch` chuẩn hóa góc nhìn dọc `[-85°, 85°]` về `[-1, +1]` để cánh tay nhân vật nâng/hạ theo hướng ngắm.
  * `RefreshWeapon()` chạy mỗi khi đổi vũ khí: xóa các trigger cũ (`Reload`, `Shoot`), ép Layer 1 về trạng thái `"Ready"` và bật cờ `IsRifle` / `IsMeleeWeapon`.

---

### 5.6. Hệ thống Kho đồ 4 Slot, Đạn dược & Hồi máu — [`PlayerWeapons.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerWeapons.cs) *(370 dòng)*

* **Khai báo:** `[RequireComponent(typeof(PlayerShoot), typeof(PlayerMelee), typeof(PlayerMotor))]`
* **Cấu trúc dữ liệu nội bộ:**
  * `public enum SlotKind { Gun, Melee, Consumable }` — 3 loại hành vi trang bị.
  * `public class Slot`: Lưu `label`, `model`, `muzzle`, `melee`, `automatic`, `kind`, `count`, `maxCount`, `itemPrefab`, `damage`, `cooldown`, `range`.
  * Hai mảng tách biệt `private int[] magazines, reserves;` quản lý số đạn trong băng và số đạn dự trữ độc lập cho từng slot (không bao giờ lẫn đạn Pistol và Rifle).
  * 4 sự kiện Observer: `Changed`, `Attacked`, `QuickMeleeStarted`, `StatusMessage`.

#### Phân tích chi tiết các hàm nghiệp vụ
1. **Công thức sức chứa băng đạn (`Capacity`):**
   ```csharp
   return slots[index].automatic ? 30 + progress.magazineLevel * 5 : 12 + progress.magazineLevel * 2;
   ```
   * *Giải thích:* Pistol bắt đầu 12 viên (+2/cấp → tối đa 22 viên ở Lv.5), Rifle bắt đầu 30 viên (+5/cấp → tối đa 55 viên ở Lv.5).
2. **Phân biệt `ApplyProgress()` vs `SyncPurchase()`:**
   * `ApplyProgress(progress)`: Gọi khi **bắt đầu màn chơi mới** — hủy nạp đạn/cận chiến cũ và gọi `ResetAmmo()` nạp đầy băng đạn mới.
   * `SyncPurchase(updatedProgress)`: Gọi khi **mua thêm đồ giữa trận** (nhấn `Enter` vào Tiệm đồ) — chỉ đồng bộ `healthPotionCount`, `pistolAmmoReserve`, `rifleAmmoReserve` và `Clamp` lại `magazines[i]` theo sức chứa mới, **không reset lại đạn đang bắn dở trong băng**.
3. **Điều phối tấn công theo loại slot (`Attack`):**
   * Kiểm tra 5 điều kiện an toàn: `ControlsAllowed`, `Current != null`, `!IsReloading`, `!IsMeleeAttacking`, `!health.IsDead`.
   * Gọi `motor.FaceCameraDirection()` để thân nhân vật xoay khớp hướng ngắm.
   * Phân nhánh theo `SlotKind`:
     * `Consumable` → `UseConsumable()`: Kiểm tra hết bình (`"Đã hết bình máu!"`), hồi chiêu, máu đã đầy (`"Máu đã đầy!"`). Nếu hợp lệ: cộng `50 HP`, trừ `Current.count`, lưu `progress.Save()`, sinh `Resources/VFX/vfx_Heal_01` gắn theo nhân vật (hủy sau `3.5 s`), phát âm thanh PCM `PlayHealSound()` và gửi thông báo `"+50 HP"` lên HUD.
     * `Gun` → Nếu `Ammo <= 0` thì tự động kích hoạt `Reload()`; ngược lại gọi `shoot.Shoot()` và trừ `magazines[SelectedIndex]--`.
     * `Melee` → Gọi `melee.Attack(CurrentMeleeTiming)` và `motor.PlayMeleeAnimation()`.
4. **Cơ chế Nạp đạn an toàn (`Reload`, `ReloadMagazine`, `CancelReload`):**
   ```csharp
   private IEnumerator ReloadMagazine(int index, float duration) {
       yield return new WaitForSeconds(duration); // Tự đóng băng khi Time.timeScale == 0 (Pause)
       if (health == null || !health.IsDead) {
           int amount = Mathf.Min(Capacity(index) - magazines[index], reserves[index]);
           magazines[index] += amount;
           reserves[index] -= amount;
           // Cập nhật và lưu kho đạn dự trữ xuống PlayerPrefs
       }
       IsReloading = false; reloadRoutine = null; Changed?.Invoke();
   }
   ```
   * *Giải thích:* Nếu người chơi bấm đổi vũ khí (`Equip`) hoặc đối tượng bị tắt (`OnDisable`), `CancelReload()` gọi `StopCoroutine(reloadRoutine)` lập tức → **không bao giờ cộng đạn khi chưa nạp xong**.
5. **Tổng hợp âm thanh hồi máu (`CreateHealSound`):** Sinh sóng âm `44.1 kHz` dài `0.55 s`, quét tần số tuyến tính `Lerp(440f, 880f, t / duration)` (nốt A4 lên A5) cộng họa âm bậc 2 (`sin(4πft) * 0.3`), bọc bởi đường bao hình sin `Sin(π * t / duration)` cho âm thanh trong trẻo, êm dịu.

---

### 5.7. Cơ chế Bắn súng Hitscan — [`PlayerShoot.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerShoot.cs) *(93 dòng)*

* **Bộ đệm không sinh rác:** `private readonly RaycastHit[] hits = new RaycastHit[16];`
* **Giải thích chi tiết `Shoot()` & `GetAimPoint()`:**
  ```csharp
  Ray ray = new Ray(aimCamera.transform.position, aimCamera.transform.forward);
  int count = Physics.RaycastNonAlloc(ray, hits, aimDistance, aimMask, QueryTriggerInteraction.Ignore);
  for (int i = 0; i < count; i++) {
      RaycastHit hit = hits[i];
      if (hit.transform == transform || hit.transform.IsChildOf(transform) || hit.distance >= closestDistance) continue;
      closestDistance = hit.distance;
      aimPoint = hit.point;
      hitNormal = hit.normal;
      enemy = hit.collider.GetComponentInParent<EnemyHealth>();
      hitSomething = true;
  }
  ```
  * *Tại sao phải tự tìm `closestDistance`?* `Physics.RaycastNonAlloc` **không đảm bảo** trả về danh sách va chạm theo thứ tự khoảng cách tăng dần. Vòng lặp duyệt toàn bộ `count` kết quả, bỏ qua chính collider của Player (`IsChildOf(transform)`) và lọc đúng điểm gần nhất — đảm bảo đạn không bắn xuyên qua tảng đá đứng trước mặt quái.
  * Sau khi xác định `aimPoint`, nếu `enemy != null` thì gọi `enemy.TakeDamage(damage, aimPoint)`, rồi gọi `effects.Play(origin, aimPoint, hitNormal, hitSomething)` để vẽ tia đạn từ nòng súng (`firePoint`) tới đúng điểm ngắm giữa tâm màn hình (`aimPoint`).

---

### 5.8. Hiệu ứng Bắn súng & Tổng hợp Âm thanh — [`WeaponEffects.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/WeaponEffects.cs) *(262 dòng)*

* **Tài nguyên dùng chung (Static Cache):** `effectMaterial`, `muzzleFlashPrefab` (`Resources/VFX/vfx_MuzzleFlash_01`), `impactPrefab` (`Resources/VFX/vfx_Impact_01`) chỉ nạp 1 lần duy nhất cho toàn bộ game.
* **Giải thích cơ chế 2 lớp (Prefab ưu tiên + Procedural dự phòng):**
  * Trong `EnsureEffects()`: Nếu tồn tại prefab VFX chuyên nghiệp trong `Resources/VFX/` thì tái sử dụng instance `muzzleVfxInstance` (dừng & phát lại toàn bộ particle con trong `muzzleParticleSystems[]`, tránh `Instantiate/Destroy` liên tục ở đầu nòng). Nếu thiếu prefab, tự sinh `ParticleSystem` hình nón `Cone` và `Hemisphere` bằng code.
  * **Vệt đạn HDR (`CreateTracer`):** Dùng `LineRenderer` 2 điểm (`useWorldSpace = true`, `startWidth = 0.045`, `endWidth = 0.015`) với `Gradient` màu HDR vượt ngưỡng `1.0` (`Color(2.5f, 2.2f, 1.4f)` ở lõi) để URP Bloom bắt sáng rực rỡ.
  * **Tắt hiệu ứng bằng Coroutine (`HideFlash`):** Sau `effectDuration = 0.07 s` tắt `muzzleLight` và `tracer`; nếu phát bắn mới đến trước khi hết `0.07 s`, `StopCoroutine` hủy lịch tắt cũ và bắt đầu lại.
  * **Tổng hợp âm thanh tiếng nổ súng (`CreateShotSound`):**
    ```csharp
    float time = i / (float)sampleRate;
    float envelope = Mathf.Exp(-42f * time);
    float noise = (float)(random.NextDouble() * 2.0 - 1.0);
    samples[i] = (noise * 0.72f + Mathf.Sin(time * 620f) * 0.28f) * envelope;
    ```
    * *Giải thích:* Seed cố định `new System.Random(9137)` giúp âm thanh nhất quán mỗi lần chạy; nhiễu trắng (`noise * 0.72`) tạo tiếng nổ đanh của thuốc súng, sóng sin trầm (`Sin(620t) * 0.28`) tạo lực đầm, nhân đường bao mũ tắt cực nhanh `e^(-42t)` tạo xung nổ sắc gọn trong `90 ms`.

---

### 5.9. Tương tác môi trường — [`PlayerInteract.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerInteract.cs) *(7 dòng)*

* Lưu 2 tham số `[SerializeField]` là `distance = 3f` và `mask = ~0` gắn trên prefab `Player`, đóng vai trò điểm neo cấu hình tầm tương tác cho các tính năng tương tác vật thể mở rộng.

---

## 6. GIẢI THÍCH CHI TIẾT MÃ NGUỒN & 2 BẢN ĐỒ — PHẦN 2: PHÙNG NGUYỄN HOÀI BO (2312585)

> **Phạm vi phụ trách:** 6 file script (`1,303` dòng code) + Thiết kế 2 bản đồ 3D (`AutumnValley`, `IceboundPass`) — Trí tuệ nhân tạo Quái vật (FSM, NavMesh, Đạn, Boss Laser), Máu & VFX quái, Máu người chơi, Hệ thống Xu rơi hút nam châm và Nướng NavMesh.

---

### 6.1. Trí tuệ nhân tạo Quái vật & Boss Laser — [`EnemyAI.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/Enemy/EnemyAI.cs) *(462 dòng)*

* **Khai báo:** `[RequireComponent(typeof(EnemyHealth))] public class EnemyAI : MonoBehaviour`
* **Phân loại hành vi:** `public enum EnemyAttackType { Melee, Ranged }`
* **Thông số cấu hình chính:**
  * *Di chuyển:* `detectionRange = 18f`, `shootRange = 12f`, `preferredRange = 8f`, `moveSpeed = 3.5f`, `turnSpeed = 10f`.
  * *Cận chiến:* `meleeDamage = 20f`, `meleeRange = 2.0f`, `meleeCooldown = 1.1f`, `meleeWindup = 0.22f`.
  * *Bắn xa & Boss Laser:* `fireRate = 1.2f`, `attackWindup = 0.25f`, `projectileSpeed = 65f`, `projectileDamage = 15f`, `laserDuration = 1.2f`, `laserRange = 20f`, `laserDamageInterval = 0.2f`, `eyeTrackingSpeed = 10f`.

#### Phân tích luồng xử lý từng frame trong `Update()`
Mỗi khung hình, `EnemyAI.Update()` đi qua một chuỗi ưu tiên chặt chẽ:
1. **Cổng dừng (`dead || !ContractGame.ControlsAllowed`):** Ngưng mọi AI ngay khi quái chết, đang mở bảng hoặc tạm dừng.
2. **Tìm người chơi có chu kỳ (`FindPlayer`):** Chỉ quét lại `FindFirstObjectByType<PlayerMotor>()` mỗi `1.0 s` (`nextPlayerSearchTime`) thay vì tìm mỗi frame để tiết kiệm CPU.
3. **Kiểm tra khoảng cách phát hiện (`distance > detectionRange`):** Gọi `LeaveCombat()` — hạ cờ `alert`, hủy đòn đang chờ, tắt laser và quay về trạng thái nghỉ (`Idle`).
4. **Cảnh giác & Xoay thân + Mắt (`EnterCombat`, `FacePlayer`, `UpdateEyeAim`):**
   * Lần đầu thấy người chơi, đặt `alertLockUntil = Time.time + 1.5f` (đứng gầm/cảnh giác 1.5s trước khi lao vào).
   * Với quái tầm xa / Boss, xoay hướng mắt bám mượt theo ngực người chơi bằng công thức giảm chấn mũ **độc lập FPS**:
     ```csharp
     float blend = 1f - Mathf.Exp(-eyeTrackingSpeed * Time.deltaTime);
     eyeDirection = Vector3.Slerp(eyeDirection, desiredDirection.normalized, blend).normalized;
     if (gunBarrel != null)
         gunBarrel.SetPositionAndRotation(eyePosition + eyeDirection * eyeSurfaceOffset, Quaternion.LookRotation(eyeDirection));
     ```
     *Giải thích:* Công thức $1 - e^{-k \cdot \Delta t}$ đảm bảo tốc độ liếc mắt luôn giống hệt nhau ở 30 FPS hay 144 FPS (khác với `Lerp(a, b, k * dt)` bị lệ thuộc tốc độ khung hình).
5. **Nhánh đang chiếu Laser (`if (laserActive)`):** Đứng yên tại chỗ, gọi `TraceLaser(false)` cập nhật tia mỗi frame rồi `return` sớm.
6. **Chiến thuật di chuyển & Né đạn (`UpdateCombatMovement`):**
   ```csharp
   if (distance > preferredRange + 1f) {
       direction = FlatDirectionToPlayer();
       normalizedSpeed = distance > preferredRange + 5f ? 1f : 0.6f; // Tiến lên áp sát
   } else if (distance < preferredRange - 1.5f) {
       direction = -FlatDirectionToPlayer();
       normalizedSpeed = 0.55f;                                      // Quá gần -> lùi giữ cự ly
   } else {
       if (Time.time >= nextStrafeTime) {
           strafeDirection = Random.value < 0.5f ? -1 : 1;
           nextStrafeTime = Time.time + Random.Range(1.4f, 2.8f);
       }
       direction = Vector3.Cross(Vector3.up, FlatDirectionToPlayer()) * strafeDirection; // Đi ngang né đạn
       normalizedSpeed = 0.5f;
   }
   ```
   * *Giải thích:* Tích có hướng `Vector3.Cross(Vector3.up, dir)` sinh vector vuông góc nằm ngang (bên trái hoặc bên phải hướng nhìn tới người chơi), tạo hành vi đi ngang liên tục rất khó bắn trúng. Với quái `Melee`, hàm `UpdateMeleeMovement()` dùng trực tiếp `agent.SetDestination(player.position)` để bám đường NavMesh vòng qua đá/cây.
   * Vector vận tốc sau đó được chuyển sang hệ tọa độ cục bộ bằng `transform.InverseTransformDirection(direction)` rồi truyền `MoveX, MoveY` vào Animator Blend Tree để chân quái bước ngang/lùi đúng hướng.
7. **Ra đòn có độ trễ (`BeginAttack` → `FirePendingShot`) & Tia Laser (`TraceLaser`):**
   * `BeginAttack()` chọn ngẫu nhiên `AttackIndex` (`0, 1, 2`), bật trigger `Attack` và đặt lịch `pendingShotTime = Time.time + windup + attack * 0.04f`.
   * Khi đến thời điểm `FirePendingShot()`:
     * Nếu `Melee` → gọi `ExecuteMeleeHit()` (kiểm tra lại khoảng cách `<= meleeRange + 1.2f`, trừ máu và sinh `vfx_Impact_01`).
     * Nếu có component `MonsterEffects` (Boss `Monster1`) → gọi `StartLaser()` và `TraceLaser()`:
       ```csharp
       int count = Physics.RaycastNonAlloc(origin, direction, laserHits, maxDistance, ~0, QueryTriggerInteraction.Ignore);
       // Lọc collider gần nhất không phải chính Boss -> endPoint
       if (closestCollider != null && Time.time >= nextLaserDamageTime) {
           PlayerHealth health = closestCollider.GetComponentInParent<PlayerHealth>();
           if (health != null) {
               health.TakeDamage(projectileDamage);
               nextLaserDamageTime = Time.time + Mathf.Max(laserDamageInterval, 0.05f);
           }
       }
       ```
       *Giải thích:* Tia laser dùng bộ đệm `laserHits[16]` (Zero-GC), dừng ngay khi chạm tường/đá/người chơi, và khống chế nhịp gây sát thương `0.2 s`/lần để người chơi có thời gian phản xạ chạy tìm chỗ nấp.
     * Nếu là quái bắn đạn thường → `Instantiate(bulletPrefab, ...)` và cấu hình tốc độ/sát thương/owner qua `Bullet.Configure()` + `Bullet.SetOwner()`.
8. **Phản ứng trúng đòn & Tương thích Animator kép:** `OnDamaged()` đếm `hitCount++` — cứ mỗi 4 phát trúng sẽ kích hoạt trigger `Dizzy` (choáng). Hàm `PlayLegacy(state)` tự động chuyển sang `animator.CrossFade` cho các model quái chỉ có state cơ bản (`Idle`, `Walk`, `Attack`, `GetHit`, `Die`) mà không có tham số `IsMoving`.

---

### 6.2. Máu Quái vật, Thanh máu Billboard & Rơi xu — [`EnemyHealth.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/Enemy/EnemyHealth.cs) *(128 dòng)*

* **Thông số chính:** `maxHealth = 100f`, `barHeight = 2.8f`, `deathDelay = 2.8f`, `coinDropCount = 4`, `coinValue = 10`.
* **Sự kiện Observer:** `public event System.Action<EnemyHealth> Died;` — `ContractGame` đăng ký sự kiện này trên riêng Boss mục tiêu (`contractTarget`) để kích hoạt pha rút lui (`Phase.Extracting`).

#### Giải thích code cốt lõi
1. **Dựng thanh máu World-Space bằng code (`CreateHealthBar`):**
   * Tạo `GameObject("HealthBar", typeof(Canvas))` làm con của quái tại `localPosition = Vector3.up * barHeight`, thu nhỏ `localScale = Vector3.one * 0.01f` (tỷ lệ chuẩn 100 px = 1 m trong không gian 3D), đặt `RenderMode.WorldSpace`.
   * Sinh khung nền đen (`120×14 px`) và thanh đỏ `Image.Type.Filled` (`Horizontal`) thụt viền `2 px` dùng chung `static Sprite whiteSprite` tạo từ `Texture2D(1, 1)`.
2. **Kỹ thuật Billboard (`LateUpdate`):**
   ```csharp
   healthBar.forward = healthBar.position - mainCamera.transform.position;
   ```
   * *Giải thích:* Ép trục `+Z` của thanh máu hướng thẳng ra xa camera (tức mặt trước Canvas luôn vuông góc hướng nhìn mắt người chơi) ở mọi góc quay 360°.
3. **Chuỗi xử lý khi quái chết (`Die`):**
   ```csharp
   Died?.Invoke(this);                                                            // 1. Báo hệ thống nhiệm vụ ngay lập tức
   if (healthBar != null) healthBar.gameObject.SetActive(false);                  // 2. Ẩn thanh máu
   enemyAI?.DieNow();                                                             // 3. Ngắt AI, laser và NavMeshAgent
   effects?.PlayDeath();                                                          // 4. Nổ VFX & phát sáng tím
   GoldCoin.SpawnBurst(transform.position + Vector3.up * 0.8f, coinDropCount, coinValue); // 5. Bung đài phun xu
   foreach (Collider bodyCollider in GetComponentsInChildren<Collider>()) bodyCollider.enabled = false; // 6. Tắt collider ngay
   Destroy(gameObject, deathDelay);                                               // 7. Chờ 2.8s chạy hết animation chết rồi hủy
   ```
   * *Vì sao phải tắt toàn bộ collider ngay ở bước 6?* Nếu chờ 2.8 giây mới tắt collider, xác quái đang ngã sẽ tiếp tục chắn đạn bắn sang con phía sau và cản đường đi của người chơi.

---

### 6.3. Đạn vật lý của Quái vật — [`Bullet.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/Enemy/Bullet.cs) *(75 dòng)*

* **Thiết lập vật lý an toàn (`Awake`):**
  ```csharp
  Collider bulletCollider = GetComponent<Collider>();
  if (bulletCollider != null) bulletCollider.isTrigger = true;
  Rigidbody body = GetComponent<Rigidbody>();
  if (body == null) body = gameObject.AddComponent<Rigidbody>();
  body.useGravity = false;
  body.isKinematic = true;
  ```
  * *Giải thích:* Trong Unity, sự kiện `OnTriggerEnter` yêu cầu ít nhất 1 trong 2 vật có `Rigidbody`. Đặt `isKinematic = true` kết hợp `isTrigger = true` giúp viên đạn bay thẳng đều bằng `transform.position += transform.forward * speed * Time.deltaTime` mà không bị lực vật lý đẩy lệch hướng hay gây văng nhân vật khi va chạm.
* **Chống tự bắn mình (`SetOwner`):** Duyệt toàn bộ collider trên chủ sở hữu và gọi `Physics.IgnoreCollision(bulletCollider, ownerCollider, true)`, đồng thời kiểm tra thêm ở đầu `OnTriggerEnter`: `if (owner != null && (other.transform == owner || other.transform.IsChildOf(owner))) return;`.
* **Phân nhánh va chạm (`OnTriggerEnter`):** Kiểm tra `firedByPlayer` (`owner.GetComponent<PlayerMotor>() != null`) để đạn quái chỉ gây sát thương cho `PlayerHealth`, đạn người chơi chỉ trúng `EnemyHealth`, còn trúng vật cản rắn (`!other.isTrigger`) sẽ sinh `vfx_Impact_01` (tự hủy sau `1.5 s`) và hủy viên đạn.

---

### 6.4. Hiệu ứng Laser 3 lớp & Phản hồi Trúng đòn Boss — [`MonsterEffects.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/Enemy/MonsterEffects.cs) *(361 dòng)*

* **Cấu trúc VFX tham chiếu:** 3 `LineRenderer` (`laserGlow`, `laserBody`, `laserCore`), 6 `ParticleSystem` (`eyeCharge`, `muzzleFlash`, `impactGlow`, `impactSparks`, `hitBurst`, `deathBurst`), 2 `Light` (`muzzleLight`, `impactLight`), `AudioSource` + `laserLoop`.
* **Cơ chế tự kiểm tra an toàn (`Awake` → `HasRequiredReferences`):** Nếu prefab bị thiếu bất kỳ tham chiếu nào, log lỗi rõ ràng và tự tắt component (`enabled = false`) thay vì spam `NullReferenceException` mỗi frame.

#### Giải thích 3 kỹ thuật đồ họa cốt lõi
1. **Hiệu ứng nhịp năng lượng trên 3 lớp tia (`UpdateLaser` & `ApplyBeamAppearance`):**
   ```csharp
   float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount; // pulseSpeed=24, pulseAmount=0.1
   ApplyBeamAppearance(1f, pulse);
   muzzleLight.intensity = muzzleLightIntensity * pulse;
   impactLight.intensity = impactLightIntensity * pulse;
   ```
   * *Giải thích:* Cả 3 lớp tia (vỏ hào quang, thân tia, lõi sáng) cùng 2 nguồn sáng động ở đầu mắt và điểm cháy đều dao động đồng pha theo sóng sin tần số cao (`24 rad/s`), tạo cảm giác luồng năng lượng sống động.
2. **Tắt tia mượt không cấp phát rác (`FadeLaser` & `readonly struct BeamColors`):**
   * Khi `Awake()`, struct `BeamColors` chụp sẵn màu gốc `startColor` / `endColor` của từng `LineRenderer`.
   * Khi gọi `EndLaser()`, Coroutine `FadeLaser()` giảm dần `alpha` từ `1 → 0` và thu hẹp `widthScale` từ `1.0 → 0.2` trong `0.16 s`, rồi tắt renderer và khôi phục màu gốc cho lần bắn kế tiếp.
3. **Chớp đỏ khi trúng đòn bằng `MaterialPropertyBlock` (`FlashBody`, `SetBodyGlow`):**
   ```csharp
   foreach (Renderer bodyRenderer in bodyRenderers) {
       bodyRenderer.GetPropertyBlock(bodyGlowBlock);
       bodyGlowBlock.SetColor("_EmissionColor", color);
       bodyRenderer.SetPropertyBlock(bodyGlowBlock);
       bodyGlowBlock.Clear();
   }
   ```
   * *Vì sao dùng `MaterialPropertyBlock` thay vì `renderer.material.SetColor(...)`?* Truy cập `.material` trong Unity sẽ nhân bản (clone) một bản sao Material mới trên RAM cho mỗi con quái và gây rò rỉ bộ nhớ. Dùng chung một `MaterialPropertyBlock` ghi đè `_EmissionColor` thẳng vào GPU vừa nhẹ bộ nhớ, vừa giữ nguyên GPU Batching/Instancing. Khi trúng đòn chớp đỏ HDR (`hitColor * 3f`) trong `0.09 s` rồi xóa block (`SetPropertyBlock(null)`).

---

### 6.5. Sinh lực người chơi & Cảnh báo Sát thương — [`PlayerHealth.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerHealth.cs) *(70 dòng)*

* **Biến công khai nối với `ContractUI`:** `frontHealthBar`, `backHealthBar`, `overlay` (được `ContractUI.BuildHUD()` tự động gán tham chiếu lúc khởi tạo).
* **Cơ chế hoạt động:**
  ```csharp
  public void TakeDamage(float damage) {
      if (damage <= 0f || IsDead || !ContractGame.ControlsAllowed) return;
      health = Mathf.Max(0f, health - damage);
      overlayTimer = 0f;
      SetOverlayAlpha(0.8f); // Nháy màn hình đỏ ngay lập tức (alpha = 0.8)
      if (IsDead) motor?.PlayDieAnimation();
      else motor?.PlayHitAnimation();
  }
  ```
  * Trong `Update()`: `UpdateHealthUI()` dịch chuyển `fillAmount` của thanh máu mượt theo `Mathf.MoveTowards(..., chipSpeed * Time.deltaTime)` (`chipSpeed = 2f`). Lớp phủ đỏ giữ nguyên trong `duration = 1 s`, sau đó mờ dần về `0` với tốc độ `fadeSpeed = 1.5f`.
  * `RestoreHealth(amount)`: Cộng máu khi uống bình, kẹp tối đa ở `maxHealth = 100f` và chặn hồi máu nếu đã chết (`!IsDead`).

---

### 6.6. Hệ thống Tiền xu Rơi tự do & Hút Nam châm — [`GoldCoin.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/GoldCoin.cs) *(207 dòng)*

* **Máy trạng thái 4 pha:** `private enum CoinState { Bursting, Landed, Attracting, Collected }`
* **Thông số vật lý:** `gravity = 15f`, `magnetRange = 5.0f`, `autoAttractDelay = 1.8f`, `collectionDistance = 0.85f`, `maxLifetime = 60f`, `baseScale = 2.6f`.

#### Giải thích chi tiết từng pha & hiệu ứng
1. **Sinh đài phun xu $360^\circ$ (`SpawnBurst` & `CreateCoin`):**
   * Chia đều góc phóng `angle = (i / (float)count) * 2π + Random(-0.35, 0.35)`, vận tốc ngang `2–4 m/s`, vận tốc bật lên `4.5–7.2 m/s`. Tự dựng `GameObject("GoldCoin")` kèm `SpriteRenderer` dùng chung `static Sprite` (`Resources/PixelUI/coin`) và `static Material` (`Sprites/Default`).
2. **Rơi tự do & Nảy đất 2 nhịp (`UpdateBursting`):**
   ```csharp
   velocity.y -= gravity * Time.deltaTime;
   transform.position += velocity * Time.deltaTime;
   if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 0.35f, ~0, QueryTriggerInteraction.Ignore) ...) {
       transform.position = hit.point + Vector3.up * 0.15f;
       if (velocity.y < -1.6f && bounceCount < 2) {
           velocity.y = -velocity.y * 0.42f; // Phản xạ đàn hồi 42%
           velocity.x *= 0.6f; velocity.z *= 0.6f; // Ma sát ngang
           bounceCount++;
       } else { state = CoinState.Landed; landedTime = Time.time; groundPos = transform.position; }
   }
   ```
   * *Giải thích:* Không cần gắn `Rigidbody` hay `SphereCollider` nặng nề cho từng đồng xu; chỉ dùng 1 tia `Raycast` hướng xuống mặt đất mỗi frame để mô phỏng vật lý nảy cực nhẹ hiệu năng.
3. **Ảo giác xu quay 3D bằng Sprite 2D (`LateUpdate`):**
   ```csharp
   transform.rotation = mainCam.transform.rotation;
   transform.localScale = new Vector3(Mathf.Cos((Time.time - spawnTime) * 8f) * baseScale, baseScale, 1f);
   ```
   * *Giải thích:* Co giãn trục X của Sprite theo hàm `Cos(8t)` từ `+2.6 → 0 → -2.6` trong khi mặt Sprite luôn xoay về camera tạo hiệu ứng đồng xu pixel xoay tròn 3D sống động.
4. **Hút nam châm & Thu hoạch (`UpdateLanded` → `UpdateAttracting` → `Collect`):**
   * Sau `1.8 s` nằm đất (nếu cách người chơi `<= 16 m`) hoặc ngay khi người chơi lại gần trong `5.0 m`, đồng xu chuyển sang `Attracting`, tăng tốc liên tục `attractSpeed = MoveTowards(attractSpeed, 22f, dt * 32f)` lao thẳng vào ngực người chơi (`playerTransform.position + Vector3.up`).
   * Khi chạm (`<= 0.85 m`): cộng tiền qua `ContractGame.Instance?.AddCredits(value)`, nổ 10 hạt vàng (`SpawnCollectSparkle`) và phát **hợp âm 2 nốt chuông tổng hợp PCM** (`PlayCoinSound`: 50 ms đầu tần số `987.77 Hz` — nốt Si5, 130 ms sau chuyển lên `1318.51 Hz` — nốt Mi6).

---

### 6.7. Chi tiết Thiết kế 2 Bản đồ 3D (Terrain + Level Design + NavMesh)

Cả 2 bản đồ đều được dựng tĩnh trong Unity Editor theo quy trình **Unity Terrain + Kitbashing Prefab (Palmov Island Low Poly) + Baked `NavMeshSurface`**:

| Thuộc tính | Map 1: Thung lũng lá đỏ ([AutumnValley.unity](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scenes/AutumnValley.unity)) | Map 2: Đèo băng giá ([IceboundPass.unity](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scenes/IceboundPass.unity)) |
|:---|:---|:---|
| **Kích thước Terrain** | `144 × 144 m` (cao tối đa `32 m`, heightmap `513×513`) | `160 × 160 m` (cao tối đa `36 m`, heightmap `513×513`) |
| **4 lớp sơn Terrain Layer** | `Meadow` (cỏ), `Trail` (đường đất), `Rock` (đá), `FallenLeaves` (lá rụng) | `PowderSnow` (tuyết trắng), `PackedTrail` (đường mòn tuyết), `FrostRock` (đá băng), `Glacier` (băng) |
| **Bố cục chiến thuật** | Trại an toàn phía Nam → 2 tuyến đường đất (Tây & Đông) nối liền mạch xuyên thung lũng → Cổng tàn tích cờ đỏ phía Bắc; bao bọc bởi vách núi khép kín 4 phía | Làng tuyết phía Nam → 2 hướng tiếp cận (đi thẳng theo đường mòn qua bãi tuyết trung tâm có 4 cụm tinh thể băng che chắn & cổng `IceTrailGate`, hoặc bọc cánh sườn núi phía Đông) → Cứ điểm cờ xanh phía Bắc |
| **Cấu trúc Hierarchy** | `AutumnValley_Map` gồm 4 nhóm gọn: `AutumnForest` (180 props), `Trails_Camps_Bridges`, `AutumnValley_Terrain`, `PlayableBoundary` | `IceboundPass_Map` gồm 4 nhóm: `SnowForest_RockRidges` (313 props), `FrozenLake_Villages_Outpost`, `IceboundPass_Terrain`, `PlayableBoundary` |
| **Số lượng quái & Boss** | **8 quái** (7 quái gác + Boss Laser `Monster1`) | **7 quái** (6 quái gác + Boss Laser `Monster1`) |
| **Thưởng hoàn thành** | **300 xu** (tự chuyển sang `IceboundPass` sau 5s) | **350 xu** |
| **Dữ liệu NavMesh** | [AutumnValley_NavMesh.asset](file:///d:/Vuong/Nam%204/GunQuest/Assets/Maps/AutumnValley/AutumnValley_NavMesh.asset) — thông suốt toàn thung lũng (`PathComplete`) | [IceboundPass_NavMesh.asset](file:///d:/Vuong/Nam%204/GunQuest/Assets/Maps/IceboundPass/IceboundPass_NavMesh.asset) — thông suốt toàn đèo tuyết (`PathComplete`) |

---

## 7. GIẢI THÍCH CHI TIẾT MÃ NGUỒN — PHẦN 3: NGUYỄN NGỌC TRƯỜNG DÂN (2312590)

> **Phạm vi phụ trách:** 6 file script (`1,516` dòng code) — Hệ thống chiến đấu cận chiến, Vòng lặp nhiệm vụ 6 pha, Lưu tiến trình & Cửa hàng 2 tab, Cấu hình cài đặt và Toàn bộ giao diện Pixel UI/HUD động.

---

### 7.1. Hệ thống Chiến đấu Cận chiến — [`PlayerMelee.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/PlayerMelee.cs) *(83 dòng)* & [`MeleeAttackTiming.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/MeleeAttackTiming.cs) *(19 dòng)*

* **`MeleeAttackTiming` (`public readonly struct`):** Value Object bất biến lưu cặp thời điểm `(ImpactTime, Duration)` không cấp phát bộ nhớ heap:
  * `Bat`: `(0.22f, 0.65f)` — Gậy bóng chày chạm mục tiêu ở giây thứ 0.22.
  * `Shovel`: `(0.33f, 0.85f)` — Dự phòng cho vũ khí cận chiến nặng.
  * `Quick`: `(0.12f, 0.40f)` — Đòn đánh cận chiến nhanh phím `F` tốc độ cao.

#### Giải thích code cốt lõi trong `PlayerMelee.cs`
1. **Giữ nhịp đòn đánh & Tương thích Pause (`Attack`, `Update`):**
   ```csharp
   if (!ContractGame.ControlsAllowed) {
       // Tạm dừng (Paused) giữ nguyên tư thế & đòn đánh chờ; kết thúc màn thì hủy hẳn.
       if (ContractGame.Instance == null || ContractGame.Instance.State != ContractGame.Phase.Paused) CancelAttack();
       return;
   }
   if (Time.timeScale <= 0f) return;
   float elapsed = AttackElapsed;
   if (!impactApplied && elapsed >= timing.ImpactTime) { impactApplied = true; ApplyImpact(); }
   if (elapsed >= timing.Duration) IsAttacking = false;
   ```
   * *Giải thích:* Nhờ chụp sẵn `strikeDamage`, `strikeRange` ngay lúc bấm đánh và tách riêng biến `impactApplied`, mỗi nhát vung chỉ gây sát thương đúng **1 lần duy nhất** tại thời điểm vung trúng tay, đồng thời không bị mất đòn nếu người chơi bấm `Esc` tạm dừng giữa chừng.
2. **Quét vùng đánh chống xuyên tường (`ApplyImpact`):**
   ```csharp
   var hits = Physics.SphereCastAll(origin, attackRadius * 0.4f, direction, strikeRange, targetMask, QueryTriggerInteraction.Ignore);
   System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
   foreach (var hit in hits) {
       if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
       var enemy = hit.collider.GetComponentInParent<EnemyHealth>();
       if (enemy != null) enemy.TakeDamage(strikeDamage, hit.point);
       break; // Dừng ở vật cản gần nhất -> không thể đánh xuyên qua đá/tường!
   }
   ```
   * *Giải thích:* Dùng `SphereCastAll` (hình cầu quét dọc theo hướng nhìn với bán kính `0.26 m`, rộng hơn tia Raycast mảnh) để cảm giác vung gậy dễ trúng hơn, sau đó sắp xếp theo khoảng cách và `break` ở va chạm đầu tiên để vật cản rắn chặn đòn đánh chân thực.

---

### 7.2. Vòng lặp Nhiệm vụ & Quản trị Trạng thái Game — [`ContractGame.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/ContractGame.cs) *(243 dòng)*

* **Khai báo:** `[DefaultExecutionOrder(-200)] public class ContractGame : MonoBehaviour` — Chạy sớm nhất trong Scene.
* **Thuộc tính toàn cục:** `ContractGame.Instance`, `ContractGame.ControlsAllowed` (`IsPlaying == (State == Hunting || State == Extracting)`), biến tĩnh `private static bool acceptOnLoad;`.

#### Giải thích các cơ chế tinh tế trong mã nguồn
1. **Chuyển pha đồng bộ 6 thành phần (`SetPhase`):**
   ```csharp
   State = phase;
   Time.timeScale = IsPlaying ? 1f : 0f;
   Cursor.lockState = IsPlaying ? CursorLockMode.Locked : CursorLockMode.None;
   Cursor.visible = !IsPlaying;
   if (input != null) input.enabled = IsPlaying;
   if (extractionMarker != null) extractionMarker.SetActive(phase == Phase.Extracting);
   if (ui != null) ui.Refresh();
   ```
   * *Giải thích:* Gom toàn bộ tác dụng phụ (thời gian, khóa chuột, bật/tắt input, vòng rút lui xanh lá, cập nhật UI) vào một điểm duy nhất `SetPhase` giúp không bao giờ xảy ra lỗi "mở menu mà chuột vẫn bị khóa" hay "tạm dừng mà quái vẫn bắn".
2. **Cờ tĩnh `acceptOnLoad` cho `Retry()` vs `ReturnToBoard()`:**
   * Khi gọi `Retry()` → `Reload(true)` gán `acceptOnLoad = true` rồi `SceneManager.LoadScene(buildIndex)`. Vì `acceptOnLoad` là `static`, nó sống sót qua lần tải lại Scene; trong `Start()` của scene mới, code thấy `acceptOnLoad == true` liền đặt lại `false` và gọi thẳng `AcceptContract()`, đưa người chơi vào bắn ngay mà không phải bấm lại nút trên Bảng nhiệm vụ.
3. **Mở Tiệm đồ giữa trận (`OpenBoardFromGameplay` + `resumePhase`):**
   * Nhấn `Enter` khi đang ở `Hunting` hoặc `Extracting` sẽ lưu pha hiện tại vào `resumePhase`, chuyển sang `Phase.Board` cho phép mua đạn/máu/nâng cấp. Khi nhấn `Enter` lần nữa, `AcceptContract()` thấy `resumePhase` là pha đang chơi nên gọi `SetPhase(resumePhase)` quay về đúng thời điểm vừa dừng thay vì reset lại đầu màn.
4. **Đếm ngược chuyển màn bằng `Time.unscaledDeltaTime` (`AutoTransitionRoutine`):**
   ```csharp
   transitionTimer = autoTransitionDelay; // 5 giây
   while (transitionTimer > 0f) {
       yield return null;
       if (State != Phase.Won) yield break;
       transitionTimer -= Time.unscaledDeltaTime;
   }
   NextStage();
   ```
   * *Vì sao bắt buộc phải dùng `Time.unscaledDeltaTime`?* Vì khi sang trạng thái `Phase.Won`, `SetPhase` đã đóng băng thế giới (`Time.timeScale = 0`). Nếu dùng `Time.deltaTime` hoặc `WaitForSeconds`, đồng hồ đếm ngược 5 giây sẽ đứng im mãi mãi!
5. **An toàn khi thoát Scene (`OnDestroy`):** Gỡ đăng ký sự kiện `contractTarget.Died -= OnTargetDied`, khôi phục `Time.timeScale = 1` và mở khóa chuột để không làm kẹt Unity Editor khi dừng Play Mode.

---

### 7.3. Kinh tế, Cửa hàng & Lưu tiến trình JSON — [`ContractProgress.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/ContractProgress.cs) *(98 dòng)*

* **Mô hình `[Serializable]`:** Lưu `credits`, `damageLevel`, `magazineLevel`, `completedContracts`, `pistolAmmoReserve = 60`, `rifleAmmoReserve = 120`, `healthPotionCount = 3`.
* **Công thức giá & giới hạn:**
  * Nâng cấp (tối đa cấp 5): `UpgradeCost = 100 * (level + 1)` (`100 / 200 / 300 / 400 / 500 xu`). Hệ số sát thương `DamageMultiplier = 1f + damageLevel * 0.1f`.
  * Quân nhu: Đạn súng lục `+30 viên / 30 xu` (tối đa `180`), Đạn súng trường `+60 viên / 50 xu` (tối đa `360`), Bình máu `+1 bình / 40 xu` (tối đa `5`).
* **Bảo vệ tương thích file lưu (`Load`):**
  ```csharp
  if (!json.Contains("pistolAmmoReserve")) progress.pistolAmmoReserve = 60;
  if (!json.Contains("rifleAmmoReserve")) progress.rifleAmmoReserve = 120;
  if (!json.Contains("healthPotionCount")) progress.healthPotionCount = 3;
  ```
  * *Giải thích:* Nếu máy người chơi đang có file lưu JSON từ phiên bản cũ chưa có các trường quân nhu, `JsonUtility.FromJson` sẽ gán mặc định `0` (khiến người chơi vào game không có viên đạn dự trữ nào). Ba dòng kiểm tra chuỗi trên tự động vá giá trị mặc định, đồng thời kẹp toàn bộ biến bằng `Mathf.Clamp` để chống dữ liệu lỗi.

---

### 7.4. Quản lý Cài đặt Người dùng — [`GameSettings.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/GameSettings.cs) *(117 dòng)*

* **Tự kích hoạt không cần gắn lên GameObject:**
  ```csharp
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  private static void Init() { Instance.Apply(); }
  ```
  * *Giải thích:* Nhờ attribute `[RuntimeInitializeOnLoadMethod]`, Unity tự động chạy `Init()` ngay sau khi load bất kỳ Scene nào → toàn bộ 7 tùy chọn (`masterVolume`, `sfxVolume`, `mouseSensitivity`, `invertY`, `fieldOfView`, `qualityLevel`, `fullscreen`) được áp dụng đồng bộ từ màn chơi đầu tiên mà không cần tạo prefab Manager.
* **Chuỗi áp dụng 5 tầng trong `Apply()`:**
  1. `AudioListener.volume = Mathf.Clamp01(masterVolume)`
  2. `QualitySettings.SetQualityLevel(qualityLevel, true)`
  3. `Screen.fullScreen = fullscreen`
  4. Đồng bộ `fieldOfView` cho **cả `TargetCamera` và `WeaponCamera`** trong `PlayerCameraFollow` (nếu quên đồng bộ FOV cho `WeaponCamera`, súng sẽ trông bị méo tỷ lệ so với khung hình).
  5. Cập nhật `xSensitivity`, `ySensitivity`, `invertY` trực tiếp sang `PlayerLook`, rồi ghi đĩa `Save()` và bắn sự kiện `Changed?.Invoke()`.

---

### 7.5. Hệ thống Giao diện Pixel UI động & HUD — [`ContractUI.cs`](file:///d:/Vuong/Nam%204/GunQuest/Assets/Scripts/ContractUI.cs) *(956 dòng)*

* **Kiến trúc tổng quát:** Được khởi tạo runtime ngay trong `ContractGame.Start()` qua `gameObject.AddComponent<ContractUI>()` → `Initialize(this, player)`. Toàn bộ cây UI nằm trong `ContractCanvas` (`ScreenSpaceOverlay`, `sortingOrder = 200`, `pixelPerfect = true`, độ phân giải tham chiếu `1280×720`).

#### Phân tích 5 kỹ thuật lập trình UI nổi bật trong `ContractUI.cs`
1. **Dựng Widget Pixel Art chuẩn 9-Slice (`SlicedImage`, `ButtonAt`, `CreatePixelSlider`):**
   ```csharp
   image.type = sprite != null ? UIImage.Type.Sliced : UIImage.Type.Simple;
   image.pixelsPerUnitMultiplier = ppuMultiplier; // 0.5f giúp viền pixel dày sắc nét
   image.raycastTarget = false; // Tắt raycast trên mọi khung trang trí & chữ, chỉ bật trên Button & Slider Handle
   ```
   * *Giải thích:* Tắt `raycastTarget` trên hàng chục phần tử trang trí/label giúp `GraphicRaycaster` không phải kiểm tra va chạm chuột thừa mỗi frame và tránh chặn nhầm click chuột lên nút.
2. **Tự động co giãn thích ứng đa tỷ lệ màn hình (`FitLayout`):**
   ```csharp
   float fit = Mathf.Min(1, Mathf.Min((available.x - 48) / 1120, (available.y - 40) / 640));
   shell.localScale = Vector3.one * Mathf.Max(.1f, fit);
   slotStrip.anchoredPosition = new Vector2(-slotStrip.sizeDelta.x * slotsFit * .5f,
       available.x < 1040 ? 28 + 126 * panelFit + 24 + slotStrip.sizeDelta.y * slotsFit : 28 + slotStrip.sizeDelta.y * slotsFit);
   ```
   * *Giải thích:* Ở màn hình rộng `16:9` (`>= 1040 px`), thanh Hotbar 4 slot nằm ngang hàng ở đáy giữa giữa bảng Máu (trái) và bảng Đạn (phải). Khi thu nhỏ cửa sổ hoặc chơi ở màn hình `4:3` (`< 1040 px`), `FitLayout()` tự động đẩy thanh Hotbar lên tầng trên để **không bao giờ chồng lấn** lên thanh Máu và Đạn.
3. **Tối ưu Dirty-Checking trong `RefreshMenu()` (dòng 751–761):**
   ```csharp
   if (menuPhase == state && lastCredits == p.credits && lastDamage == p.damageLevel &&
       lastMagazine == p.magazineLevel && lastCompleted == p.completedContracts &&
       lastPotionCount == curPotion && lastPistolAmmo == curPistol && lastRifleAmmo == curRifle &&
       lastTabSupplies == showingSuppliesTab && lastSelectedMap == selectedMapIndex) return;
   ```
   * *Giải thích:* Vì `Update()` gọi `Refresh()` mỗi khung hình, kiểm tra 10 biến cache `last*` giúp bỏ qua toàn bộ việc nối chuỗi và cập nhật `TMP_Text` khi không có dữ liệu nào thay đổi — giảm mạnh phân bổ chuỗi rác trên bộ nhớ.
4. **Hiệu ứng cộng dồn Popup tiền xu & Cảnh báo động (`OnCreditsAdded`, `OnStatusMessage`, `RefreshHUD`):**
   * Khi nhặt liên tiếp nhiều đồng xu, `pendingPopupAmount += amount` cộng dồn ngay trên dòng chữ (`+10 xu → +20 xu → +40 xu`), đặt `coinPopupTimer = 1.6 s` rồi giảm dần độ mờ alpha trong 0.4 giây cuối.
   * Trên HUD, thanh máu tự chuyển đỏ cảnh báo khi `hp / maxHealth <= 25%`, số đạn đổi sang màu cam nhấn `Accent` khi còn `<= 3 viên`, và bảng rút lui đổi chữ từ `"XX m • RÚT LUI"` thành `"[E] NHẬN THƯỞNG"` khi bước vào bán kính `2.5 m`.
5. **Tự phục hồi EventSystem (`EnsureUIInput`):**
   * Đảm bảo luôn có `EventSystem` kèm `InputSystemUIInputModule`, tự tắt các module legacy (`StandaloneInputModule`) gây xung đột và gọi `AssignDefaultActions()` nếu thiếu action `point`/`leftClick` — đảm bảo mọi nút bấm trên màn hình luôn hoạt động ổn định trong cả Editor lẫn bản Build.

---

## 8. HỆ THỐNG ĐỒ HỌA, VFX, SHADER & ÂM THANH TỔNG HỢP

### 8.1. Shader Graph & Hiệu ứng hình ảnh (VFX)
* **Boss Laser Shader:** [`Assets/VFX/Monster1/Shaders/Monster1Laser.shadergraph`](file:///d:/Vuong/Nam%204/GunQuest/Assets/VFX/Monster1/Shaders/Monster1Laser.shadergraph) kết hợp 3 material (`LaserGlow.mat`, `LaserBody.mat`, `LaserCore.mat`) tạo tia năng lượng có lõi sáng mạnh, viền phát quang và điểm nổ cuối tia (`LaserEndpointFlare.mat`, `LaserEndpointGlow.mat`).
* **VFX Prefabs tại `Assets/Resources/VFX/`:**
  * `vfx_MuzzleFlash_01.prefab` — Tia lửa đầu nòng khi bắn súng.
  * `vfx_Impact_01.prefab` — Tia lửa va chạm đạn/cận chiến.
  * `vfx_Heal_01.prefab` — Hào quang hồi phục khi uống bình máu.
* **VFX sinh bằng code tại runtime:** Vệt đạn HDR (`WeaponEffects.CreateTracer`) và hạt nổ lấp lánh vàng khi nhặt xu (`GoldCoin.SpawnCollectSparkle`).

### 8.2. Âm thanh tổng hợp thời gian thực (Procedural PCM Audio)
Điểm kỹ thuật đáng chú ý của GunQuest là ngoài file thu sẵn (`Monster1LaserLoop.wav`), 3 hiệu ứng âm thanh cốt lõi được **tổng hợp trực tiếp bằng công thức toán học thành sóng PCM 44.1 kHz** thông qua `AudioClip.Create`:

| Hiệu ứng | Script sinh âm | Công thức & đặc trưng sóng âm |
|:---|:---|:---|
| **Tiếng súng nổ** | `WeaponEffects.CreateShotSound` | Nhiễu trắng (72%) + sóng sin 620 rad/s (28%), tắt dần theo hàm mũ $e^{-42t}$ trong `0.09 s` |
| **Tiếng hồi máu** | `PlayerWeapons.CreateHealSound` | Quét tần số tuyến tính `440 Hz → 880 Hz` kèm họa âm bậc 2, bao biên độ hình sin trong `0.55 s` |
| **Tiếng nhặt xu** | `GoldCoin.PlayCoinSound` | Hợp âm 2 nốt chuông nối tiếp: B5 (`987.77 Hz`, 50ms) → E6 (`1318.51 Hz`, 130ms), tắt dần theo hàm mũ |

---

## 9. HƯỚNG DẪN CHUẨN BỊ BẢO VỆ & CÂU HỎI VẤN ĐÁP KỸ THUẬT

### 9.1. Phần dành cho Phan Khánh Vương (`2312802`)
* **Câu hỏi 1:** *Làm sao để súng cầm tay ở góc nhìn FPS không bị cắt xuyên qua tường khi nhân vật áp sát vật cản?*
  * **Trả lời:** Trong `PlayerCameraFollow.cs`, nhóm dùng kỹ thuật **URP Camera Stacking**: tách riêng 1 `WeaponCamera` ở chế độ `Overlay` chỉ vẽ Layer 6 (`nearClipPlane = 0.01`) chồng lên `MainCamera` (`Base`, tắt Layer 6). Vì Overlay Camera xóa bộ đệm độ sâu (`CameraClearFlags.Depth`) trước khi vẽ, mô hình vũ khí luôn hiển thị hoàn chỉnh trước mọi vật thể môi trường.
* **Câu hỏi 2:** *Tại sao dùng `Physics.RaycastNonAlloc` thay vì `Physics.Raycast` hay bắn đạn vật lý cho súng?*
  * **Trả lời:** Với tốc độ đầu đạn thực tế cao trong bản đồ ~150 m, Hitscan cho phản hồi tức thì và không bị lỗi đạn xuyên vật cản do trôi frame (tunneling). Dùng `RaycastNonAlloc` với mảng `RaycastHit[16]` cấp phát sẵn giúp **không phát sinh rác bộ nhớ (Zero GC)** mỗi lần bắn liên thanh.
* **Câu hỏi 3:** *Cơ chế ngăn gian lận khi nạp đạn hoặc đổi vũ khí hoạt động thế nào?*
  * **Trả lời:** `PlayerWeapons.cs` tách riêng mảng `magazines[]` và `reserves[]`. Nếu người chơi đổi slot trong lúc đang nạp đạn, `Equip()` gọi `CancelReload()` dừng Coroutine trước khi cộng đạn; nếu nhấn tạm dừng (`Time.timeScale = 0`), `WaitForSeconds` tự động đóng băng tiến trình nạp.

### 9.2. Phần dành cho Phùng Nguyễn Hoài Bo (`2312585`)
* **Câu hỏi 1:** *AI quái vật bắn xa xử lý khoảng cách và tránh việc đi chồng lên người chơi ra sao?*
  * **Trả lời:** `EnemyAI.cs` đặt khoảng cách ưu tiên `preferredRange = 8 m`. Khi người chơi ở xa hơn `9 m`, quái tiến lên; khi áp sát dưới `6.5 m`, quái tự lùi lại; trong vùng `6.5–9 m`, quái tính vector vuông góc `Cross(Up, dirToPlayer)` để đi ngang né đạn (strafe). Kết hợp `NavMeshAgent` bật `HighQualityObstacleAvoidance` giúp quái không kẹt vào cây đá.
* **Câu hỏi 2:** *Tia Laser của Boss `Monster1` bám mục tiêu và gây sát thương như thế nào để cân bằng gameplay?*
  * **Trả lời:** Hướng mắt xoay bám theo người chơi bằng giảm chấn mũ `1 - exp(-eyeTrackingSpeed * dt)` để người chơi vẫn có thể né sang ngang hoặc nấp sau đá/tinh thể băng (vì `TraceLaser` dùng `RaycastNonAlloc` nên tia dừng ở vật cản gần nhất). Sát thương chia theo nhịp `laserDamageInterval = 0.2 s` thay vì trừ mỗi frame, đi kèm hiệu ứng tia 3 lớp và đèn động trong `MonsterEffects.cs`.
* **Câu hỏi 3:** *Quy trình xây dựng 2 bản đồ 3D và đảm bảo AI đi lại không bị lỗi?*
  * **Trả lời:** Cả 2 bản đồ đều dùng **Unity Terrain** (`513×513` heightmap, 4 lớp Terrain Layer), bố trí mô hình Low-Poly có collider thân gọn và nướng bề mặt điều hướng bằng **`NavMeshSurface`**. Sau mỗi lần chỉnh sửa địa hình (như san phẳng lòng suối ở *Autumn Valley* hay mặt hồ băng ở *Icebound Pass*), nhóm đều Bake lại `NavMeshData` và kiểm tra đường đi `NavMesh.CalculatePath` đạt `PathComplete` từ trại xuất phát đến điểm Boss.

### 9.3. Phần dành cho Nguyễn Ngọc Trường Dân (`2312590`)
* **Câu hỏi 1:** *Cơ chế cận chiến làm sao đồng bộ đúng lúc vung gậy và không đánh xuyên qua tường/đá?*
  * **Trả lời:** `MeleeAttackTiming` định nghĩa mốc `ImpactTime` (`0.22 s` cho gậy, `0.12 s` cho đánh nhanh) và tổng `Duration`. `PlayerMelee.Update()` chỉ gọi `ApplyImpact()` đúng thời điểm `elapsed >= ImpactTime`, sau đó dùng `Physics.SphereCastAll`, sắp xếp kết quả theo khoảng cách tăng dần và `break` ngay ở vật thể gần nhất — nếu tường/đá đứng trước quái thì đòn đánh bị chặn lại.
* **Câu hỏi 2:** *Tại sao toàn bộ giao diện Pixel UI được dựng hoàn toàn bằng code trong `ContractUI.cs` thay vì kéo thả Prefab Canvas?*
  * **Trả lời:** Dựng UI động giúp giao diện độc lập hoàn toàn với từng Scene (**Scene-independent**): bất kỳ màn chơi mới nào chỉ cần đặt object `ContractGame` là tự sinh đủ HUD, Bảng nhiệm vụ 2 map, Cửa hàng 2 tab, Cài đặt và hộp thoại About mà không bao giờ gặp lỗi mất tham chiếu (`MissingReference`) hoặc xung đột merge scene trên Git.
* **Câu hỏi 3:** *Dữ liệu tiền xu, nâng cấp và cài đặt được bảo toàn thế nào khi thua trận hoặc đổi bản đồ?*
  * **Trả lời:** `ContractProgress` tuần tự hóa thành JSON qua `JsonUtility` và ghi xuống `PlayerPrefs` ngay sau mỗi lần mua đồ, nhặt xu hoặc rút lui thành công; khi Retry hay chuyển từ *Autumn Valley* sang *Icebound Pass*, `ContractGame` nạp lại `ContractProgress.Load()` và đồng bộ sang `PlayerWeapons.SyncPurchase()`. Riêng `GameSettings` tự áp dụng cấu hình âm thanh/FOV/độ nhạy ngay khi load scene nhờ `[RuntimeInitializeOnLoadMethod]`.
