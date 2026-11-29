# Kiểm tra tiến độ và việc còn lại — 19/11/2026

Đã kiểm tra mã nguồn Unity, cấu hình scene, backend, model/dataset, APK, tài liệu và bằng chứng hiện hành. Đây là audit, không triển khai thêm tính năng, không thay scene hoặc save. Không chạy lại toàn bộ Unity tests hay chơi chiến dịch trong lần này. Kết quả kiểm thử Unity được ghi đúng ngày và phạm vi phía dưới.

## Đã có trong game

- Bốn map: Rừng / Băng / Đầm Lầy / Pháo Đài; 6 / 8 / 10 / 12 wave, 1 / 2 / 3 / 3 cổng, 8 / 10 / 12 / 14 bệ. Đường và bệ giữ bản đã chọn, palette dịu đã tích hợp.
- Cung thủ Gió, Hỏa Tinh, Băng Lam, Lôi Vũ; đánh thường và kỹ năng riêng, cánh thuần gió, Hỏa Tinh tăng tốc, Bão Tuyết Xoáy 360°. Sáu loại quái, di chuyển / trúng đòn / chết / đóng băng.
- Đặt, nâng cấp, bán; vàng, máu thành, wave; pause, tốc độ, thắng/thua, retry; mở ải/tướng/cổ vật và save local.
- Trang chủ, cốt truyện, cách chơi, thoát, chọn ải, lâu đài, bộ sưu tập; chọn đội hình trước trận có thông tin quái, ban đầu trống; thanh tướng trong trận và vòng ba phép.
- Ba phép có gameplay Thiên Thạch / Bão Gió / Kết Giới. Bảng vẽ cảm ứng xuất PNG có thật, nhưng chưa nhận diện hoặc kích hoạt phép từ nét vẽ.
- Năm nhạc nền do người dùng cung cấp, 31 SFX và cài đặt âm thanh lưu cục bộ.
- APK ARM64 IL2CPP hiện hành đã build và xác minh. File: `D:/CNM/builds/Android/VeBinhCoThach-current.apk`; chưa có bằng chứng thử trên Android thật.

## Đối chiếu rubric

| Mục | Hiện trạng | Việc còn phải hoàn thành |
|---|---|---|
| Unity 2D và 3D /20 | Phần game 2D có gameplay, UI, animation và audio | Chơi thử/cân bằng/đo hiệu năng trên máy thật. Xác nhận với giảng viên phần 3D có bắt buộc độc lập hay không; AR sprite không tự chứng minh phần 3D. |
| AR và DL /20 tổng | AR Foundation/ARCore và scene/library là nền; CNN thật đã train và được thử qua FastAPI TestClient | Nối nét vẽ trong Unity → API → model → phép; triển khai presenter AR cổ vật và kiểm tra camera/tracking trên điện thoại. |
| Mobile /20 | APK build thành công, có đủ scene và nhạc mới | Cài sạch/chạy cảm ứng, chơi bốn map, background/resume, save/reopen, safe area, FPS/RAM, AR và video thiết bị. |
| IO cloud /20 | Có backend health/predict/progress, SQLite, kiểm thử lưu/đọc | Chưa có bằng chứng endpoint cloud HTTPS; Unity chưa gọi predict/progress. Cần nối client, xác thực/profile, timeout, revision, request ID và xử lý kết quả muộn. |
| Docker /20 | Dockerfile/Compose, volume; có bằng chứng smoke/restart local lịch sử | Model thật chưa có trong backend/models; daemon hiện không truy cập được. Cần chạy container nạp model, kiểm chứng inference/lưu qua restart và luồng Unity thật. |
| Supporting work | Kế hoạch, tài liệu và nhiều test/screenshot/build log đã có | Cập nhật tài liệu cũ, báo cáo tích hợp, video demo gameplay + AR + DL + cloud + Docker và bộ nộp tái lập. Rubric trừ 20 điểm một lần nếu thiếu supporting work. |

## Phát hiện quan trọng cần xử lý trước

