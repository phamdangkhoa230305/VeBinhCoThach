> Đây là bản audit **trước** lần tích hợp UI/animation mới. Trạng thái còn thiếu hiện hành: [CON-THIEU-SAU-CAP-NHAT.md](CON-THIEU-SAU-CAP-NHAT.md).

# Đối chiếu tiến độ Vệ Binh Cổ Thạch — 11/11/2026

Kết luận: đã có nền gameplay chiến dịch bốn màn; chưa hoàn thành sản phẩm theo toàn bộ rubric. Đã đọc project, cấu hình scene/wave, scripts, bản xem hiện hành và bằng chứng kiểm thử. Không chỉnh mã game, scene hoặc save. Phép quan sát tiến trình ban đầu bị giới hạn quyền; kiểm tra lại trong lần tích hợp sau đó xác nhận Unity đang mở. Tại thời điểm audit, MCP localhost:8080 và API localhost:18801 không phản hồi; Docker daemon không hoạt động. Vì vậy không tuyên bố đã chạy lại Unity hay chơi lại game hôm nay.

## Đối chiếu yêu cầu sản phẩm

| Yêu cầu | Trạng thái và bằng chứng |
|---|---|
| 4 map, cổng nhiều hướng, bệ/độ khó tăng | Có trong Unity: Rừng 6 đợt/1 cổng/8 bệ; Băng 8/2/10; Đầm Lầy 10/3/12; Pháo Đài 12/3/14. Tài nguyên map đối chiếu hash đạt. |
| Bốn tướng nam/nữ, Hỏa Tinh thay Pháo thủ | Bộ hiện hành Cung thủ Gió, Hỏa Tinh, Băng Lam, Lôi Vũ đã nối gameplay và prefab; định danh Cannon cũ còn dùng tương thích trong C#. Không xem riêng tên enum là art cũ đang hoạt động. |
| Đứng chờ, đánh thường, kỹ năng riêng, đạn/VFX | Bộ nguồn 52 clip/2.621 khung/147 atlas đã nhập Unity. Tướng đánh thường và dùng kỹ năng riêng; Cung thủ bắn 5 tên, Hỏa Tinh cầu lửa, Băng Lam gió băng, Lôi Vũ mây sét. |
| 6 loại quái, chuyển động/trúng đòn/chết/đóng băng | Đã có trong Unity; bộ hiện hành không có clip tấn công quái riêng. Slime xanh ngọc, Rắn đã bỏ ngọc trên thân. |
| Tăng tốc Hỏa Linh và cánh thuần gió Cung thủ mới | Chỉ HTML: Hỏa Tinh kỹ năng 1,4× (2,21 giây, ra cầu ở 1,23 giây), Cung thủ cánh wind-currents-2. Chưa đưa hai chỉnh sửa vào Unity. |
| Đặt/nâng cấp/bán, vàng, máu thành, wave, thắng thua | Có mã runtime, cấu hình bốn màn và bằng chứng Play Mode. Pause, tốc độ, chơi lại đúng màn và sang màn tiếp có. |
| Mở tướng và map theo tiến trình, quái phù hợp | Có trong Unity: thắng Rừng mở Hỏa Tinh; thắng Băng mở Băng Lam; thắng Đầm Lầy mở Lôi Vũ. Danh sách quái/wave được đọc trực tiếp khi dựng bản xem chọn tướng. |
| Chọn tướng trước trận, xem quái/gợi ý, đội hình ban đầu trống | Chỉ bản HTML thiet-ke-chon-tuong-v1; 30 kiểm tra giao diện đã lưu. Chưa có scene/state tiền trận để truyền đội hình vào BattleSession. |
| Ba phép chủ động | Có nút và gameplay Thiên Thạch/Bão Gió/Kết Giới trong Unity. Hiện Meteor/Wind tự chọn mục tiêu; chưa có cơ chế vẽ ký hiệu hoặc tự chọn vùng bằng thao tác. |
| Boss uy lực | Có Xà Vương 3.600 máu ở đợt 12, giáp 40%, thanh máu, tỷ lệ phóng lớn đồng đều và bị kết giới đẩy lùi. Chưa có hành vi nhiều pha riêng như đề xuất trong kế hoạch. |
| Cổ vật và lưu tiến trình | Có 4 phần thưởng, mở khóa theo map, gallery và save local. Chưa có AR trưng bày hoạt động hoặc hệ thống trang bị/buff được chốt. |
| Trang chủ, chọn ải, nhân vật/cổ vật/cách chơi/cài đặt | MainMenu/LevelSelect và gallery có trong Unity. Cài đặt còn placeholder; chưa có asset âm thanh. Help Unity còn nhắc Pháo thủ. Bản HTML mới cần được đồng bộ thêm. |
| Android | Có APK bốn map ~114 MB; CRC, SHA-256, ARM64 và bốn scene đúng. Chưa có bằng chứng thử trên điện thoại. Công cụ kiểm tra input hash hiện không đạt; cần đối chiếu bản ghi build hoặc build lại. |

