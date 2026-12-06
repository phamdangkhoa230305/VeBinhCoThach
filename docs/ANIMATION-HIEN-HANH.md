# Animation hiện hành trong Unity — 26/10/2026

> 30/11/2026: Lôi Vũ đã dùng **Lôi Vân Phân Nhánh** trong Unity. Mây neo trên đầu pháp sư; một đợt sét tới mọi quái còn sống trong tầm. Tạo hình, đòn thường và atlas nguồn giữ nguyên. Xem docs/release-evidence/lightning-branch.json.

Revision: `consolidated-26-10-6.4`. Project: `D:/CNM/Unity/VeBinhCoThach`.

## Bộ đang sử dụng

| Nhân vật | Đứng chờ / đánh thường | Kỹ năng |
|---|---|---|
| Cung thủ Gió | Cầm cung thả lỏng; đánh thường 14.18 dùng một tên gió | Bay lên, co chân và giương cung, bắn 5 tên theo nhịp v7 rồi đáp xuống |
| Hỏa Tinh | Tạo hình mới, đánh thường một cầu lửa | Bản 6.4: giơ cả tay tụ cầu lửa lớn trên đầu rồi quăng; giữ tỷ lệ thân và chân |
| Băng Lam | Mặt chếch phải, bộ chờ và đánh thường đã chọn | Bão Phong Băng, áp dụng đóng băng lên quái thật trong vùng |
| Lôi Vũ | Tay phụ và đầu trượng theo bản đã chốt | Lôi Vân, bốn thời điểm sét giáng trên các mục tiêu trong tầm |

Sáu quái: Bọ Hung Gai, Sói, Rùa Đá Giáp, Dơi, Rắn Chúa Hắc Thạch, Slime xanh ngọc. Mỗi loại có di chuyển, trúng đòn, chết và lớp đóng băng cùng bảng màu. Thời lượng di chuyển gốc 16/12 giây được giữ; 32 khung đã nội suy phát ở 24 Hz không tăng tốc chu kỳ gốc.

Ba phép chủ động: Thiên Thạch, Bão Gió, Kết Giới. Kết Giới giữ vòm đứng yên quanh thành và chặn hai quái. Bốn cổ vật có chu kỳ hiển thị chậm 6 giây trong gallery.

## Vị trí dữ liệu

- `Assets/_Project/Art/SelectedAnimations`: 147 atlas mới được dùng.
- `Assets/_Project/ScriptableObjects/SelectedAnimations/Library.asset`: 65 clip runtime, gồm clip nhân vật/quái/phép/cổ vật, các phần VFX và ảnh chân dung. Các clip chia sẻ texture, không phải 65 động tác thiết kế khác nhau.
- `Assets/_Project/SourceData/selected-animations.json`: 52 clip đầu vào, 2.621 khung; sau khi thêm clip dùng chung và crop chân dung có 2.940 tham chiếu khung runtime.
- `docs/selected-animation-import-manifest.json`: hash ảnh và metadata mới.
- `outputs/tong-hop-animation-da-chot-31-10`: bộ xem hiện hành duy nhất, cùng ZIP để gửi ngoại tuyến. Các bản trước và archive cũ đã xóa theo yêu cầu ngày 31/10/2026.
- `archive/evidence/AnimationIntegration`: kiểm tra phụ thuộc, import và kết quả Unity tests thực tế.

Không còn giữ archive animation cũ. Không tạo lại các bộ cũ hoặc khôi phục chúng vào Assets. Menu Generate foundation cũ đã có chặn để tránh ghi đè dự án hiện hành. Cập nhật có chủ đích qua `Ve Binh/Animation/Import selected 26-10 and connect game`; kiểm tra qua `Ve Binh/Animation/Validate selected integration` và `Audit active dependencies`.

## Phạm vi game

Các adapter được nối vào BattleSession, đặt/nâng cấp/bán quân, đợt quái và lưu tiến trình. Cả bốn màn hiện đã có chiến đấu, dùng chung bốn prefab nhân vật và điều kiện mở khóa theo từng ải. Màn cuối có Xà Vương, dùng chính tạo hình Rắn Chúa đã duyệt với tỷ lệ phóng lớn đồng đều; không tạo lại sprite. Xem [chiến dịch hiện hành](FOUR-MAP-CAMPAIGN.md). Việc này chưa xác nhận hoàn thành AR, model DL, cloud hoặc kiểm thử điện thoại.

## Cập nhật bản xem — 09/11/2026

Trang tổng hợp: `outputs/index.html`; metadata trạng thái: `outputs/current-release.json`. Cung thủ có cánh thuần luồng gió `wind-currents-2` trong kỹ năng bay và chuỗi đánh; Hỏa Tinh / Hỏa Linh phát riêng kỹ năng ở 1,4× (2,21 giây, rời tay 1,23 giây). Đây là cập nhật **HTML preview**, chưa đổi asset/timeline trong Unity. Đứng chờ, đánh thường, quái, phép, cổ vật và bốn map giữ nguyên. Hai gói ZIP hiện hành được ghi đè từ bản xem mới, không tạo bản lưu cũ.

## Runtime mới — 11/11/2026

Đã nối cánh gió `wind-currents-2` vào prefab Cung thủ bằng `ArcherWindWings`; sprite thêm ở `Art/CombatEffects/archer-wind-wing.png`, đứng sau thân, theo độ cao clip và pause. Prefab `Selected_hoatinh` dùng `_skillPlaybackRate=1.4`: kỹ năng 2,21 giây, phát cầu 1,23 giây; các clip nguồn giữ nguyên. Scene `HeroSelect` đã nối vào cả bốn cổng chiến dịch và bước sang ải; đội hình ban đầu trống và giới hạn quân được đặt trong trận. Đã đạt 36 Edit Mode + 40 Play Mode. Xem [chi tiết bản cập nhật](../archive/docs/history/RUNTIME-UPDATE-2026-11-11.md).
