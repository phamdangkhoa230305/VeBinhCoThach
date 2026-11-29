# Cập nhật thiết kế đã chọn vào game — 11/11/2026

Đã đưa vào Unity **bố cục chọn tướng mới**, **Bão Tuyết Xoáy 360° của Băng Lam**, và **cánh gió Cung thủ lớn hơn 25%**. **96/96 kiểm thử đạt** (45 Edit Mode, 51 Play Mode). APK `builds/Android/VeBinhCoThach-current.apk` (116.6 MB) đã build/xác minh. Chưa thử trên điện thoại thật. Tiến trình chơi giữ nguyên. Tùy chọn âm thanh hiện tại được giữ, không đặt lại mặc định. Xem [hướng dẫn và bằng chứng](APPROVED-INTEGRATION-2026-11-11.md).

---

# Âm thanh và cài đặt trước lần cập nhật thiết kế — 11/11/2026

Đã tích hợp **2 nhạc nền + 31 hiệu ứng** và cài đặt native: âm lượng tổng/nhạc/SFX, bật/tắt, mute, tắt âm khi rời app, nghe thử, mặc định và lưu cục bộ. Mở trong trận giữ đúng pause/tốc độ. **44 Edit Mode + 47 Play Mode (91 kiểm thử) đều đạt**. APK hiện hành `builds/Android/VeBinhCoThach-current.apk` (116.4 MB, ARM64/IL2CPP) đã build/xác minh; chưa thử trên điện thoại thật. Tiến trình chơi được giữ nguyên. Xem [hướng dẫn âm thanh/cài đặt](AUDIO-SETTINGS-2026-11-11.md) và `evidence/AudioSettings-2026-11-11/completion.json`.

---

# Runtime trước cập nhật âm thanh — 11/11/2026

Đã tích hợp chọn đội hình trước trận, trinh sát quái/boss, đội hình ban đầu trống và giới hạn quân được đặt. Cung thủ có cánh thuần gió; Hỏa Tinh dùng kỹ năng nhanh 1,4×. Cả **36 Edit Mode + 40 Play Mode** của mã cuối đều đạt qua MCP. APK mới `builds/Android/VeBinhCoThach-current.apk` đã build và xác minh thành công (~115 MB, ARM64/IL2CPP, đủ scene chọn tướng và bốn map). Chưa kiểm thử trên điện thoại thật. Kết quả cuối tại `evidence/RuntimeUpdate-2026-11-11/completion.json`. Xem [hướng dẫn](RUNTIME-UPDATE-2026-11-11.md).

---

# Trạng thái hiện hành — 26/10/2026

Project `D:/CNM/Unity/VeBinhCoThach`, Unity 6000.6.5f1, URP 2D, Android ARM64/IL2CPP. Unity MCP đang được sử dụng để thao tác trực tiếp Editor, không chạy batch song song.

## Gameplay

Cả bốn màn đã có chiến đấu: Rừng (6 đợt, 8 bệ, 1 cổng), Băng (8 đợt, 10 bệ, 2 cổng), Đầm Lầy (10 đợt, 12 bệ, 3 cổng), Pháo Đài (12 đợt, 14 bệ, 3 cổng). Có đặt/nâng cấp/bán, chọn mục tiêu, sát thương/giáp, pooling, thắng/thua, pause/tốc độ, chơi lại đúng map, sang ải tiếp theo và lưu cục bộ.

Đội hình hiện hành là Cung thủ Gió, Hỏa Tinh, Băng Lam, Lôi Vũ; Hỏa Tinh thay Pháo thủ. Mở thêm một tướng sau mỗi ải đầu. Quái có Slime xanh ngọc, Sói, Rùa Đá Giáp, Bọ Hung Gai, Dơi và Rắn Hắc Ám; Xà Vương xuất hiện ở đợt cuối Pháo Đài. Đủ ba phép chủ động và bốn phần thưởng cổ vật. Save cũ vẫn tương thích; kiểm thử không cấp tiến trình thắng giả vào file của người chơi.

Hướng dẫn: [FOUR-MAP-CAMPAIGN.md](FOUR-MAP-CAMPAIGN.md). Bằng chứng mới: `evidence/FourMapCampaign`; các báo cáo ở `evidence/Gameplay/ice-cannon` là lịch sử của bản cũ.

Kiểm thử cuối: **30 Edit Mode + 35 Play Mode đều đạt**. APK build thành công, không có lỗi build; có 3 cảnh báo tooling được giữ trong báo cáo.

## Animation và tài nguyên

Revision `consolidated-26-10-6.4`, 147 atlas, 65 clip runtime, 2.940 tham chiếu khung. Cung thủ đánh thường một tên gió và kỹ năng bay bắn năm tên; Hỏa Tinh tụ cầu lửa trên đầu rồi quăng cả tay; Băng Lam đóng băng; Lôi Vũ gọi mây sét. Các bộ cũ và archive đã xóa ngày 31/10 theo yêu cầu; chỉ giữ bộ tổng hợp 31/10 và tài nguyên runtime hiện hành. Xem [ANIMATION-HIEN-HANH.md](ANIMATION-HIEN-HANH.md).

## Các phần ngoài chiến dịch

- Backend/Docker và hai môi trường Python đã chuẩn bị; API local phải được khởi động. Unity mới có khung health API, chưa hoàn thiện luồng nhận dạng/cloud.
- Có công cụ thu nét vẽ/train/evaluate; chưa có dataset/model đã huấn luyện, không giả kết quả dự đoán.
- Có AR Foundation/ARCore, scene và thẻ tham chiếu; nội dung/tracking/3D và quyền camera trên thiết bị còn cần làm.
- Âm thanh/cài đặt đã được tích hợp ngày 11/11/2026; xem AUDIO-SETTINGS-2026-11-11.md. Cân bằng trên điện thoại thật vẫn cần kiểm tra.
- APK hiện hành: `builds/Android/VeBinhCoThach-four-maps-20261026.apk`, khoảng 114 MB, ARM64/IL2CPP, CRC và bốn scene đã được xác minh; chưa kiểm thử điện thoại thật. APK setup ngày 24/10 là lịch sử.

Môi trường hệ thống giữ nguyên: không đổi PATH, cài Python global, Docker storage hoặc cấu hình server MCP. Không commit/push hoặc triển khai cloud.