## Đối chiếu rubric

| Mục | Đã có | Còn thiếu để kiểm chứng |
|---|---|---|
| Unity 2D và 3D /20 | Game 2D có bốn màn và gameplay | Hoàn thiện UI/âm thanh/thiết bị; phần 3D cần xác nhận theo giảng viên, không tự coi game 2D hoặc AR sprite là đạt 3D. |
| AR và deep learning /20 tổng | AR Foundation/ARCore, scene có ARSession/TrackedImageManager; công cụ collect/split/train/evaluate và API model scaffold | Nội dung cổ vật gắn tracking, xử lý quyền/mất tracking; dataset hiện 0 PNG, không có model đã train/metrics; chưa nối kết quả dự đoán vào phép. |
| Mobile /20 | APK ARM64/IL2CPP build ngày 26/10 | Kiểm chứng lại độ khớp build, cài/chạm/FPS/bộ nhớ/AR trên Android thật và video. |
| IO cloud /20 | API health/predict/progress và SQLite, test backend | Chưa deploy HTTPS/cloud, Unity chỉ có CheckHealth; chưa gọi predict/progress hoặc xử lý kết quả muộn. API unlock còn trả cannon, cần đồng bộ hoatinh trước tích hợp. |
| Docker /20 | Dockerfile, Compose, wheel offline, volume; log setup cho thấy API và lưu qua restart từng đạt | Hôm nay daemon/API không chạy; chưa có trained model trong container và demo luồng thật từ Unity/điện thoại. |
| Supporting work | Kế hoạch, mã, test log, screenshot và tài liệu | Tài liệu kế hoạch còn tên Pháo thủ cũ; cần cập nhật, bổ sung bằng chứng AR/DL/cloud/mobile và video demo cuối. Rubric trừ 20 một lần nếu thiếu supporting work; không thể tự quy đổi trạng thái thành điểm. |

## Kết quả kiểm tra lần này

- `tools/validate_assets.py`: đạt, 147 atlas/52 clip và 7 ảnh map/menu gốc.
- Backend pytest: **4 passed**, 1 cảnh báo deprecation của Starlette/httpx; test không thay cho bằng chứng model đã học.
- Unity: **30 Edit + 35 Play** là kết quả lưu ngày 26/10, không chạy lại hôm nay.
- Tất cả **780 file Unity** giống snapshot dọn animation 31/10 (không có file thêm/xóa/đổi).
- APK SHA-256 vẫn là `02e93c5050249e9cefadb7ddffb91c80c6a654dadc5a27a0e4185e85867d9298`, CRC đạt, có ARM64 và bốn map. Input verifier thất bại so với record cũ; không kết luận mã game hỏng chỉ từ việc này.
- Không có dữ liệu train PNG, model `.keras/.h5/.onnx/.tflite` hay file âm thanh trong vùng tài nguyên project.

## Thứ tự hoàn thiện

1. Nối màn chọn tướng vào Unity: danh sách quái đúng ải, đội hình ban đầu trống, chỉ nhận tướng đã chọn khi vào trận; đưa cánh gió và tốc độ Hỏa Tinh mới vào runtime.
2. Hoàn thiện settings/audio/UI và sửa hướng dẫn/tên hợp đồng API cũ. Rà target phép/boss theo phần scope thực sự được chọn.
3. Thu dữ liệu thật, train/đánh giá CNN, nối vẽ ký hiệu → API → phép và save/progress vào Unity; chuẩn hóa định danh Hỏa Tinh.
4. Dựng nội dung AR, kiểm thử thẻ/thiết bị, triển khai backend/model Docker tới cloud HTTPS và chứng minh các luồng trên điện thoại.
5. Chốt lại APK khớp nguồn, playtest toàn chiến dịch/cảm ứng/hiệu năng, cập nhật tài liệu và quay demo theo rubric.

Nguồn chính: `docs/FOUR-MAP-CAMPAIGN.md`, `docs/ANIMATION-HIEN-HANH.md`, `outputs/current-release.json`, `evidence/FourMapCampaign`, `evidence/Setup/docker-api-smoke.json`, `backend/app/main.py`, `Assets/_Project/Scripts/Integration/ApiGateway.cs`. Dữ liệu máy kiểm tra tại `evidence/ProgressAudit/2026-11-11/audit.json`.
