# Map màu dịu — 15/11/2026

Đã làm dịu cả bốn map trong Unity và thư viện xem trước. Vật liệu riêng áp dụng cho nền map; nhân vật, quái, đạn và HUD giữ nguyên màu. Ảnh map trong chọn ải, chọn tướng và cốt truyện dùng cùng mức màu.

Saturation 0,68; contrast 0,90; brightness 1,06. Unity xử lý theo không gian sRGB để gần với CSS filter của bản xem. Ảnh PNG gốc không đổi; hash dữ liệu đường đi, bệ/cổng và tiến trình/cài đặt khớp trước cập nhật.

45 Edit Mode + 58 Play Mode đạt. Kiểm thử render thực tế của bốn map xác nhận độ chênh màu giảm và độ sáng được giữ. Source assets đã xác minh. Không dùng kết quả này để xác nhận hiệu năng hoặc khả năng đọc trên điện thoại thật.

APK ARM64/IL2CPP đã build/xác minh: 137,100,231 byte, SHA256 20c3da6f9149d8f9ba8e04c2e8a3db1ecb0fa894a71c313485300e7108ad5920. Build có 0 lỗi và 8 cảnh báo, chi tiết ở bằng chứng. Chưa thử trên điện thoại thật.

Shader/material: Assets/_Project/Art/MapPalette. Cấu hình riêng trên LevelDefinition; installer MapPaletteSetup chỉ đổi vật liệu nền ở bốn scene. Không chạy Generate. Bằng chứng và ảnh Unity ở evidence/MapPalette-2026-11-15; bản đối chiếu offline ở outputs/mau-map-diu/index.html.
