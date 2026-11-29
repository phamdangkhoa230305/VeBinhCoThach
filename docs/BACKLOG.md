# Backlog bắt đầu triển khai

## Foundation
- [x] Cấu trúc workspace, Git ignore và venv riêng.
- [x] Unity 6000.6.5f1, URP 2D, package manifest/lock.
- [x] Copy tài nguyên hiện hành và lưu SHA-256.
- [x] Tạo dữ liệu sprite, clip, controller và prefab hình ảnh.
- [x] Tạo scene Bootstrap/MainMenu/LevelSelect/bốn map/RelicAR.
- [x] Backend health/progress/preprocessing, tests và Docker.
- [x] Khung chia dataset theo phiên, CNN train/evaluate; không có dữ liệu giả.

## Chiến dịch hiện hành — 26/10/2026
- [x] Căn tuyến đường/bệ và chiến đấu màn Rừng.
- [x] Quái theo đường tới thành, pooling, sát thương và thưởng vàng.
- [x] Đặt/nâng cấp/bán bốn quân, đạn và kỹ năng riêng đã chọn.
- [x] Hoàn thiện bốn màn với 6/8/10/12 đợt, ba phép chủ động.
- [x] Đầm Lầy có Bọ Hung/Dơi; Pháo Đài đủ sáu loại và Xà Vương ở đợt cuối.
- [x] Thắng/thua, pause/tốc độ, chơi lại đúng màn, sang màn kế tiếp.
- [x] Mở khóa bốn tướng, bốn cổ vật và hoàn tất chiến dịch; đọc được save schema 1 cũ.
- [ ] Cân bằng và kiểm tra cảm ứng/hiệu năng trên điện thoại thật.
- [x] Build/xác minh APK bốn màn ngày 26/10; APK ngày 24/10 là bản lịch sử.

Hướng dẫn và bằng chứng: [FOUR-MAP-CAMPAIGN.md](FOUR-MAP-CAMPAIGN.md), `evidence/FourMapCampaign`.

## Tích hợp sau foundation
- [ ] Dataset thật, model huấn luyện và đánh giá độc lập.
- [ ] Unity gọi API nhận dạng/save và xử lý kết quả đến muộn.
- [ ] Cloud HTTPS và log end-to-end từ điện thoại.
- [ ] Nội dung/tracking AR, quyền camera, mất tracking và quay về game.
- [x] Nhạc menu/trận, 31 hiệu ứng, âm lượng/mute/lưu cài đặt và bảng cài đặt native trong trận.
- [ ] APK được kiểm thử trên thiết bị thật; cân bằng âm thanh/UI/hiệu năng.

Trạng thái kiểm chứng setup cụ thể xem SETUP-STATUS.md và evidence/Setup; không đánh dấu chức năng gameplay hoàn tất từ việc tạo scene.

## Runtime đã chốt — 11/11/2026
- [x] Chọn đội hình trước trận: quái/boss đúng wave, chỉ số/gợi ý, đội hình ban đầu trống.
- [x] Chỉ đặt tướng đã chọn; retry giữ đội hình, sang ải mở lại chọn đội hình.
- [x] Cánh thuần gió Cung thủ và nhịp kỹ năng Hỏa Tinh 1,4× trong Unity.
- [x] 36 Edit Mode + 40 Play Mode đạt; save thật không đổi.
- [ ] Kiểm thử APK cập nhật trên điện thoại thật.

## Âm thanh và cài đặt — 11/11/2026
- [x] Hai nhạc nền fantasy gốc và 31 hiệu ứng, phát theo sự kiện đánh/trúng/chiêu/quái/UI/thắng–thua.
- [x] Bảng cài đặt native, ba âm lượng, toggle/mute/background, nghe thử/mặc định, lưu JSON riêng.
- [x] Settings giữ pause/tốc độ, gear theo scene và không bị tạo trùng, nhạc không khởi động lại qua các menu.
- [x] 44 Edit Mode + 47 Play Mode đạt; APK âm thanh mới build/xác minh; campaign save không đổi.
- [ ] Cân chỉnh mức âm/độ trễ/gián đoạn trên điện thoại thật.

## Thiết kế đã chọn vào Unity — 11/11/2026
- [x] Đội hình trống ở trên, tướng chờ ở dưới, bỏ chọn bằng × và giữ thứ tự chọn.
- [x] Bão Tuyết Xoáy 360°, giữ hình băng đồng nhất và không chạm quái ngoài vùng.
- [x] Cánh gió Cung thủ 1,25× trong APK mới.
- [x] 96 kiểm thử đạt, APK xác minh, save thật không đổi.
- [ ] Chơi thử và kiểm tra hiệu năng/độ rõ VFX trên Android thật.

## Thanh tướng và vùng vẽ — 15/11/2026
- [x] Thanh bốn chân dung, vàng giữa, chọn tướng rồi chạm bệ đặt ngay trên cả bốn map.
- [x] Vòng ba phép cùng chiều cao thanh tướng; hình nằm trong viền; một nút Kích hoạt.
- [x] Vùng vẽ cảm ứng native, clear/close/Escape, pause và PNG thật.
- [ ] Nối model nhận diện thật và kết quả hợp lệ đến ba phép; hiện báo chưa kết nối.
