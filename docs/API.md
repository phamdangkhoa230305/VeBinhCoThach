# API local v0.3.1-adafruit-dashboard

Endpoint game hiện hành từ 09/12: **https://ve-binh-co-thach-api.onrender.com**. Render Free chạy model thật và chuyển kết quả tới Adafruit IO; APK HTTPS mới cần Internet, không cần USB hoặc backend trên laptop. Xem [hướng dẫn HTTPS](HTTPS-RENDER.md). Các lệnh localhost bên dưới chỉ dành cho phát triển: chạy Docker hoặc Python từ README gốc, dùng một cách tại một thời điểm để tránh trùng cổng 18801.

| Phương thức | Đường dẫn | Yêu cầu |
|---|---|---|
| GET | /health | Trạng thái API và `modelReady`; API khỏe không đồng nghĩa model đã sẵn sàng |
| GET | /ready | 503 khi chưa có model; 200 sau khi nạp đúng model |
| GET | /cloud/status | provider, configured, connected, lastSuccess, lastError, pending; không trả credential |
| POST | /predict?request_id=<UUID> | multipart field `image`: PNG tối đa 1 MiB, 4 megapixel; nét đen nền trắng/trong suốt |
| GET | /progress | Header Authorization: Bearer <64 hex characters> |
| PUT | /progress | Cùng header; JSON requestId, expectedRevision, completedLevels |

Token cài đặt là 32 byte ngẫu nhiên do client tạo/lưu, không phải mật khẩu cloud. Không log token. API lưu hash token, tách profile, từ chối thiếu/sai định dạng. Đây chưa phải hệ thống đăng nhập tài khoản hoặc đồng bộ nhiều thiết bị.

Tiến trình chỉ nhận prefix tuần tự `forest, ice, swamp, fortress`. Server suy ra quân/cổ vật đã mở từ các ải hoàn thành. Save dùng revision để từ chối ghi đè bản mới; requestId lặp cùng payload trả lại kết quả trước, lặp với payload khác trả 409. Không coi client save này là xác minh chống gian lận kết quả trận.

Khi Adafruit được cấu hình, GET /progress đọc snapshot private đúng hash profile, chỉ hợp nhất tiến trình cao hơn; cloud hỏng/mất mạng không chặn local SQLite. PUT /progress ghi SQLite và hàng đợi cloud trong cùng transaction, không hứa đã lên cloud ngay khi trả 200. Theo dõi pending/lastError tại /cloud/status. Backend dành tối thiểu 5 giây cho mỗi điểm dữ liệu: khi cấu hình profile dashboard, snapshot nhận diện kèm confidence, ngưỡng và nội dung hiển thị gửi chung **4 điểm**, dành ít nhất **20 giây** trước lượt tiếp; tiến trình của profile theo dõi gửi 2 điểm, dành ít nhất 10 giây. Khi lỗi/429, lùi 60 giây; hàng đợi còn sau restart. Các lần nhận diện được gộp theo bản mới nhất ở `vbc-recognition`, không gửi ảnh PNG. Mỗi profile có một feed `vbc-progress-<16 ký tự đầu hash>`, đồng thời kiểm tra full hash trong snapshot để tránh đọc nhầm khi prefix trùng.

Nhận dạng trả requestId, label, confidence, accepted, modelVersion và confidenceThreshold. Không có model hợp lệ thì 503. Nhãn/thứ tự hiện hành: meteor (tam giác), wind (zíc zắc), barrier (vòng tròn); không có lớp invalid. Ngưỡng đã chốt trên validation là 0,55, giữ nguyên sau test. Unity kiểm tra request ID, modelVersion, threshold, dữ liệu hữu hạn, trạng thái trận, mục tiêu và cooldown trước khi thi triển. Confidence thấp yêu cầu vẽ lại; không trừ cooldown. Nét lạ confidence cao vẫn có thể nhận nhầm: chưa có đánh giá từ chối nét ngoài ba lớp.

Compose mặc định chỉ bind 127.0.0.1 trên máy. Điện thoại không thể dùng localhost này để gọi máy phát triển. ProjectCatalog hiện đã dùng HTTPS Render, còn khóa Adafruit chỉ ở biến môi trường backend. Nền tảng đã chốt là Adafruit IO ngày 30/11/2026; kết nối thực tế đã được xác minh ngày 01/12 và HTTPS ngày 09/12. Adafruit IO dùng cho feeds/dashboard và trao đổi dữ liệu; backend/model vẫn là dịch vụ riêng.

