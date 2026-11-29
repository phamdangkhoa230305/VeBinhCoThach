# Chiến dịch bốn màn — 26/10/2026

Project đang sử dụng: `D:/CNM/Unity/VeBinhCoThach`, Unity 6000.6.5f1. Giữ nguyên bốn ảnh map và bộ animation `consolidated-26-10-6.4` đã duyệt.

## Nội dung từng màn

| Màn | Cổng | Bệ | Đợt | Vàng đầu | Máu thành | Đội hình khi vào lần đầu |
|---|---:|---:|---:|---:|---:|---|
| Rừng Cổ Thạch | 1 | 8 | 6 | 240 | 20 | Cung thủ Gió |
| Thung Lũng Băng | 2 | 10 | 8 | 480 | 24 | Cung thủ Gió, Hỏa Tinh |
| Đầm Lầy U Ám | 3 | 12 | 10 | 600 | 26 | Thêm Băng Lam |
| Pháo Đài Hắc Ám | 3 | 14 | 12 | 720 | 30 | Thêm Lôi Vũ, đủ bốn tướng |

Nhân vật đã mở dùng được khi chơi lại màn trước. Mỗi quân có ba cấp, đánh thường và tự dùng kỹ năng riêng. Các phép Thiên Thạch / Bão Gió / Kết Giới dùng bằng nút trong trận, hồi chiêu theo thời gian chiến đấu. Kết Giới bao quanh thành, chặn hai lượt quái và đứng yên trong thời gian hiệu lực.

Rừng và Băng giữ cấu hình đã chơi được. Đầm Lầy bổ sung Bọ Hung Gai và Dơi, trộn với Slime, Sói, Rùa Đá Giáp. Dùng Hỏa Tinh cho cụm quái/giáp, Băng Lam ở khúc cua để giữ chân, Cung thủ ở tuyến chung để bắn dơi. Pháo Đài có đủ sáu loại quái; Lôi Vũ đánh nhiều mục tiêu bằng Lôi Vân. Đợt cuối có một **Xà Vương Hắc Ám** dùng tạo hình Rắn Chúa đã duyệt, phóng lớn đồng đều 1,55 lần, 3.600 máu, 40% giáp, tốc độ 0,85 và gây 30 sát thương thành nếu lọt. Có bảng máu boss riêng ở giữa phía trên. Kết Giới tiêu hao một lượt để đẩy boss lùi 4 đơn vị và đóng băng 1,5 giây; không xóa boss như quái thường. Cần hạ boss trước khi nó lọt vào thành.

Tất cả cổng dùng đường riêng tới nút giao rồi theo đường chung vào đúng cửa thành. Không đổi vị trí cổng, bệ hoặc vẽ lại đường. Các tuyến được lấy mẫu theo chiều dài để quái đi đều qua khúc cua.

## Tiến trình và phần thưởng

1. Thắng Rừng: Hỏa Tinh, màn Băng, Ấn Phong Lâm.
2. Thắng Băng: Băng Lam, Đầm Lầy, Lõi Hỏa Thành.
3. Thắng Đầm Lầy: Lôi Vũ, Pháo Đài, Tinh Hoa Băng.
4. Thắng Pháo Đài: hoàn tất chiến dịch, Tâm Lôi Cổ; đủ bốn cổ vật.

Màn thắng chỉ hiện **Ải tiếp theo** sau khi lưu thành công. Màn cuối không chuyển sang scene không tồn tại. Chơi lại giữ đúng map; thua không được cấp phần thưởng. Có thể thử lưu lại khi lưu thất bại. Các ải đã thắng hiện **Đã chinh phục** trong chọn màn; gallery cổ vật phản ánh bốn cờ sở hữu thật.

Save schema 1 được mở rộng bằng cờ hoàn thành/cổ vật của hai màn cuối; save cũ vẫn đọc được, không xóa tiến trình. File thật của Editor ở `.cache/game/campaign.json`; Android dùng `Application.persistentDataPath`. Kiểm thử dùng store trong bộ nhớ hoặc file tạm riêng.

## Chạy thử

Mở `Assets/_Project/Scenes/MainMenu.unity`, Play, chọn **Bắt đầu**. Thắng từng màn để mở màn tiếp theo; các map vẫn khóa theo tiến trình thật. Trong trận: chọn bệ → chọn tướng → Đặt quân; chọn quân để nâng cấp/bán, chủ động bắt đầu mỗi đợt. Có tạm dừng, tốc độ ×1/×2, chơi lại và trở về chọn màn.

Cấu hình từng màn: `Assets/_Project/ScriptableObjects/Gameplay/{Forest,Ice,Swamp,Fortress}Battle.asset`. Không chạy Generate foundation. Menu kiểm tra: **Ve Binh → Gameplay → Validate four-map campaign**. Trình cài nội dung `FourMapCampaignSetup` đã chạy; không cần chạy lại khi chơi, vì chạy lại sẽ áp dụng lại thông số gốc của hai màn mới.

## Kiểm chứng và giới hạn

Kết quả thực tế ở `evidence/FourMapCampaign`: kiểm thử Edit/Play Mode, diễn biến 10/12 đợt bằng vàng khởi đầu và vàng kiếm được, nhánh thua/chơi lại, mở khóa, cổ vật và boss. Tốc độ cao trong kiểm thử chỉ rút ngắn thời gian chờ, không thêm vàng/máu hoặc giảm máu quái. Bản sao trước khi sửa nằm ở `before-implementation.zip`.

**Kết quả cuối:** 30/30 Edit Mode và 35/35 Play Mode đạt (65 kiểm thử riêng biệt). Đầm Lầy vượt đủ 10 đợt; Pháo Đài vượt đủ 12 đợt và hạ boss. Hai màn đầu cũng qua kiểm tra hồi quy thắng/thua. Hash tiến trình thật giữ nguyên.

**APK mới:** [VeBinhCoThach-four-maps-20261026.apk](../builds/Android/VeBinhCoThach-four-maps-20261026.apk), 113.627.442 byte (khoảng 114 MB), Android ARM64/IL2CPP, minimum Android 8.0 (API 26). Build thành công với 0 lỗi/3 cảnh báo tooling; đã kiểm tra CRC, SHA-256, nguồn hiện hành và đủ bốn scene chiến đấu trong APK. Bằng chứng: `android-build-final.json`, `android-verified-artifact.json`. Có thể kiểm tra lại bằng `.venv/Scripts/python.exe tools/verify_campaign_build.py`; nếu mã nguồn đổi, cần build/ghi nhận bằng chứng mới.

APK cũ ngày 24/10 vẫn được giữ để đối chiếu. AR, deep learning, cloud, âm thanh và kiểm thử thiết bị là các phần độc lập chưa được xác nhận hoàn tất trong lần này. Chưa khẳng định APK chạy tốt trên điện thoại vì chưa thử thiết bị thật.

## Cập nhật sau chiến dịch gốc — 11/11/2026

Luồng chọn ải hiện đi qua `HeroSelect`: xem quái, chọn đội hình trống ban đầu rồi vào trận chỉ với tướng đã chọn. Retry giữ đội hình; sang ải mở lại chọn đội hình. Cung thủ có cánh gió, Hỏa Tinh kỹ năng 1,4×. Kết quả mới 36 Edit + 40 Play; APK hiện hành `builds/Android/VeBinhCoThach-current.apk`. Bản APK 26/10 phía trên là bằng chứng lịch sử. Xem [hướng dẫn cập nhật](RUNTIME-UPDATE-2026-11-11.md).
