# API local v0.2.0-gesture-three-class

Chạy Docker hoặc Python từ README gốc; dùng một cách tại một thời điểm để tránh trùng cổng 18801.

| Phương thức | Đường dẫn | Yêu cầu |
|---|---|---|
| GET | /health | Trạng thái API và `modelReady`; API khỏe không đồng nghĩa model đã sẵn sàng |
| GET | /ready | 503 khi chưa có model; 200 sau khi nạp đúng model |
| POST | /predict?request_id=<UUID> | multipart field `image`: PNG tối đa 1 MiB, 4 megapixel; nét đen nền trắng/trong suốt |
| GET | /progress | Header Authorization: Bearer <64 hex characters> |
| PUT | /progress | Cùng header; JSON requestId, expectedRevision, completedLevels |

Token cài đặt là 32 byte ngẫu nhiên do client tạo/lưu, không phải mật khẩu cloud. Không log token. API lưu hash token, tách profile, từ chối thiếu/sai định dạng. Đây chưa phải hệ thống đăng nhập tài khoản hoặc đồng bộ nhiều thiết bị.

Tiến trình chỉ nhận prefix tuần tự `forest, ice, swamp, fortress`. Server suy ra quân/cổ vật đã mở từ các ải hoàn thành. Save dùng revision để từ chối ghi đè bản mới; requestId lặp cùng payload trả lại kết quả trước, lặp với payload khác trả 409. Không coi client save này là xác minh chống gian lận kết quả trận.

Nhận dạng trả requestId, label, confidence, accepted, modelVersion và confidenceThreshold. Không có model hợp lệ thì 503. Nhãn/thứ tự hiện hành: meteor (tam giác), wind (zíc zắc), barrier (vòng tròn); không có lớp invalid. Ngưỡng đã chốt trên validation là 0,55, giữ nguyên sau test. Unity kiểm tra request ID, modelVersion, threshold, dữ liệu hữu hạn, trạng thái trận, mục tiêu và cooldown trước khi thi triển. Confidence thấp yêu cầu vẽ lại; không trừ cooldown. Nét lạ confidence cao vẫn có thể nhận nhầm: chưa có đánh giá từ chối nét ngoài ba lớp.

Compose mặc định chỉ bind 127.0.0.1 trên máy. Điện thoại không thể dùng localhost này để gọi máy phát triển. Khi triển khai, cấu hình endpoint HTTPS thật trong ProjectCatalog; không mở public hay nhúng credential cloud vào APK ở bước setup. Provider/tài khoản chưa được chọn.

Model nằm trong backend/models/gesture.keras và metadata.json. Image hiện hành mặc định WITH_MODEL=1 và đã có TensorFlow CPU; sau khi cung cấp model thật cần restart API để nạp. Dữ liệu SQLite nằm tại `backend/data/progress.sqlite3` trên máy, được bind mount vào `/data` trong container. Không xóa tệp/thư mục dữ liệu nếu muốn giữ tiến trình. Container chỉ chạy khi khởi động từ dự án, không đặt chính sách tự khởi động theo Docker Desktop.

## Tích hợp nhận diện trong Unity — 30/11/2026

Chạy `powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1`. Script dùng .venv-ml đã có TensorFlow/FastAPI, lắng nghe duy nhất 127.0.0.1:18801. Trong Unity, Play từ MainMenu, vào bất kỳ map nào, bắt đầu đợt quái → Kích hoạt → vẽ ký hiệu → Nhận diện. Vẽ nhiều nét xong mới gửi; không tự gửi từng lần nhấc tay. Chỉ dùng phép khi Fighting, đúng cooldown và có mục tiêu (trừ kết giới). Thiên Thạch/Bão Gió dùng quy tắc chọn mục tiêu sẵn có. Khi vẽ/đợi, trận tạm dừng; thành công đóng bảng và giữ lại tốc độ 1x/2x.

Xóa nét/đóng bảng/rời ứng dụng/kết thúc trận sẽ hủy request và bỏ phản hồi cũ. Lỗi kết nối/model không sẵn sàng giữ nét cho thử lại, không tạo nhãn hay cast giả. Cấu hình model và ngưỡng được giữ trong ProjectCatalog; HTTP chỉ được dùng cho loopback ở Editor/development. Release cần HTTPS phù hợp với nền tảng cloud được chốt sau.

Model runtime là backend/models/gesture.keras, chuẩn hóa ba trường default cấu hình từ Keras 3.13 sang 3.12: InputLayer.optional=False và Dense.quantization_config=None ở hai lớp Dense. Các byte trọng số được giữ nguyên. Model gốc cùng toàn bộ báo cáo lần 2 ở ml/experiments/gesture-quickdraw-zigzag-3class-v1-20261129-170821-018971. Công cụ tái tạo là ml/tools/prepare_inference_model.py; metadata lưu hash nguồn/runtime và ghi rõ không retrain. Model v0.1 cũ bốn lớp không được nạp bởi backend hiện hành.

Thiếu TensorFlow, sai nhãn/shape/checksum/preprocessing/ngưỡng hoặc không có model đều giữ /ready và /predict ở 503. /health vẫn sống và modelReady=false. Không suy ra model sẵn sàng chỉ từ HTTP 200 của /health.

Để thử Android qua USB sau này, chạy cùng script với -Android (hoặc -Android -Serial mã_máy); script dùng adb reverse tcp:18801 tcp:18801. Đây là kết nối phát triển tới máy tính, không phải cloud và không phải inference offline trên điện thoại. Luồng Android này chưa được kiểm thử trong lần tích hợp 30/11 theo lựa chọn chỉ thử Unity của người dùng. Backend/model cần đang chạy để nhận diện; gameplay/các phần khác vẫn chạy khi dịch vụ tắt và bảng vẽ báo lỗi rõ ràng.

Cloud/Adafruit IO chưa thay đổi hay triển khai. Dockerfile/Compose được giữ; Docker Desktop không chạy trong phiên này nên không có bằng chứng container mới. Chạy trực tiếp bằng Python cục bộ là bằng chứng DL/Unity, không thay thế bằng chứng Docker/cloud.

Bằng chứng: evidence/DeepLearning-2026-11-30. Kết quả test Quick Draw là accuracy 98,0667%, macro F1 98,0679% trên 4.500 ảnh ba lớp; 57/4.436 dự đoán được chấp nhận là sai (1,2849%), 64 ảnh bị từ chối. Không phải kết quả nét vẽ tự do Android. Chỉ số test không dùng để chỉnh ngưỡng. Kiểm thử transport/lifecycle dùng test double được tách khỏi kiểm thử RealModel dùng HTTP tới model thật.
