# Bằng chứng kiểm tra có ngày

Mỗi JSON mô tả một lần chạy và giới hạn lúc đó. Không coi ngày cũ là phiên bản runtime đang chạy, không sửa số đo cũ thành kết quả của nguồn mới và không cộng các lần riêng thành một lượt đầy đủ.

- Đối chiếu GitHub trước lần phát hành APK: [github-sync.json](github-sync.json); đây là snapshot có ngày/commit, không phải danh sách release được cập nhật tự động.
- Game/build/dọn workspace 08/12: [current-2026-12-08.json](current-2026-12-08.json).
- Phát hành link APK và dọn bổ sung 33 tệp ngày 08/12: [publication-2026-12-08.json](publication-2026-12-08.json); cùng APK/source build đã kiểm tra, thêm 27 test backend, không có lượt Unity/device/build mới.
- Trạng thái chức năng hiện tại: [CURRENT-STATE](../CURRENT-STATE.md).
- Lượt tổng hợp gần đây: [06/12](current-2026-12-06.json), [dọn workspace/data 07/12](workspace-cleanup.json), [dashboard 07/12](adafruit-dashboard.json).
- Các JSON khác là bằng chứng tính năng theo từng mốc (HUD, map, kỹ năng, phép, DL và cloud); dùng đúng ngày/phạm vi được ghi.
- Log/XML/ảnh đầy đủ, APK/EXE và save cá nhân chỉ lưu ở workspace, không có trong thư mục Git này.

- Cập nhật API Unity/setup và APK/Windows 09/12: [project-update-2026-12-09.json](project-update-2026-12-09.json).
- Cloud chỉ nhận diện, bỏ vượt ải trên Adafruit 09/12: [recognition-only-2026-12-09.json](recognition-only-2026-12-09.json).
- Dọn 884 tệp và kiểm thử sau dọn 10/12: [cleanup-2026-12-10.json](cleanup-2026-12-10.json).
- Đối chiếu rubric, API HTTPS/Docker và giới hạn minh chứng 10/12: [rubric-review-2026-12-10.json](rubric-review-2026-12-10.json), [bảng rubric](../RUBRIC.md).
