# Đối chiếu tiêu chí chấm điểm — 10/12/2026

Tác giả xác nhận chỉ cần Unity 2D. Không bổ sung gameplay/cổ vật 3D; bản concept 3D không nằm trong game. Bảng này phân biệt triển khai với minh chứng kiểm thử, không tự chấm hoặc bảo đảm điểm của giảng viên.

| Tiêu chí | Đã có | Còn cần |
| --- | --- | --- |
| Unity 2D — 20đ | Bốn map, bốn vệ binh, sáu quái/boss; animation, đặt/nâng/bán, kỹ năng, UI và tiến trình | Demo gameplay hoàn chỉnh, đo hiệu năng thiết bị |
| AR và Deep Learning — 20đ | AR Foundation/ARCore quét thẻ; CNN ba lớp, notebook đã chạy, accuracy 98,07%/4.500 ảnh test và tích hợp model thật | Quay camera AR thật: nhận/mất/nhận lại thẻ, quyền camera và background/resume; chưa có kết quả đánh giá nét ngoài ba lớp |
| Mobile — 20đ | APK ARM64/IL2CPP đã xác minh; cài/khởi chạy bản 06/12 trên Samsung A14 | Lượt đầy đủ trên APK mới nhất, cảm ứng/vẽ phép HTTPS/cooldown/thắng-thua và AR |
| IO Cloud — 20đ | Nhận diện gửi Adafruit IO, biểu đồ confidence và ngưỡng 55%; đã có readback thật 09/12, hosted status connected khi kiểm tra 10/12 | Quay một luồng từ game trên thiết bị tới đúng request trên dashboard |
| Docker — 20đ | Dockerfile/Compose, model thật, bằng chứng build không cache; container healthy và modelReady khi kiểm tra 10/12 | Demo cách build/chạy từ hướng dẫn; setup đầy đủ trên máy mới vẫn chưa xác minh |
| Hồ sơ hỗ trợ | Kế hoạch, tài liệu, notebook, báo cáo và kiểm thử | Hoàn thiện video demo và gói nộp; rubric quy định trừ một lần 20đ nếu thiếu hồ sơ bắt buộc |

Sau dọn: 61 Python và kiểm tra tài nguyên đạt; không chạy lại Unity trong lượt này. Lượt API Unity ngày 09/12 có 81 Edit Mode và 19 Play Mode liên quan đạt, trước đó 152 Play Mode toàn bộ đạt; không cộng các lượt thành một bộ. Build 09/12 có 0 lỗi, còn 4 cảnh báo Android/1 Windows.

[Bằng chứng rubric](release-evidence/rubric-review-2026-12-10.json) · [Build/kiểm thử](release-evidence/project-update-2026-12-09.json) · [AR thiết bị](../ar/KIEM-THU-THIET-BI.txt) · [Backlog](BACKLOG.md)
