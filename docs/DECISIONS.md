# Các quyết định đang áp dụng — 10/12/2026

| Phần | Bản đã chốt |
| --- | --- |
| Sản phẩm | Game tower defense thuần 2D, Android; có bản Windows để chơi/demo |
| Chiến dịch | Bốn map, bốn vệ binh, sáu quái; boss cuối và tiến trình mở khóa |
| Vệ binh | Cung thủ Gió, Hỏa Tinh, Băng Lam, Lôi Vũ; ba cấp sao; kỹ năng sau ba đòn đánh thường |
| Animation | Nguồn `consolidated-26-10-6.4`, cộng các hiệu ứng runtime đã chọn; không khôi phục gói cũ |
| Phép người chơi | Tam giác → Thiên Thạch; zíc zắc → Bão Gió; hình tròn → Kết Giới |
| Model | CNN ba lớp, ngưỡng 0,55, không có lớp invalid; giữ model lần train 2, chưa train lại |
| Tự thi triển | Nhấc tay/ngừng vẽ 0,65 giây → nhận diện; đủ điều kiện thì cast và đóng bảng; lỗi giữ bảng để vẽ lại |
| Phạm vi phép | Thiên Thạch/Bão Gió tác động quái đang sống trên toàn map; Kết Giới neo tại thành |
| Cloud | Adafruit IO; backend giữ khóa riêng, chỉ gửi nhận diện vào private feeds/dashboard; tiến trình chỉ lưu cục bộ |
| Inference | Render Free HTTPS tại `https://ve-binh-co-thach-api.onrender.com`; model Python/TensorFlow ở server, Adafruit lưu dữ liệu; localhost 18801 vẫn dùng cho phát triển riêng |
| AR | Trưng bày sprite/animation cổ vật trên một thẻ lâu đài chung rộng 20 cm; chỉ chọn cổ vật đã sở hữu |
| UI | Font Lora và fallback ký hiệu, logo riêng; các popup/nút theo thiết kế đã duyệt |
| Dữ liệu | `dl/notebook` giữ notebook đã chạy; `dl/approved` model gốc; `backend/models` model runtime; `dl/data` NPY cục bộ |
| Git | Giữ Public theo xác nhận người dùng; không đưa khóa, save cá nhân, cache, APK và data NPY lớn lên Git |

Adafruit đã được xác minh ghi/đọc thật trên Unity Windows ngày 01/12; dashboard phân tích cập nhật ngày 07/12. Việc xóa 10 feed cũ là thao tác lịch sử đã được người dùng cho phép, không phải hướng dẫn phải lặp lại khi setup.

Thiết bị đã cài/khởi chạy APK: Samsung SM-A146P (A14 5G), ngày 06/12. Điều đó không thay thế kiểm thử gameplay, cloud hoặc AR tracking đầy đủ trên điện thoại.

Tác giả xác nhận ngày 10/12 rằng chỉ cần Unity 2D; bản xem trước cổ vật 3D đã bỏ qua và không tích hợp. Còn cần hoàn thiện minh chứng AR/Android, video demo và đo chất lượng trên thiết bị. Không tự thêm gameplay 3D, tài khoản người chơi, trang bị cổ vật hoặc dịch vụ tính phí. Xem [backlog hiện hành](BACKLOG.md) và [phạm vi xác minh](CURRENT-STATE.md).
