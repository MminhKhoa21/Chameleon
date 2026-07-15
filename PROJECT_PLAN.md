# PROJECT CHAMELEON — KẾ HOẠCH PHÁT TRIỂN

> Tài liệu kế hoạch cho một game 3D multiplayer ngụy trang, được xây dựng như sản phẩm mới và không sao chép tên, nhân vật, bản đồ, UI, âm thanh hoặc tài sản của game tham khảo.

## 1. Tầm nhìn sản phẩm

**Project Chameleon** là game party stealth 3D:

- 1 người chơi là **Seeker**.
- 1–3 người chơi là **Hider**.
- Hider lấy màu hoặc chất liệu từ môi trường, áp lên từng vùng cơ thể, tạo dáng và hòa vào cảnh vật.
- Seeker tìm và loại Hider trước khi hết thời gian.
- Mỗi trận kéo dài khoảng 4–6 phút, dễ hiểu nhưng có không gian để đấu trí.

### Khác biệt sản phẩm cần giữ

Không chỉ sao chép màu. Thiết kế dài hạn nên có:

- Camouflage Energy: ngụy trang tiêu hao năng lượng.
- Surface Classes: gỗ, kim loại, đá, vải và kính có đặc tính khác nhau.
- Pose Stability: đứng yên lâu giúp hòa vào môi trường tốt hơn.
- Trace System: chạy hoặc đổi vị trí để lại dấu vết ngắn hạn.
- Seeker Gadgets: đèn UV, máy quét nhiệt hoặc lựu đạn sơn.
- Environmental Events: thay đổi ánh sáng, mở cửa, di chuyển vật thể.

Các cơ chế mở rộng chỉ được triển khai sau khi MVP chứng minh game vui.

---

## 2. Phạm vi MVP

| Hạng mục | Phạm vi MVP |
|---|---|
| Nền tảng | Windows PC |
| Người chơi | 2–4 |
| Vai trò | 1 Seeker, 1–3 Hider |
| Camera | Hider third-person, Seeker first-person |
| Bản đồ | 1 arena trong nhà |
| Ngụy trang | 6 vùng cơ thể, lấy Surface ID từ môi trường |
| Pose | Đứng, ngồi, nằm, ép tường |
| Combat | 1 súng raycast |
| Kết nối | Room code |
| Sau khi bị loại | Spectator |
| Kết thúc | Result screen và rematch |
| Server | Server-authoritative sau vertical slice offline |

### Không thuộc MVP

- Mobile.
- Voice chat.
- Shop hoặc battle pass.
- Ranking.
- Clan.
- Friend system.
- Nhiều bản đồ.
- Free UV painting.
- Matchmaking toàn cầu.
- AI bot production.

---

## 3. Công nghệ

### Game

- Unity 6 LTS; pin chính xác phiên bản trong `ProjectSettings/ProjectVersion.txt`.
- C#.
- Universal Render Pipeline.
- Unity Input System.
- Cinemachine.
- Animator/Mecanim.
- TextMeshPro và uGUI.
- ProBuilder cho graybox.
- Blender cho model, rig, UV và LOD.

### Multiplayer

- Photon Fusion 2.
- Server Mode hoặc Dedicated Server topology.
- Linux headless build.
- Server tick mục tiêu ban đầu: 30 Hz.
- Lag-compensated hit validation cho Seeker.

### Backend ngoài trận đấu

Chỉ thêm khi MVP cần lưu dữ liệu:

- FastAPI cho API quản trị hoặc dịch vụ phụ.
- Supabase/PostgreSQL cho account, profile, cosmetic inventory và match history.
- Không dùng FastAPI WebSocket để mô phỏng physics real-time của trận đấu.

### Quản lý mã nguồn

- GitHub.
- Git LFS cho model, texture, audio và file nhị phân lớn.
- Nhánh mặc định đề xuất: `development`.
- Nhánh tính năng: `feature/<ten-tinh-nang>`.
- Pull request nhỏ, có tiêu chí kiểm chứng rõ ràng.

---

## 4. Kiến trúc tổng thể

