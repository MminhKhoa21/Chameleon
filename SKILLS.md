# CODEX SKILLS CHO PROJECT CHAMELEON

Bộ starter này gồm sáu skill chuyên biệt. Mỗi skill là một thư mục chứa `SKILL.md` với YAML frontmatter theo cấu trúc Codex.

## 1. Cách cài trên Windows

Mở PowerShell tại thư mục chứa `codex-skills`:

```powershell
New-Item -ItemType Directory -Force "$HOME\.codex\skills" | Out-Null
Copy-Item -Recurse -Force ".\codex-skills\*" "$HOME\.codex\skills\"
```

Khởi động lại phiên Codex sau khi copy.

Codex system skill hướng dẫn rằng skill tùy chỉnh thường được đặt trong `$CODEX_HOME/skills`, hoặc `~/.codex/skills` khi không đặt `CODEX_HOME`.

## 2. Sáu skill nên cài ngay

### `unity-project-bootstrap`

Dùng khi:

- Tạo Unity project mới.
- Chuẩn hóa folder.
- Cấu hình serialization, Git và Git LFS.
- Cài package nền tảng.
- Kiểm tra project có thể clone và mở lại an toàn.

### `unity-gameplay-feature`

Dùng khi:

- Làm movement.
- Role system.
- Match state.
- Weapon.
- Spectator.
- UI gameplay.
- Sửa bug gameplay.

Skill ép quy trình: acceptance criteria → implementation tối thiểu → test → diff review.

### `unity-camouflage-system`

Dùng cho phần độc đáo nhất của game:

- `CamouflageSurface`.
- `SurfaceId`.
- Raycast sampling.
- Body-zone rendering.
- Material Property Block.
- Pose.
- Wall-stick.
- Chuẩn bị data để đồng bộ multiplayer.

### `photon-fusion-authority`

Chỉ dùng sau vertical slice offline hoặc trong `04_NetworkLab`.

Skill kiểm soát:

- Input Authority và State Authority.
- Prediction/interpolation.
- Networked state.
- RPC.
- Camouflage validation.
- Lag-compensated shooting.
- Dedicated server.

### `unity-test-and-build`

Dùng khi:

- Fix bug.
- Thêm feature.
- Chuẩn bị build.
- Kiểm tra EditMode/PlayMode.
- Xác minh client và dedicated-server build.
- Thu thập evidence trước khi báo hoàn thành.

### `unity-performance-audit`

Dùng khi:

- FPS thấp.
- Có GC spike.
- Draw call tăng.
- Server tick không ổn định.
- Network bandwidth cao.
- RenderTexture hoặc material gây tốn bộ nhớ.

Skill yêu cầu đo trước và sau, không tối ưu theo cảm tính.

## 3. Skill chưa cần cài ngay

Chỉ thêm khi bắt đầu giai đoạn tương ứng:

- `blender-unity-asset-pipeline`: khi thay graybox bằng art.
- `unity-shader-rendertexture-painting`: khi làm free UV painting.
- `unity-mobile-port`: sau PC closed alpha.
- `game-backend-profile-inventory`: khi thêm account, cosmetic và match history.
- `unity-ci-build-pipeline`: khi build alpha thường xuyên.
- `playtest-telemetry-analysis`: khi đã có nhiều người test.

Không nên tạo quá nhiều skill từ đầu. Skill chỉ có giá trị khi mô tả một workflow lặp lại hoặc kiến thức dự án mà Codex không thể tự suy ra.

## 4. Cấu trúc skill chuẩn

```text
skill-name/
├── SKILL.md
├── agents/
│   └── openai.yaml      # tùy chọn nhưng được khuyến nghị
├── scripts/             # khi cần thao tác xác định, lặp lại
├── references/          # tài liệu chỉ đọc khi cần
└── assets/              # template hoặc tài sản dùng cho output
```

Trong starter pack, mỗi skill chỉ có `SKILL.md` để giữ đơn giản. Thêm script/reference khi xuất hiện nhu cầu thực tế, không tạo trước để “phòng tương lai”.

## 5. Nguyên tắc viết skill

- Tên dùng chữ thường và dấu gạch ngang.
- `name` và `description` phải mô tả chính xác lúc skill nên kích hoạt.
- Nội dung ngắn, tập trung vào procedure.
- Không lặp toàn bộ `CODEX.md` trong từng skill.
- Dùng reference file cho tài liệu dài.
- Dùng script cho thao tác dễ sai hoặc phải lặp nhiều lần.
- Mọi skill phải có tiêu chí kiểm chứng.
- Thử skill trên task thật rồi mới mở rộng.

## 6. Nguồn tham khảo

- Karpathy-inspired guidelines:  
  https://github.com/multica-ai/andrej-karpathy-skills/blob/main/CLAUDE.md
- OpenAI Codex skill creator sample:  
  https://github.com/openai/codex/blob/main/codex-rs/skills/src/assets/samples/skill-creator/SKILL.md
- OpenAI Codex repository:  
  https://github.com/openai/codex


---

# GitHub game-dev skill installer

This pack now stores custom skills directly under:

```text
.agents/skills/
```

Install the selected external game-dev skills with:

```powershell
.\install-github-skills.ps1
```

The selection and reviewed upstream commit are documented in `GITHUB_SKILLS.md` and `GITHUB_SKILLS_MANIFEST.json`.