Model nằm trong backend/models/gesture.keras và metadata.json. Image hiện hành mặc định WITH_MODEL=1 và đã có TensorFlow CPU; sau khi cung cấp model thật cần restart API để nạp. Dữ liệu SQLite nằm tại `backend/data/progress.sqlite3` trên máy, được bind mount vào `/data` trong container. Không xóa tệp/thư mục dữ liệu nếu muốn giữ tiến trình. Container chỉ chạy khi khởi động từ dự án, không đặt chính sách tự khởi động theo Docker Desktop.

Python trực tiếp và Docker dùng cùng API/model. `tools/Start-Backend.ps1 -WithModel` đọc `.env.adafruit` rồi chạy trong `.venv-ml`; `-Docker` dùng Compose với cùng cấu hình riêng. `tools/Start-Gesture-Demo.ps1` có thể dùng lại một API đã chạy, nhưng không tự nạp `.env.adafruit` khi mở tiến trình Python mới. Xem [hướng dẫn máy mới và kết nối](../README.md#chạy-nhận-diện-nét-vẽ). Docker từ clone sạch còn cần wheel Linux không nằm trên Git; `Setup-Workspace.ps1 -Online` hiện chưa tải chúng.

## Tích hợp nhận diện trong Unity — 30/11/2026

Chạy `powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1`. Script dùng .venv-ml đã có TensorFlow/FastAPI, lắng nghe duy nhất 127.0.0.1:18801. Trong Unity, Play từ MainMenu, vào bất kỳ map nào, chờ đợt quái tự xuất hiện → Kích hoạt → vẽ ký hiệu rồi nhấc tay. Tự nhận diện sau 0,65 giây ngừng vẽ, tính bằng thời gian thực dù trận đang pause. Vẽ tiếp sẽ hủy lịch/request cũ để ghép các nét của cùng ký hiệu; không có nút Nhận diện. Chỉ dùng phép khi Fighting, đúng cooldown và có mục tiêu (trừ kết giới). Thiên Thạch/Bão Gió tác động lên toàn bộ quái đang sống trên mọi tuyến tại thời điểm thi triển, mỗi quái một hiệu ứng và một lần tác dụng. Quái xuất hiện sau đó không bị tính vào lượt phép. Thiên Thạch gây 160 sát thương với xuyên giáp 30% sau 1,1 giây; Bão Gió hất tung rồi làm chậm 50% trong tổng 4 giây, boss bị hất thấp và ngắn hơn. Kết Giới vẫn bảo vệ thành với tối đa hai lượt chặn. Khi vẽ/đợi, trận tạm dừng; thành công đóng bảng và giữ lại tốc độ 1x/2x.

Vẽ tiếp/xóa nét/đóng bảng/rời ứng dụng/kết thúc trận sẽ hủy lịch tự nhận diện/request và bỏ phản hồi cũ. Lỗi kết nối/model không sẵn sàng thông báo để vẽ lại. Nét đầu tiên của lượt mới tự xóa lượt bị từ chối; không gửi lại cùng ảnh liên tục. Không tạo nhãn hay thi triển phép giả khi nhận diện thất bại. Cấu hình model và ngưỡng được giữ trong ProjectCatalog; HTTP chỉ được dùng cho loopback ở Editor/development. Release cần HTTPS tới backend; kết nối cloud Adafruit IO đã được triển khai tại backend và xác minh trên Unity Windows.

Model runtime là backend/models/gesture.keras, chuẩn hóa ba trường default cấu hình từ Keras 3.13 sang 3.12: InputLayer.optional=False và Dense.quantization_config=None ở hai lớp Dense. Các byte trọng số được giữ nguyên. Model gốc cùng toàn bộ báo cáo lần 2 ở dl/approved. Công cụ tái tạo là dl/tools/prepare_inference_model.py; metadata lưu hash nguồn/runtime và ghi rõ không retrain. Model v0.1 cũ bốn lớp không được nạp bởi backend hiện hành.

Thiếu TensorFlow, sai nhãn/shape/checksum/preprocessing/ngưỡng hoặc không có model đều giữ /ready và /predict ở 503. /health vẫn sống và modelReady=false. Không suy ra model sẵn sàng chỉ từ HTTP 200 của /health.

Để dùng Android phát triển qua USB, chạy cùng script với -Android (hoặc -Android -Serial mã_máy); script dùng adb reverse tcp:18801 tcp:18801. Đây là kết nối phát triển tới máy tính, không phải cloud và không phải inference offline trên điện thoại. APK đã cài/khởi chạy và có ADB reverse ngày 06/12; chưa có lượt log/video kiểm chứng đầy đủ nhận diện/cloud trên Android. Báo cáo 30/11 chỉ chứng minh lượt Unity khi tích hợp ban đầu. Backend/model cần đang chạy để nhận diện; gameplay/các phần khác vẫn chạy khi dịch vụ tắt và bảng vẽ báo lỗi rõ ràng.

Bằng chứng ngày 01/12/2026: Unity Windows → backend Docker → private feeds/dashboard, đã đối chiếu tiến trình ba phía và ghi/đọc cùng request ID. Lượt đó chỉ dùng API local. Từ 09/12, API HTTPS Render đã được kiểm thử với model/Adafruit thật và cấu hình trong game; chưa chơi APK không dây trên điện thoại ở lượt này. AIO Key chỉ ở `.env.adafruit` cục bộ hoặc biến môi trường Render, không nằm trong Unity/mã nguồn. Xem `docs/release-evidence/adafruit-io.json` cho lượt cũ và [HTTPS Render](HTTPS-RENDER.md) cho trạng thái mới.

Bằng chứng: evidence/DeepLearning-2026-11-30. Kết quả test Quick Draw là accuracy 98,0667%, macro F1 98,0679% trên 4.500 ảnh ba lớp; 57/4.436 dự đoán được chấp nhận là sai (1,2849%), 64 ảnh bị từ chối. Không phải kết quả nét vẽ tự do Android. Chỉ số test không dùng để chỉnh ngưỡng. Kiểm thử transport/lifecycle dùng test double được tách khỏi kiểm thử RealModel dùng HTTP tới model thật.


## Dashboard phân tích Adafruit — 08/12/2026

Dashboard tiếp tục nằm trực tiếp trên Adafruit IO, ở chế độ private. Bốn feed hiển thị bổ sung:

- `vbc-confidence`: phần trăm confidence từ cùng snapshot nhận diện, dùng cho biểu đồ và gauge.
- `vbc-confidence-threshold`: điểm ngưỡng 55% để Adafruit vẽ đường ngang trên cùng biểu đồ; chú giải là “Ngưỡng chấp nhận (%)”, không lặp lại số 55. Feed được giữ để đường native tiếp tục hiển thị.
- `vbc-recognition-display`: tên phép, quyết định chấp nhận/từ chối, confidence và thời gian GMT+7 dạng dễ đọc.
- `vbc-campaign-display`: trạng thái bốn ải của đúng profile được cấu hình bằng `ADAFRUIT_DASHBOARD_PROFILE` (hash, không phải installation token).

Giữ nguyên các feed JSON gốc để khôi phục tiến trình và đối chiếu request ID. Cập nhật nhận diện gửi chung snapshot gốc, confidence, ngưỡng và nội dung hiển thị nhận diện qua group API; chỉ xóa mục trong outbox khi xác nhận đủ các feed đã được ghi. Không thay model/ngưỡng, không gửi ảnh PNG hoặc AIO Key lên feed. Confidence và quyết định chấp nhận không chứng minh một phép đã được tung trong trận.

Chạy `tools/setup_adafruit_dashboard.py` để cập nhật bố cục và ghi profile theo dõi vào cấu hình riêng; sau đó khởi động lại backend bằng `tools/Start-Backend.ps1 -Docker`. Thêm `--seed-history` chỉ khi cần chuyển tối đa tám bản ghi nhận diện thật đã có sang các feed hiển thị, giữ thời gian gốc và bỏ qua điểm đã chuyển. Script không xóa feed/dữ liệu và dừng nếu không đủ chỗ trong giới hạn 10 feed miễn phí.

Dùng khối native `text`/`multiline_text` cho tiêu đề và ghi chú. `rich_text` được API nhận nhưng giao diện web thực tế đã hiện JSON dự phòng; không dùng lại trong bộ cài hiện hành. Biểu đồ dùng hai chuỗi confidence/ngưỡng trên nền sáng. Cấu hình feed/block được đối chiếu bằng API; khi đổi bố cục cần kiểm tra trực tiếp trên Adafruit, không suy ra trạng thái giao diện chỉ từ HTTP 200. Bằng chứng tóm tắt: [adafruit-dashboard.json](release-evidence/adafruit-dashboard.json).

Thay đổi chỉ ở backend/dashboard và launcher, không cần build lại APK để nhận dữ liệu hiển thị mới.

## Kết nối Android qua USB — môi trường local cũ, 08/12/2026

Chạy `tools/Start-Gesture-Demo.ps1 -Android` khi chuẩn bị điện thoại. Sau khi thiết bị được ghi nhớ, launcher tiếp tục giữ ADB reverse cổng 18801 bằng `tools/android_connection.py`; khi USB được cắm lại và đã cho phép gỡ lỗi, helper thử nối lại. Helper chỉ quản lý đúng thiết bị/cổng của game, không nhận AIO Key và không thay ADB server hay cổng của dự án khác. Kết nối USB không biến API localhost thành dịch vụ HTTPS công khai.