```text
Unity Client
├── Input
├── Camera
├── Local presentation
├── Camouflage rendering
├── UI / Audio
└── Network prediction
          │
          │ input + requests
          ▼
Unity Dedicated Game Server
├── Match state machine
├── Role assignment
├── Movement validation
├── Camouflage validation
├── Wall-stick validation
├── Lag-compensated shooting
└── Score / timer / elimination
          │
          │ match result
          ▼
Persistent Backend
├── Account
├── Profile
├── Cosmetics
├── Match history
└── Analytics
```

### Quy tắc authority

- Client gửi input và request.
- Server quyết định role, timer, hit, elimination, winner và camouflage state hợp lệ.
- Client không được tự báo “đã bắn trúng”, “đã thắng” hoặc “đã đổi role”.
- Dữ liệu hình ảnh cục bộ có thể khác nhau trong lúc render, nhưng game state phải đồng nhất.

---

## 5. Hệ thống ngụy trang MVP

### Camouflage Surface

Mỗi bề mặt copy được có dữ liệu ổn định:

```csharp
public sealed class CamouflageSurface : MonoBehaviour
{
    public ushort SurfaceId;
    public Color BaseColor;
    public SurfaceCategory Category;
    [Range(0f, 1f)] public float Metallic;
    [Range(0f, 1f)] public float Smoothness;
}
```

`SurfaceId` phải cố định trong cùng một phiên bản map.

### Luồng lấy mẫu

```text
Camera Raycast
→ phát hiện CamouflageSurface
→ lấy SurfaceId
→ kiểm tra khoảng cách và line-of-sight
→ lưu sample hiện tại
→ áp vào body zone
```

### Body zones

- Head.
- Torso.
- Left Arm.
- Right Arm.
- Left Leg.
- Right Leg.

Trạng thái đồng bộ:

```text
BodyZone + SurfaceId
```

Không gửi texture qua mạng.

### Rendering

MVP ưu tiên:

- Material Property Block.
- Shared material.
- Dữ liệu màu/chất liệu theo `SurfaceId`.
- Không tạo material mới mỗi lần người chơi đổi màu.

Free UV painting bằng RenderTexture chỉ triển khai sau closed alpha.

---

## 6. Cấu trúc repository

```text
Project-Chameleon/
├── AGENTS.md
├── CODEX.md
├── PROJECT_PLAN.md
├── SKILLS.md
├── Assets/
│   └── _Game/
│       ├── Art/
│       ├── Audio/
│       ├── Config/
│       ├── Core/
│       ├── Gameplay/
│       │   ├── Camouflage/
│       │   ├── Characters/
│       │   ├── Match/
│       │   ├── Roles/
│       │   ├── Spectator/
│       │   ├── WallStick/
│       │   └── Weapons/
│       ├── Networking/
│       ├── Prefabs/
│       ├── Rendering/
│       ├── Scenes/
│       ├── Tests/
│       └── UI/
├── Packages/
├── ProjectSettings/
├── ServerTools/
└── Documentation/
```

### Assembly Definitions dự kiến

```text
Chameleon.Core
Chameleon.Gameplay
Chameleon.Rendering
Chameleon.Networking
Chameleon.UI
Chameleon.Tests
```

Chỉ tạo asmdef khi có module thực tế cần tách; không tạo kiến trúc rỗng để “chuẩn bị tương lai”.

---

## 7. Lộ trình 20 tuần

## Giai đoạn 0 — Product foundation

### Tuần 1: GDD một trang

Đầu ra:

- Core loop.
- Luật thắng/thua.
- Thời gian round.
- Hành động của Seeker và Hider.
- Sơ đồ map.
- Phong cách hình ảnh.
- MVP và non-MVP.
- Ba điểm khác biệt so với game tham khảo.

**Gate:** Có thể giải thích game trong 30 giây và người nghe hiểu mục tiêu của cả hai vai trò.

---

## Giai đoạn 1 — Unity foundation

### Tuần 2: Khởi tạo project

- Tạo Unity 6 LTS URP project.
- Bật Visible Meta Files và Force Text serialization.
- Cài Input System, Cinemachine, TextMeshPro, ProBuilder và Test Framework.
- Cấu hình Git, Git LFS và `.gitignore`.
- Tạo scene:
  - `00_Boot`
  - `01_MainMenu`
  - `02_PrototypeArena`
  - `03_CamouflageLab`
  - `04_NetworkLab`