1. **DL đã có model, chưa tích hợp.** `ml/models/gesture.keras` và metadata có thật. Dataset 622 ảnh: train 480, validation 73, test 69. Báo cáo test 15/11: accuracy 64/69 = 92,75%, macro-F1 0,9242. Đây là dữ liệu công khai đã chuyển thành ảnh; chưa chứng minh độ chính xác với nét vẽ Unity/Android. Có nhầm nét invalid sang Thiên Thạch. Cần thêm một tập kiểm tra độc lập từ bảng vẽ thật, không dùng test để chỉnh threshold liên tục.
2. **Bảng vẽ chưa có consumer.** `GestureSpellPanel.DrawingCompleted` phát PNG, chưa có nơi đăng ký nhận để gọi model. `ApiGateway` chỉ có `CheckHealth`. Cần thêm gửi ảnh, trạng thái chờ/thử lại/từ chối, đối chiếu request/trận và ánh xạ nhãn sang phép; tránh cast sau đóng bảng/kết thúc trận hoặc sai trạng thái pause/cooldown.
3. **Model chưa được cài vào dịch vụ.** `backend/models` chỉ có `.gitkeep`; Compose mount thư mục này vào `/models`. API TestClient trước đó dùng model ở vị trí khác không chứng minh container hiện hành đã nạp model.
4. **Chuẩn hóa định danh trước cloud.** Backend `HEROES` trả `cannon`, bộ nhân vật được chọn là `hoatinh`. Cần hợp đồng hoặc ánh xạ tương thích; không đổi toàn bộ enum Cannon trong Unity chỉ vì tên cũ.
5. **AR chưa có nội dung runtime.** Có RelicAR, ARSession, camera và image manager/library; chưa tìm thấy script gắn/chuyển cổ vật theo tracked image hoặc xử lý mất tracking/quyền camera. Thư mục ar hiện chỉ có README; hướng dẫn marker cần đối chiếu lại đường dẫn tài nguyên thật.
6. **Dịch vụ hiện tắt.** Kiểm tra ngoài sandbox: localhost:18801/health và /ready từ chối kết nối; Docker CLI có sẵn nhưng pipe dockerDesktopLinuxEngine không tồn tại. Đây là trạng thái chạy hiện tại, không kết luận phải cài lại Docker.

## Thứ tự thực hiện tiếp

1. Cài model và metadata vào backend theo cấu hình dự án, chạy API/container local và thử dự đoán thật. Đồng bộ định danh Hỏa Tinh.
2. Nối bảng vẽ Unity với predict và ba phép; kiểm thử nét đúng/sai, timeout, request về muộn, pause và cooldown. Đánh giá nét vẽ thực tế trước khi tăng độ tự động hóa.
3. Nối lưu/tải tiến trình cloud; triển khai API/model bằng Docker tới HTTPS theo tài khoản và phạm vi được người dùng cho phép. Localhost không thay thế cloud.
4. Hoàn thiện AR cổ vật và kiểm tra trên thiết bị hỗ trợ ARCore; xử lý từ chối camera, mất thẻ, quay lại game.
5. Cài APK và chơi thử/cân bằng cả chiến dịch, đo FPS/RAM/load, âm lượng/độ trễ và các tình huống ứng dụng xuống nền. Thử thiết bị sớm, không đợi mọi tính năng xong.
6. Khóa phiên bản, chạy hồi quy, quay demo và đóng gói tài liệu/source/model/container/marker/APK khớp nhau.

Boss nhiều pha, chọn vùng phép thủ công, buff/trang bị cổ vật là các phần cần chốt phạm vi thêm; không coi chúng đã có. Hiện Thiên Thạch/Bão Gió tự lấy vùng theo mục tiêu, boss chưa có cơ chế nhiều pha riêng. Kế hoạch 14 ngày ban đầu còn tên Pháo thủ/Băng Ngục/Sét Liên Hoàn và bố cục menu cũ: cần cập nhật theo bản người dùng đã chọn, không đưa thiết kế cũ trở lại.

## Kiểm chứng và giới hạn

- Lần audit này: `validate_assets.py` đạt 52 clip, 2.621 khung, 147 atlas, 4 map và 7 ảnh gốc; backend pytest **4 passed**, một cảnh báo deprecation thư viện TestClient.
- Audio ngày 19/11: **10 Edit Mode + 8 Play Mode đạt**; đủ 5 bài phát được offline, xác nhận trong APK. Đây là subset, không cộng vào 108 test như các test mới độc lập.
- Full suite gần nhất trong bằng chứng ngày 15/11: **45 Edit Mode + 63 Play Mode đạt**. Không tuyên bố full suite đã chạy lại hôm nay.
- Không tìm thấy bằng chứng demo đầy đủ/QA thiết bị trong evidence/outputs; có một video preview gió băng, không phải video AR/DL/cloud tích hợp.
- Chưa có điểm số chấm thật hoặc tỷ lệ hoàn thành có căn cứ; không quy đổi checklist thành điểm.

Bằng chứng audit: `D:/CNM/evidence/ProgressAudit/2026-11-19`.
Nguồn: mã Integration/Gameplay, RelicAR và EditorBuildSettings; compose.yaml/backend; ml/models, ml/reports, split-info; current-release.json; evidence/BattleControls-2026-11-15, GesturePublicData-2026-11-15 và CampaignMusic-2026-11-19.
