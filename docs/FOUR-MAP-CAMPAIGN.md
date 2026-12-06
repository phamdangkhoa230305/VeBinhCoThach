# Chiến dịch bốn map — 07/12/2026

Project `Unity/VeBinhCoThach`, Unity 6000.6.5f1. Giữ bốn ảnh map và nguồn animation đã duyệt.

| Ải | Map | Cổng | Bệ | Đợt | Vàng đầu | HP thành | Tướng được mở thêm trước ải |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |
| 01 | Rừng Cổ Thạch | 1 | 8 | 6 | 240 | 20 | Cung thủ Gió |
| 02 | Thung Lũng Băng | 2 | 10 | 8 | 480 | 24 | Hỏa Tinh |
| 03 | Đầm Lầy U Ám | 3 | 12 | 10 | 600 | 26 | Băng Lam |
| 04 | Pháo Đài Hắc Ám | 3 | 14 | 12 | 720 | 30 | Lôi Vũ |

## Luồng chơi hiện hành

1. MainMenu → Bắt đầu → bản đồ chọn ải. Bấm ải đã mở để chọn đội hình.
2. Đội hình ban đầu trống; danh sách chỉ hiện vệ binh đã mở khóa. Chọn tướng ở dưới để đưa vào ô trên; × để bỏ chọn. Trinh sát hiển thị quái của ải và gợi ý phù hợp.
3. Vào trận, chọn chân dung trên thanh dưới rồi chạm bệ trống để đặt. Thanh chỉ chứa tướng trong đội hình đã chọn.
4. Chọn quân trên map để nâng cấp/bán bằng bảng gọn; quân vừa đặt tự được chọn. Ba cấp sao có dấu trên map.
5. Quái tự ra đợt theo thời gian; không có nút bắt đầu đợt hoặc đếm ngược. Tốc độ ×1/×2 ở trái; Cài đặt ở phải, có Chơi tiếp/âm thanh/Thoát trận.
6. Vệ binh tự dùng kỹ năng sau ba đòn đánh thường khi có mục tiêu. Phép người chơi mở qua Kích hoạt, nhận diện ba ký hiệu và tự thi triển khi hợp lệ.

Thiên Thạch/Bão Gió tác động toàn bộ quái đang sống trên mọi tuyến; Bão Gió hất tung/làm chậm. Kết Giới neo tại thành, chặn tối đa hai lượt; boss có xử lý riêng. Xem [API và luồng vẽ](API.md), [animation hiện hành](ANIMATION-HIEN-HANH.md).

Pháo Đài có đủ sáu loại quái và boss Xà Vương ở đợt cuối. Boss dùng tạo hình Rắn Chúa đã duyệt, không phải một bộ nhân vật mới. Tuyến đường, cổng và bệ khớp ảnh map.

## Tiến trình và phần thưởng

| Thắng ải | Phần thưởng và mở khóa |
| --- | --- |
| Rừng | Hỏa Tinh, Thung Lũng Băng, Ấn Phong Lâm |
| Băng | Băng Lam, Đầm Lầy U Ám, Lõi Hỏa Thành |
| Đầm Lầy | Lôi Vũ, Pháo Đài Hắc Ám, Tinh Hoa Băng |
| Pháo Đài | Hoàn tất chiến dịch, Tâm Lôi Cổ |

Tướng đã mở dùng được khi quay lại ải trước. Thua không cấp thưởng; retry giữ đúng map/đội hình; sang ải mở lại chọn đội hình. Kết quả chỉ cho sang ải sau khi lưu thành công. Màn cuối không chuyển sang scene không tồn tại.

Save Editor/Windows của workspace dùng `.cache/game/campaign.json`; Android dùng `Application.persistentDataPath`. Schema cũ vẫn được đọc. Adafruit đồng bộ tiến trình qua backend; không xóa save khi dọn cache.

## Nguồn và kiểm chứng

Cấu hình chiến đấu trong `Assets/_Project/ScriptableObjects/Gameplay/`, dữ liệu map trong `Assets/_Project/ScriptableObjects/Levels/` của project Unity. Không chạy lại setup foundation để chơi. Bản đồ chọn ải tràn nền; khung của bốn map chiến đấu là phần riêng, không thêm lại viền ngoài bản đồ chọn ải đã bị bỏ.

Bằng chứng có ngày: [phép toàn map](release-evidence/global-spells.json), [HUD](release-evidence/battle-hud.json), [thanh đội hình](release-evidence/selected-hero-dock.json), [khung map](release-evidence/battle-frame.json), [bản 06/12](release-evidence/current-2026-12-06.json), [kiểm tra sau dọn](release-evidence/workspace-cleanup.json).

APK/EXE ở thư mục Builds cục bộ, không có trong Git. APK cũ đã loại không được mô tả là bản dự phòng còn giữ. Kiểm tra fingerprint nguồn trước khi phân phối lại APK. Cân bằng và chất lượng cảm ứng/hiệu năng vẫn cần lượt kiểm thử Android đầy đủ.