**Gate:** Project clone sang máy khác và mở không mất reference hoặc GUID.

### Tuần 3: Hider controller

- Walk.
- Run.
- Jump.
- Gravity.
- Ground check.
- Third-person camera.
- Idle/walk/run/jump animation.

**Gate:** Không xuyên tường, camera không rung và chơi ổn định ở 60 FPS trong graybox.

---

## Giai đoạn 2 — Core loop offline

### Tuần 4: Seeker và role

- `PlayerRole`.
- Camera theo role.
- Spawn theo role.
- Khóa action không phù hợp role.
- Role reveal.

### Tuần 5: Match state machine

```text
Lobby
→ RoleReveal
→ Hiding
→ Hunting
→ PostMatch
→ Rematch
```

- Countdown.
- Round timer.
- Win condition.
- Restart round không reload toàn bộ project state.

**Gate:** Chơi liên tục 10 round offline không lỗi state.

---

## Giai đoạn 3 — Camouflage MVP

### Tuần 6: Surface sampling

- `CamouflageSurface`.
- Raycast lấy mẫu.
- Preview sample.
- Khoảng cách tối đa.
- Layer mask.
- Cooldown chống spam.

### Tuần 7: Body-zone camouflage

- Sáu vùng cơ thể.
- Áp material bằng Material Property Block.
- Reset camouflage.
- Debug view hiển thị `SurfaceId`.

### Tuần 8: Pose và wall-stick

- Đứng, ngồi, nằm, ép tường.
- Kiểm tra surface normal.
- Snap position và rotation.
- Detach an toàn.
- Không cập nhật MeshCollider từ skinned mesh mỗi frame.

**Gate:** Hider lấy mẫu, đổi từng vùng, tạo dáng và ép tường ổn định.

---

## Giai đoạn 4 — Seeker gameplay

### Tuần 9: Weapon

- Crosshair.
- Raycast shooting.
- Fire rate.
- Ammo.
- Reload.
- Hitbox.
- Impact effect.
- Không bắn xuyên tường.

### Tuần 10: Elimination và spectator

- Elimination.
- Spectator camera.
- Result screen.
- Rematch.

### Vertical Slice 1

```text
Main Menu
→ Role Reveal
→ Hiding
→ Hunting
→ Elimination
→ Result
→ Rematch
```

**Gate:** Không cài Photon Fusion trước khi vertical slice offline hoàn chỉnh.

---

## Giai đoạn 5 — Playtest

### Tuần 11: Graybox map

- Phòng khách.
- Nhà kho.
- Hành lang.
- Khu vực cao thấp.
- Ít nhất tám nhóm vật liệu.
- Không có góc bất tử.

### Tuần 12: Local playtest

Ghi lại:

- Tỷ lệ thắng mỗi role.
- Thời gian phát hiện đầu tiên.
- Số lần đổi vật liệu.
- Số lần dùng pose.
- Vị trí ít được sử dụng.
- Tỷ lệ rematch.
- Lỗi khiến người chơi không hiểu mục tiêu.

**Gate:** Người mới hiểu game, cả hai vai có quyết định thú vị và người chơi muốn rematch.

---

## Giai đoạn 6 — Multiplayer foundation

### Tuần 13: Network Lab

- Tạo/join room bằng code.
- Hai client kết nối.
- Spawn/despawn.
- Join/leave.
- Hiển thị ping.
- Test nhiều cửa sổ trên cùng máy.

### Tuần 14: Network movement

- Network input.
- Input authority và state authority.
- Prediction.
- Reconciliation.
- Remote interpolation.
- Animation remote.

Không gửi Transform bằng RPC mỗi frame.

### Tuần 15: Network match state

Server quyết định:

- Role.
- Spawn.
- Match phase.
- Timer.
- Winner.
- Rematch.

---

## Giai đoạn 7 — Network gameplay

### Tuần 16: Camouflage authority

Client request:

```text
SurfaceId + BodyZone + RequestTick
```

Server kiểm tra:

- Player là Hider.
- Surface tồn tại.
- Khoảng cách hợp lệ.
- Có line-of-sight.
- Zone hợp lệ.
- Không vượt rate limit.

### Tuần 17: Pose và wall-stick authority

