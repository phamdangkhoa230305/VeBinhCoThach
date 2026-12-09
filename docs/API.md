# API nhận diện và Adafruit IO — 09/12/2026

Endpoint game: **https://ve-binh-co-thach-api.onrender.com**. Render Free chạy Python/TensorFlow và model thật; APK HTTPS cần Internet, không cần USB hoặc Docker trên laptop. Docker local vẫn bind `127.0.0.1:18801` để phát triển. Xem [HTTPS Render](HTTPS-RENDER.md).

Theo quyết định mới, **tiến trình vượt ải chỉ lưu trên từng thiết bị**. Backend và Adafruit không đồng bộ/khôi phục tiến trình, tướng hoặc cổ vật. Game vẫn dùng `LocalCampaignStore` để mở khóa và chơi tiếp trên chính máy đó. Đã gỡ thành phần cloud campaign khỏi 10 scene; không còn tạo installation token trong mã game mới.

| Endpoint | Hành vi |
| --- | --- |
| `GET /health` | Trạng thái API, phiên bản dịch vụ/model, nhãn và ngưỡng |
| `GET /ready` | 200 khi model thật sẵn sàng; 503 nếu thiếu/sai model |
| `POST /predict?request_id=<UUID>` | Multipart PNG `image`, tối đa 1 MiB; trả cùng request ID, nhãn, confidence, accepted, modelVersion và confidenceThreshold |
| `GET /cloud/status` | Kết nối Adafruit cho nhận diện, số snapshot chờ, `progressSyncEnabled: false` |
| `GET /progress`, `PUT /progress` | 410 Gone dành cho APK cũ; không đọc/ghi hoặc gửi tiến trình lên Adafruit |

Model runtime: `backend/models/gesture.keras`, metadata kiểm chứng checksum model và preprocessing. Ba lớp theo thứ tự `meteor`, `wind`, `barrier`, ngưỡng 0,55; không có lớp invalid. Model vắng mặt phải báo 503, không trả dự đoán giả. Bằng chứng huấn luyện ở `dl/approved`; accuracy Quick Draw 98,0667% trên 4.500 ảnh ba lớp không phải accuracy mọi nét tự do Android.

## Vẽ phép

Tam giác → Thiên Thạch; zíc zắc → Bão Gió; tròn → Kết Giới. Sau 0,65 giây ngừng vẽ, game tự gửi ảnh và request ID. Đủ confidence, cooldown và điều kiện trận thì tự tung phép/đóng bảng. Lỗi hoặc từ chối giữ bảng để vẽ lại; không tiêu hao cooldown. Vẽ tiếp/xóa nét/đóng bảng/rời ứng dụng/kết thúc trận hủy yêu cầu cũ. Khi chờ, trận tạm dừng và khôi phục đúng tốc độ sau thành công.

Render Free có thể ngủ khi không dùng. Client HTTPS chờ `/ready` tối đa 120 giây, bỏ qua HTML trang khởi động, rồi dành tối đa 30 giây cho nhận diện. Có thể đóng bảng để chơi tiếp. HTTP chỉ cho phép loopback trong Editor/development, HTTPS dùng cho điện thoại độc lập.

Thiên Thạch/Bão Gió tác động lên toàn bộ quái đang sống lúc thi triển; quái sinh sau đó không tính vào lượt phép. Thiên Thạch gây 160 sát thương, xuyên giáp 30% sau 1,1 giây. Bão Gió hất tung rồi làm chậm 50% trong tổng bốn giây; boss bị hất thấp/ngắn hơn. Kết Giới bảo vệ thành với tối đa hai lượt chặn.

## Dashboard phân tích Adafruit

Dashboard private: [Vệ Binh Cổ Thạch](https://io.adafruit.com/pdkhoa03/dashboards/ve-binh-co-thach). Chỉ còn kết quả và biểu đồ nhận diện:

- `vbc-recognition`: snapshot JSON thật có request ID, nhãn, confidence, quyết định, modelVersion, ngưỡng và thời gian.
- `vbc-confidence`: phần trăm confidence cho biểu đồ/gauge.
- `vbc-confidence-threshold`: ngưỡng 55% để vẽ đường ngang; chú giải “Ngưỡng chấp nhận (%)”.
- `vbc-recognition-display`: tên phép, quyết định, confidence và thời gian GMT+7 dễ đọc.

Không còn ô “Tiến trình chiến dịch” hoặc bộ chọn thiết bị cho tiến trình. Các feed tiến trình cũ được giữ làm lịch sử và không tiếp tục được ứng dụng hiện hành cập nhật; chưa xóa dữ liệu cũ. Snapshot nhận diện dùng chung các thiết bị, không được mô tả là nhật ký của từng máy hoặc bằng chứng một phép đã tung.

Backend chỉ nhận `ADAFRUIT_IO_USERNAME` và `ADAFRUIT_IO_KEY`; khóa ở `.env.adafruit` cục bộ hoặc biến môi trường riêng trên Render, không nằm trong Git/APK. Biến profile cũ không còn được sử dụng. Mỗi snapshot gửi tối đa bốn điểm, dành tối thiểu 5 giây/điểm; gộp giữ kết quả mới nhất và thử lại sau lỗi, không lưu đầy đủ từng lần vẽ. SQLite giữ outbox nhận diện; hàng đợi tiến trình cũ bị bỏ khi khởi động, không phục hồi từ cloud.

`tools/setup_adafruit_dashboard.py` cập nhật các khối native `text`/`multiline_text`, biểu đồ hai chuỗi và gỡ riêng widget vượt ải cũ; không xóa feed hoặc dữ liệu. `--seed-history` chỉ chuyển tối đa tám snapshot nhận diện thật đã tồn tại, giữ mốc thời gian. Không dùng `rich_text` vì giao diện trước đây từng hiện JSON dự phòng.

## Kiểm chứng

Lượt HTTPS đầu ngày 09/12 đã xác minh model thật và đọc lại đúng request ID Unity trên Adafruit: [báo cáo HTTPS](release-evidence/https-2026-12-09.json). Báo cáo này là lịch sử trước khi bỏ cloud campaign; API hiện hành là `0.4.0-recognition-only`. Kiểm thử Unity, backend hoặc build APK không tự chứng minh AR tracking/cảm ứng/hiệu năng trên thiết bị thật.
