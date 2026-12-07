# Bằng chứng kiểm tra có ngày

Mỗi JSON mô tả một lần chạy và giới hạn lúc đó. Không coi ngày cũ là phiên bản runtime đang chạy, không sửa số đo cũ thành kết quả của nguồn mới và không cộng các lần riêng thành một lượt đầy đủ.

- Trạng thái đối chiếu nhánh GitHub: [github-sync.json](github-sync.json); dùng ngày và commit được ghi bên trong.
- Game/build/dọn workspace 08/12: [current-2026-12-08.json](current-2026-12-08.json).
- Trạng thái chức năng hiện tại: [CURRENT-STATE](../CURRENT-STATE.md).
- Lượt tổng hợp gần đây: [06/12](current-2026-12-06.json), [dọn workspace/data 07/12](workspace-cleanup.json), [dashboard 07/12](adafruit-dashboard.json).
- Các JSON khác là bằng chứng tính năng theo từng mốc (HUD, map, kỹ năng, phép, DL và cloud); dùng đúng ngày/phạm vi được ghi.
- Log/XML/ảnh đầy đủ, APK/EXE và save cá nhân chỉ lưu ở workspace, không có trong thư mục Git này.
