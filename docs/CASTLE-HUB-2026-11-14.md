# Cập nhật Unity — 14/11/2026

Đã tích hợp giao diện đã duyệt vào project D:/CNM/Unity/VeBinhCoThach qua MCP.

- Menu chính có Bắt đầu, Cách chơi và Cài đặt.
- Bắt đầu → bản đồ bốn ải → chọn ải đã mở → đội hình ban đầu trống → Vào trận.
- Bấm lâu đài giữa bản đồ để vào Thành Cổ Thạch, gồm Nhân vật và Cổ vật với khung vàng.
- Xem danh sách bên trái, hình động ở giữa, kỹ năng/điều kiện mở bên phải. Dùng Trở về để quay lại sảnh trước khi đổi bộ sưu tập; không có tab chuyển hoặc mũi tên.
- Tướng đã mở và cổ vật đã thu thập lấy từ tiến trình thật. Việc xem không ghi tiến trình. Cài đặt âm thanh tiếp tục dùng được trong lâu đài.
- Giữ bốn map, bốn tướng, sáu quái, animation consolidated-26-10-6.4, cánh gió lớn, Hỏa Tinh 1,4× và Bão Tuyết Xoáy 360°.

99/99 kiểm thử Unity đạt: 45 Edit Mode + 54 Play Mode. Kiểm tra tài nguyên đã đạt.

APK Android ARM64/IL2CPP: builds/Android/VeBinhCoThach-current.apk, 133,563,953 byte.
SHA256: bd669257006f170e8f86dd2522c4c172136b8284f139b3306b3c921c0b74a9a6.
Đã kiểm CRC và các scene trong APK, đối chiếu nguồn trước/sau build. Chưa thử trên điện thoại thật. Không xác nhận AR tracking, mô hình DL hay cloud là hoàn tất từ lần tích hợp giao diện này.

Mở scene Assets/_Project/Scenes/MainMenu.unity rồi Play trong Unity 6000.6.5f1. Build Settings có 10 scene, bao gồm CastleHub. Không chạy Generate để tránh dựng lại nền gameplay.

Mã giao diện: Scripts/Gameplay/CampaignMapScreen.cs, CastleHubScreen.cs, CastleUi.cs, CastleUiAssets.cs. Art trong Art/CastleHub; cấu hình ScriptableObjects/CastleUiAssets.asset. Trạng thái chọn và tiến trình là dữ liệu runtime riêng, không ghi vào cấu hình chung.

Bằng chứng kiểm thử, build và năm ảnh Unity mới nằm ở evidence/CastleHub-2026-11-14. Giao diện xem ngoại tuyến nằm trong outputs; gói ZIP thiết kế không chứa APK.
