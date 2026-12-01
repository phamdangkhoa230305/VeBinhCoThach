# Quyết định và thông tin cần chốt

Đã giữ: gameplay thuần 2D, bốn map, bốn quân, sáu quái, ba phép, bốn cổ vật; AR trưng bày cổ vật. Giữ tạo hình đã chọn và bỏ các phương án đã loại. Một người, hai tuần, yêu cầu hoàn thiện hình thức.

## Đã chốt ngày 30/11/2026

- Nền tảng cloud là **Adafruit IO**, theo xác nhận trực tiếp của người dùng. Kết nối và kiểm thử thật hoàn thành trên Unity Windows ngày 01/12/2026; chưa thử Android.
- Model CNN ba lớp và ngưỡng 0,55 tạm giữ nguyên, chưa thêm invalid hay train lại.
- Luồng đã triển khai: Unity → backend trong Docker → Adafruit IO qua HTTPS/feeds private, có dashboard và đọc lại tiến trình. Model vẫn do backend cục bộ thực thi; chưa triển khai API HTTPS công khai.
- Ngày 01/12: người dùng yêu cầu xóa cả 10 feed cũ cùng dữ liệu. Đã xóa đúng 10 feed được kiểm kê, sau đó tạo feed riêng cho game. Không xóa dashboard/tài khoản cũ hoặc thay đổi dịch vụ trả phí.

## Thông tin còn cần xác nhận


- Giảng viên áp dụng mục “Unity 2D and 3D” thế nào cho game thuần 2D? Không tự thêm gameplay 3D.
- Mẫu điện thoại và phiên bản Android để xác minh ARCore, FPS và giao diện.
- Cách cho Android truy cập backend (dev qua USB/ADB reverse hoặc triển khai HTTPS được cấp phép), và kiểm thử cloud trên điện thoại. Khóa Adafruit hiện lưu riêng ở backend, ngoài Git.
- Kích hoạt kỹ năng riêng của quân; chỉ số, số wave và luật cổ vật/trang bị.
- Hạn nộp chính xác; lịch hiện tính ngày 1–14 từ ngày bắt đầu thực tế.

Giá trị trong UnitDefinition là dữ liệu nháp để dựng cấu trúc, chưa cân bằng hoặc xác nhận luật chơi.
