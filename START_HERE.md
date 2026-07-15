# START HERE — PROJECT CHAMELEON CODEX PACK

Đây là bộ ngữ cảnh và skill để đưa trực tiếp cho Codex khi bắt đầu dự án game mới.

## Thứ tự sử dụng

1. Giải nén gói này vào thư mục gốc của repository Unity.
2. Mở terminal tại thư mục đó.
3. Chạy `install-github-skills.ps1` trên Windows.
4. Mở lại Codex.
5. Kiểm tra skill bằng `/skills`.
6. Giao task đầu tiên cho Codex:

```text
Đọc AGENTS.md, CODEX.md và PROJECT_PLAN.md.
Dùng skill unity-project-bootstrap.
Khởi tạo Sprint 1 của Project Chameleon, nhưng không cài Photon Fusion và không làm multiplayer.
Trước khi sửa, hãy kiểm tra repository hiện tại và viết tiêu chí hoàn thành.
```

## File quan trọng

- `AGENTS.md`: hướng dẫn ngắn Codex tự đọc.
- `CODEX.md`: luật kỹ thuật chi tiết.
- `PROJECT_PLAN.md`: roadmap 20 tuần.
- `GITHUB_SKILLS.md`: các skill GitHub đã chọn và lý do.
- `.agents/skills/`: 6 skill riêng của Project Chameleon.
- `install-github-skills.ps1`: cài 15 skill game-dev từ GitHub vào project.

## Nguyên tắc bắt buộc

- Offline vertical slice trước multiplayer.
- Body-zone camouflage trước free UV painting.
- Không copy asset, map, UI, audio hoặc source code của game tham khảo.
- Không nâng Unity/package ngoài phạm vi task.
- Mọi kết quả phải có build/test/log hoặc runtime evidence.
