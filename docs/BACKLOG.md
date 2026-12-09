# Công việc hiện hành — 10/12/2026

Trạng thái này thay thế backlog foundation cũ. Đối chiếu [bản đã chốt](CURRENT-STATE.md), [kiểm thử](TEST-PLAN.md) và bằng chứng có ngày; checklist triển khai không tự chứng minh kiểm thử thiết bị.

## Đã triển khai

- [x] Unity 6000.6.5f1 / URP 2D, 10 scene và chiến dịch bốn map.
- [x] Bốn vệ binh, sáu quái, boss cuối; đặt/nâng cấp/bán và tiến trình mở khóa.
- [x] Mỗi vệ binh tự dùng kỹ năng sau ba đòn đánh thường; ba cấp sao.
- [x] Cung thủ có cánh gió; Hỏa Tinh phát kỹ năng 1,4×; Băng Lam dùng Bão Tuyết Xoáy; Lôi Vũ dùng Lôi Vân Phân Nhánh.
- [x] Đợt quái tự xuất hiện; HUD gọn, HP thành và cờ đợt quái; thanh tướng chỉ gồm đội hình đã chọn.
- [x] Chọn đội hình ban đầu trống, chỉ hiện vệ binh đã mở; trinh sát quái và gợi ý tướng.
- [x] Menu, cốt truyện chương 01–04, hướng dẫn tương tác, sảnh xem kỹ năng với thông số 1–3 sao, kho cổ vật.
- [x] Font Lora có dấu và fallback ký hiệu; logo giữ riêng; popup thống nhất khung và nút.
- [x] Nhạc menu/bốn map, hiệu ứng và bảng cài đặt âm thanh dùng chung; trong trận có Chơi tiếp/Chơi lại/Thoát trận, Chơi lại và Thoát cần xác nhận.
- [x] CNN Quick Draw ba lớp, notebook đã chạy lần 2, model gốc/runtime và báo cáo; data NPY lưu cục bộ tại `dl/data`.
- [x] Unity gọi model thật qua backend; vẽ đúng tự thi triển/đóng bảng, lỗi giữ bảng để vẽ lại, hủy phản hồi muộn.
- [x] Thiên Thạch/Bão Gió tác động toàn bộ quái đang sống; gió hất tung và làm chậm; Kết Giới bảo vệ thành.
- [x] Backend Docker, SQLite bền vững, kiểm tra model/checksum và trạng thái 503 khi không sẵn sàng.
- [x] Render HTTPS nhận diện và gửi kết quả lên Adafruit IO; dashboard có confidence/ngưỡng 55%. Tiến trình chỉ lưu riêng trên thiết bị, đã bỏ đồng bộ/hiển thị vượt ải trên cloud.
- [x] AR cổ vật bằng sprite/animation 2D trên một thẻ ảnh rộng 20 cm; UI đã có nút Quét dưới danh sách cổ vật.
- [x] Build Windows và APK Development; APK đã cài/khởi chạy trên Samsung SM-A146P ngày 06/12.
- [x] Dọn mã không dùng và bản lưu trữ trùng; xác minh tài nguyên, model và tiến trình không đổi.
- [x] Cung cấp APK Development hiện hành qua GitHub Releases; đối chiếu checksum asset và thử tải không đăng nhập.
- [x] Dọn thêm 30 ảnh kiểm thử trùng và ba tệp cache/tạm; giữ nguyên nguồn và hai bản build, sửa bảng tra ảnh lịch sử.

## Còn cần bằng chứng hoặc cải thiện

- [x] Bổ sung `Fetch-DockerDependencies.ps1` tải wheel Linux/Python 3.10 theo lock; `Setup-Workspace.ps1 -Online` gọi bước này trước Docker (trừ `-SkipDocker`). Có kiểm tra Python 3.10 x64 cho venv.
- [ ] Kiểm thử toàn bộ quy trình setup trên một máy Windows mới hoàn toàn; kiểm tra tải wheel/build sạch trong workspace hiện tại không thay thế bước này.
- [ ] Quay và ghi log một lượt chơi Android đầy đủ: cảm ứng, nhận diện, cooldown, cloud, background/resume.
- [ ] Kiểm thử AR tracking thật, mất thẻ, camera permission và khôi phục trên thiết bị hỗ trợ ARCore.
- [ ] Đo FPS/bộ nhớ/thời gian tải, cân bằng wave và mức âm trên điện thoại.
- [ ] Kiểm tra lại cảnh báo shader URP của bản Windows bằng build/log mới; chưa ghi nhận đã sửa.
- [x] Đối chiếu dashboard trực tiếp ngày 09/12: sáu ô nhận diện, không còn mục vượt ải, giữ đường ngưỡng 55%.
- [ ] Đánh giá nét ngoài ba lớp nếu tiếp tục cải thiện khả năng từ chối; hiện giữ model ba lớp/ngưỡng 0,55 theo quyết định người dùng.
- [x] Build lại APK và Windows ngày 08/12; xác minh checksum nguồn/chữ ký/nội dung, thay bản build cũ và dọn thư mục debug phụ. Chưa cài lại APK trên điện thoại trong lượt này.
- [ ] Hoàn thiện video demo cho bảng đối chiếu [rubric](RUBRIC.md); tác giả xác nhận chỉ cần Unity 2D, không yêu cầu bổ sung gameplay/cổ vật 3D.

API HTTPS trên Render Free đã triển khai và kiểm thử model/Adafruit thật ngày 09/12; cần tiếp tục kiểm thử APK không dây trên thiết bị. Xem [HTTPS Render](HTTPS-RENDER.md). Backend local/ADB reverse vẫn là môi trường phát triển riêng. Cổ vật hiện để trưng bày, chưa có hệ thống trang bị/tăng chỉ số được chốt.

Ngày 10/12: dọn 884 tệp sinh tự động/trùng (~648 MiB); 1.681 tệp quan trọng không đổi checksum, 61 Python và kiểm tra tài nguyên đạt. APK/Windows build 09/12 được đóng gói để tải tại release `game-2026-12-10`; không coi phát hành là kiểm thử thiết bị mới.