Đồng bộ:

```text
PoseId
AttachedSurfaceId
AttachedPosition
AttachedRotation
```

Không đồng bộ từng bone.

### Tuần 18: Shooting authority

- Client gửi fire input và aim.
- Server kiểm tra ammo và fire rate.
- Lag compensation.
- Server raycast.
- Server quyết định hit và elimination.

---

## Giai đoạn 8 — Dedicated Server và alpha

### Tuần 19: Dedicated Server

Build profile:

- Windows Client.
- Linux Dedicated Server.

Test:

- 1 server + 4 client.
- Disconnect giữa trận.
- Join/leave liên tục.
- Latency 100–150 ms.
- Packet loss 2–5%.
- Request sai hoặc spam.
- Chơi nhiều round không restart server.

### Tuần 20: Closed Alpha

Bản alpha cần có:

- Room code.
- 2–4 người.
- Một map.
- Camouflage sáu vùng.
- Pose.
- Wall-stick.
- Shooting.
- Spectator.
- Rematch.
- Server-authoritative state.
- Client và server logs.

---

## 8. Definition of Done cho MVP

- 4 người hoàn thành được một trận.
- Server quyết định role, timer, hit, elimination và winner.
- Tất cả client nhìn thấy cùng camouflage state.
- Không bắn xuyên tường.
- Không thể đổi role hoặc tự hồi sinh từ client.
- Disconnect không làm server crash.
- Chơi nhiều round không restart server.
- Client mục tiêu giữ 60 FPS.
- Server giữ simulation tick ổn định.
- Không có GC allocation đáng kể mỗi frame trong gameplay chính.
- Người mới hiểu game mà không cần giải thích dài.
- Có log đủ để tái hiện lỗi.
- Có build number và commit SHA trong màn hình debug.

---

## 9. Rủi ro chính

| Rủi ro | Cách giảm |
|---|---|
| Làm multiplayer quá sớm | Gate bắt buộc: vertical slice offline |
| Shader quá phức tạp | Body-zone trước, free painting sau |
| Scope tăng liên tục | Mọi tính năng mới phải vào backlog |
| Desync | Server-authoritative state, test latency |
| Băng thông lớn | Đồng bộ ID/command, không đồng bộ texture |
| Asset làm chậm tiến độ | Graybox trước, art pass sau playtest |
| Copyright/trademark | Tự tạo tên, nhân vật, map, UI, âm thanh |
| Merge conflict scene/prefab | Scene nhỏ, prefab ownership, Force Text |
| Broken GUID | Không xóa hoặc sửa `.meta` thủ công |
| Premature optimization | Đo bằng Profiler trước khi tối ưu |

---

## 10. Sprint 1 — Việc làm ngay

### PCH-001: Khởi tạo repository

**Kết quả:**

- Repository có `development`.
- Có `.gitignore`.
- Git LFS theo dõi file lớn.
- Có `AGENTS.md`, `CODEX.md`, `PROJECT_PLAN.md`, `SKILLS.md`.

### PCH-002: Tạo Unity project

**Kết quả:**

- Unity 6 LTS URP.
- Editor version được pin.
- Visible Meta Files.
- Force Text serialization.
- Project mở lại không warning quan trọng.

### PCH-003: Tạo Prototype Arena

**Kết quả:**

- Sàn, tường, cầu thang, hành lang.
- Mười khối vật thể.
- Tám material.
- Layer collision hợp lý.

### PCH-004: Tạo Hider controller

**Kết quả:**

- Walk, run, jump.
- Ground check.
- Third-person camera.
- Không xuyên tường.
- Có debug overlay FPS.

### PCH-005: Build 0.0.1

**Tên:**

```text
Chameleon_Prototype_0.0.1
```

**Gate:** Một người khác tải build và điều khiển được nhân vật mà không cần mở Unity Editor.

---

## 11. Tài liệu tham khảo

- Karpathy-inspired coding-agent guidelines:  
  https://github.com/multica-ai/andrej-karpathy-skills/blob/main/CLAUDE.md
- OpenAI Codex repository:  
  https://github.com/openai/codex
- Unity Manual:  
  https://docs.unity3d.com/
- Photon Fusion documentation:  
  https://doc.photonengine.com/fusion/
