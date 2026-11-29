# Kiểm tra lại setup sau khi dọn — D:/CNM

Kết luận: **đủ môi trường để bắt đầu phát triển**, 24/24 kiểm tra đạt; không cần tải thêm thư viện bắt buộc lúc này. Unity MCP 10.3.0 vẫn kết nối đúng project, target Android ARM64/IL2CPP, URP 2D và ARCore loader đã có. API của Unity khớp backend ở 127.0.0.1:18801.

## Xác minh lại

- Python/API/ML/Docker: runtime và dependency đạt; 4 test backend chạy lại đều đạt.
- 70 package Unity đều có archive, không có package cache ngoài lock.
- 193 archive đúng hash; 36 PNG nguồn không đổi; 41 clip/372 frame, 4 map, 10 prefab và 8 scene còn đủ.
- APK hiện có đúng hash và khớp fingerprint source/config hiện tại. Lần kiểm tra này đối chiếu bằng chứng build Android/offline cùng 5 Edit Mode và 1 Play Mode test đã đạt; không build hoặc chạy lại Unity tests vì không đổi nội dung Unity.
- Không có lỗi biên dịch hiện hành. Cảnh báo tooling ARCore/Diagnostics và deprecation của HTTP test client không chặn setup; không nâng phiên bản lock chỉ để ẩn cảnh báo.

## Phần dư và phần có thể dọn

| Mục | Đánh giá | Xử lý |
|---|---|---|
| .pytest_cache ở gốc | Cache test tạo lại được | Đã dọn; thêm pytest.ini để cache nằm trong .cache/pytest-cache |
| 2d_tk, MuseumAdventure | Không được game tham chiếu | Đã xóa theo yêu cầu dọn thư mục ngoài game |
| KT_LT | Khoảng 11,6 MB MNIST/model của phần khác; game không tham chiếu | Đã xóa toàn bộ thư mục theo yêu cầu |
| BackupThisFolder của bản build | Khoảng 645 MB, dữ liệu debug sinh tự động | Giữ để debug APK development; có thể tái tạo khi build |
| .venv, .venv-ml, dependencies, .cache | Môi trường tách biệt, bộ offline và cache build có chủ đích | Giữ |
| outputs, ZIP animation, bằng chứng và bản sao trước setup | Nguồn đã duyệt và khả năng phục hồi | Giữ |

Việc kiểm tra/dọn giới hạn trong D:/CNM; không đổi cấu hình máy hoặc project khác.

Bằng chứng: [setup-final-audit.json](../evidence/Setup/setup-final-audit.json) và [workspace-readiness.json](../evidence/Setup/workspace-readiness.json). Hướng dẫn: [UNITY-MCP-WORKFLOW.md](UNITY-MCP-WORKFLOW.md).

Đây là setup và foundation. Gameplay hoàn chỉnh, model được train bằng dữ liệu thật, thử AR/Android trên điện thoại và cloud HTTPS vẫn là các bước phát triển tiếp theo.

Lần dọn thư mục ngoài game đã hoàn tất: xóa `2d_tk`, `MuseumAdventure`, `KT_LT`, tổng 11.623.126 byte dữ liệu. Biên bản: [unrelated-folders-cleanup.json](../evidence/Workspace/unrelated-folders-cleanup.json). Project Unity, MCP và môi trường game được giữ nguyên.
