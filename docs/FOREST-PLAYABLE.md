> Tài liệu lịch sử của bản gameplay trước ngày 26/10. Đội hình/chiến dịch hiện hành xem [FOUR-MAP-CAMPAIGN.md](FOUR-MAP-CAMPAIGN.md).

# Màn Rừng Cổ Thạch có thể chơi

Scene: `Assets/_Project/Scenes/ForestBattle.unity`.

## Chơi trong Unity

Mở scene ForestBattle và bấm Play, hoặc Play từ MainMenu → Bắt đầu → Rừng Cổ Thạch.

1. Chạm/click vào một bệ trên map để chọn vị trí; vòng tròn hiển thị tầm bắn.
2. Bấm **Đặt Cung thủ — 90 vàng**. Bắt đầu với 240 vàng và 20 máu thành.
3. Bấm **Bắt đầu đợt 1**. Cung thủ tự chọn quái trong tầm gần thành nhất và bắn ở nhịp thả tên của animation.
4. Hạ quái để nhận vàng. Chọn bệ có quân để nâng cấp hoặc bán. Có thể xây/nâng/bán cả khi quái đang di chuyển.
5. Hết một đợt sẽ nhận vàng thưởng; chủ động bắt đầu đợt tiếp theo.
6. Giữ thành qua 6 đợt để thắng. Quái lọt qua sẽ trừ máu; hết máu thì thua. Có nút chơi lại, chọn ải, tạm dừng và tốc độ ×1/×2.

## Nội dung hiện có

- 8 bệ, 6 đợt / 68 quái Slime xanh ngọc và Sói, dùng animation di chuyển/trúng đòn/chết đã chốt.
- Cung thủ có 3 cấp; tên rời đúng đầu cung ở frame thả tên, sát thương khi trúng địch. Đạn mang phiên bản lần spawn để không đánh nhầm một quái khác vừa tái sử dụng từ pool.
- Vàng khởi đầu 240; quân giá 90; nâng cấp 110 rồi 160; bán thu hồi 70% tổng đầu tư.
- Thắng màn Rừng lưu tiến trình cục bộ, mở Pháo thủ, ải Băng và cổ vật Ấn Phong Lâm. Menu nhân vật/cổ vật và chọn ải phản ánh trạng thái khóa.
- Màn Băng đã có gameplay và Pháo thủ đã dùng được sau khi mở khóa. Xem `ICE-CANNON-PLAYABLE.md`. Hai map còn lại, gameplay Băng Lam/Lôi Vũ và ba phép chủ động chưa triển khai. Chỉ số hiện là bản cân bằng đầu để chơi thử.

## Đánh thường Cung thủ — một tên gió

Đánh thường dùng **cùng hiệu ứng tên gió đã chốt cho Liên Xạ**, mỗi đòn bắn **1 tên**. Liên Xạ vẫn bắn **3 tên** theo các nhịp riêng. Cả hai dùng sprite `archer_vfx`: 4 frame bay và 4 frame va chạm; chiều rộng hiển thị tăng từ 0,95 của bản skill trước lên 1,2 đơn vị để dễ nhìn trong trận.

Tên thường giữ nguyên sát thương theo cấp, tầm, nhịp buông cung, tốc độ bay, cách chọn mục tiêu và kiểm tra phiên bản spawn. Phân loại đòn thường/kỹ năng được lưu riêng với hiệu ứng; dùng chung hình không làm đánh thường thành loạt 3 tên hay cộng thêm sát thương theo frame. Hiệu ứng tên vẽ bằng đường nét từng thử đã được bỏ khỏi gameplay.

## Liên Xạ Truy Phong — kỹ năng Cung thủ đã nối gameplay

- Tự dùng khi hết hồi chiêu và có mục tiêu hợp lệ, sau khi hoàn tất đòn thường hiện tại. Không có nút bấm kỹ năng riêng của Cung thủ.
- Loạt gồm **3 tên gió**; mỗi tên gây **100% sát thương đòn thường của cấp tại lúc bắt đầu loạt**, một lần khi chạm địch. Cấp 1: 18 × 3; cấp 2: 29 × 3; cấp 3: 46 × 3 nếu cả ba trúng.
- Lần đầu chờ **4 giây giao chiến** sau khi đặt quân. Sau khi kết thúc loạt: **12 giây giao chiến** để hồi lại. Không hồi trong pha chuẩn bị, khi tạm dừng hoặc sau kết thúc trận; sẵn sàng vẫn được giữ nếu chưa có mục tiêu.
- Animation kỹ năng giữ đủ **12 frame / 2,4 giây**, thả tên ở giây **1,0 / 1,6 / 1,8** theo pose đã chốt. Đạn dùng VFX 8 frame: 4 frame bay và 4 frame va chạm.
- Tên xuất phát ở đầu cung theo từng pose, đối xứng khi quay trái. Khi mục tiêu chết/ra khỏi tầm, phát tiếp theo chọn lại quái hợp lệ. Phiên bản spawn bảo vệ đạn cũ khỏi gây sát thương nhầm vào object được pool tái dùng.
- Đánh thường không chồng trong lúc dùng kỹ năng. Nâng cấp giữa loạt áp dụng vào hành động kế tiếp; không thay sát thương/nhịp bắn giữa chừng.
- Chọn quân để xem trạng thái **Đang thi triển / Hồi …s / Sẵn sàng** và thanh tiến độ. Tốc độ ×2 áp dụng cả kỹ năng, đạn và hồi chiêu.
- Kết thúc đợt hủy phần loạt chưa bắn, không hoàn hồi chiêu; không có tên cũ lọt sang đợt sau. Bán quân không để lại lịch bắn tiếp.
- Đây là thông số cân bằng đầu để chơi thử, không phải chỉ số cuối. Chỉnh trong `ForestBattle.asset → Archer Skill`; không sửa PNG hoặc clip nguồn.

