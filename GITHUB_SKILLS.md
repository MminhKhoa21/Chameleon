# GITHUB SKILLS ĐƯỢC CHỌN

## Nguồn

Repository:

```text
https://github.com/gamedev-skills/awesome-gamedev-agent-skills
```

Commit đã kiểm tra khi tạo pack:

```text
570ddbecda2a48c3d456f2b649f571e16ae3cc07
```

License được repository công bố: Apache-2.0.

Các skill được cài bằng `npx skills`, không được sao chép cứng vào ZIP để tránh giữ phiên bản lỗi thời. File `GITHUB_SKILLS_MANIFEST.json` lưu danh sách và commit đã xem xét.

## Danh sách cài cho Project Chameleon

### Unity nền tảng

- `unity-csharp-scripting`: lifecycle, component model, coroutine và serialization.
- `unity-input-system`: action map, binding và input device.
- `unity-physics`: collider, rigidbody, layer và raycast.
- `unity-animation`: Animator, state machine, blend tree và humanoid animation.
- `unity-scriptableobjects`: dữ liệu cấu hình có kiểm soát.
- `unity-build-pipeline`: build/player settings và pipeline phát hành.

### Gameplay và kỹ thuật 3D

- `shader-programming`: UV, vertex/fragment và shader concepts.
- `physics-tuning`: fixed timestep, collision stability và gameplay feel.
- `level-design`: graybox, pacing và bố trí không gian.
- `camera-systems`: third-person, first-person và camera feedback.
- `game-ui-ux`: HUD, menu, scaling và focus navigation.
- `game-feel`: feedback, hit-stop, tween và screen shake.
- `performance-optimization`: quy trình profile-first.

### Workflow phù hợp game này

- `fps-shooter`: Seeker controller, aim và hitscan.
- `prototype-fast`: vertical slice nhanh, cắt scope và kiểm chứng gameplay.

## Skill không cài ở giai đoạn đầu

- AI, procedural generation, dialogue, RPG, inventory và publishing.
- Save system, audio nâng cao và Steam publishing chỉ thêm khi roadmap tới giai đoạn đó.
- Skill của engine khác như Godot, Unreal, Phaser hoặc Roblox.

## Quy tắc ưu tiên

Khi skill GitHub mâu thuẫn với project:

1. `AGENTS.md`
2. `CODEX.md`
3. `PROJECT_PLAN.md`
4. Skill riêng của Project Chameleon
5. Skill GitHub bên ngoài

Các skill bên ngoài tham chiếu Unity 6.0 LTS; phiên bản được pin trong repository Project Chameleon luôn là nguồn sự thật.
