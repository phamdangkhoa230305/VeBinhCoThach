# Dữ liệu huấn luyện Quick, Draw!

Ba tệp NPY gốc dùng cho notebook ba lớp:

| Tệp | Ký hiệu | Phép | Số ảnh |
| --- | --- | --- | --- |
| `full_numpy_bitmap_triangle.npy` | Tam giác | Thiên Thạch (`meteor`) | 123.170 |
| `full_numpy_bitmap_zigzag.npy` | Zíc zắc | Bão Gió (`wind`) | 120.072 |
| `full_numpy_bitmap_circle.npy` | Hình tròn | Kết Giới (`barrier`) | 122.876 |

Mỗi hàng chứa 784 giá trị uint8, tương ứng ảnh 28 × 28 pixel; không cần xuất PNG trước khi train. Tổng số ảnh nguồn là 366.118; notebook đã chốt lấy 10.000 mẫu mỗi lớp trước khi chia train/validation/test.

Nguồn: Google Quick, Draw! Dataset, giấy phép CC BY 4.0. Xem [nguồn và giấy phép](../approved/SOURCES.txt). Ba tệp đã được đối chiếu SHA-256 với manifest của lần train đã chốt tại `../approved/reports/split-manifest.json`.

Để train trên Kaggle, upload ba tệp này thành Dataset rồi Add Input vào notebook. Notebook đã chạy được lưu ở `../notebook/03-train-quickdraw-zigzag.ipynb`; giữ nguyên output khi chỉ xem kết quả. Nếu chủ động train lại trên máy, đặt `DATA_ROOT = Path("D:/CNM/dl/data")` trong bản notebook dùng cho lần chạy mới.

Các tệp `.npy` được `.gitignore` bỏ qua vì dung lượng lớn; chúng vẫn nằm trên máy. Game sử dụng model trong `backend/models`, không cần đọc dữ liệu train này.