## Dữ liệu và kiến trúc

Dữ liệu chiến đấu: `Assets/_Project/ScriptableObjects/Gameplay/ForestBattle.asset`. Thay chỉ số/tần suất tại Inspector; trạng thái từng quái, quân, vàng và wave nằm trên instance runtime, không ghi ngược vào ScriptableObject.

Visual prefab gốc được giữ nguyên; 7 prefab gameplay gồm ArcherTower, Enemy_slime, Enemy_wolf, ArrowProjectile, CannonTower, CannonballProjectile và Enemy_tortoise. Quái và đạn dùng pool; waypoint được nội suy theo độ dài để tốc độ đều qua đường cong. HUD hỗ trợ chuột/chạm qua EventSystem và safe area, camera giữ đủ map trên màn hình ngang.

Tiến trình trong Editor nằm ở `.cache/game/campaign.json` trong workspace. Android dùng vùng dữ liệu riêng của ứng dụng. Có file backup và ghi thay thế; khi ghi lỗi, màn thắng báo chưa lưu và có nút Lưu lại. Đây là lưu cục bộ, chưa phải đồng bộ cloud.

## Kiểm thử và bằng chứng

Kết quả hiện hành: 13 Edit Mode + 23 Play Mode đạt, nằm trong `evidence/Gameplay/archer-normal-vfx/editmode.json` và `playmode.json`. Đánh thường dùng 1 tên gió cùng VFX với Liên Xạ 3 tên; kiểm tra riêng số phát và sát thương mỗi tên. Bản trước khi thêm màn Băng có 10 Edit Mode + 13 Play Mode đạt. Kiểm tra bao gồm thao tác click bệ thật, vàng/giá nâng/bán, pause/speed, thưởng vàng một lần, đạn không đánh nhầm quái được tái dùng, thắng 6 đợt bằng vàng kiếm được và thất bại khi không phòng thủ.

Kiểm tra kỹ năng dùng đạn thật để xác minh 3 lần sát thương, trở lại đánh thường, tự dùng lại sau đầy đủ hồi chiêu, pause giữ pose/nhịp bắn, đổi mục tiêu và phiên bản spawn, nâng cấp không đổi sát thương giữa loạt, bán quân, cooldown độc lập và không ghi runtime state vào cấu hình. Kiểm thử không ghi tiến trình chiến thắng vào save người chơi.

Bằng chứng kỹ năng Cung thủ ở bản trước: `evidence/Gameplay/archer-skill/editmode.json`, `playmode.json`, `live-skill.png` và `delivery.json`. Thông tin APK hiện hành nằm trong `evidence/Setup/android-verified-artifact.json`. Chưa thử trên điện thoại thật.

Công cụ `ForestBattleBuilder.Install` chỉ cài lần đầu và chặn ghi đè cấu hình đã có; không chạy Generate để cập nhật gameplay. Bản sao scene trước khi cài nằm trong `evidence/Gameplay/forest-before-install`.

## Dáng tung Liên Xạ — cập nhật 24/10

Cung thủ lấy đà, nghiêng thân khi ngắm và giật nhẹ sau từng lần nhả tên. Khi tung chiêu, lớp hiển thị tăng dần tối đa 22% rồi thu về trong 0,48 giây cuối. Chân neo tại bệ; vị trí/tầm bắn của logic không đổi. Dùng 12 hình Liên Xạ đã chốt, không thay PNG gốc. Đánh thường vẫn dùng kích thước cũ và 1 tên gió; Liên Xạ vẫn 3 tên tại 1,0 / 1,6 / 1,8 giây.

Điểm phát tên được biến đổi theo lớp hiển thị, bao gồm hướng nhìn, nghiêng và phóng lớn. Tạm dừng giữ nguyên dáng; hết chiêu hoặc ngắt sang chuẩn bị sẽ khôi phục kích thước ngay. Bằng chứng riêng ở `evidence/Gameplay/archer-skill-pose/`.
