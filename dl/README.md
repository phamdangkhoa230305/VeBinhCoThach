# Deep Learning hiện hành

Bộ đang dùng là **Quick Draw 3 lớp**: tam giác → `meteor`, zíc zắc → `wind`, hình tròn → `barrier`. Không có lớp `invalid`.

| Thư mục | Nội dung |
| --- | --- |
| `data/` | Ba tệp NPY gốc để train: triangle, zigzag, circle; dữ liệu lớn chỉ lưu cục bộ |
| `notebook/` | Notebook đã chạy lần 2, giữ log/hình/kết quả và mã policy trong cell; kèm hướng dẫn |
| `approved/` | Model gốc lần train 2 và metadata đã chốt |
| `approved/reports/` | Chỉ số, phân chia dữ liệu và báo cáo của model đã chốt |
| `tools/` | Công cụ chuẩn hóa model cho backend, giữ nguyên trọng số |

Phần nghiên cứu cũ, checkpoint và log phụ đã gom vào `archive/dl/` ở gốc dự án.

Model thực sự được API nạp nằm ở **`backend/models/gesture.keras`**, metadata đi kèm cùng thư mục. Hai bản model gốc/runtime có mục đích riêng: bản runtime đã xử lý khác biệt cấu hình Keras, giữ nguyên trọng số.

Notebook đã chạy được giữ nguyên output; chỉ mở để xem, không cần Run All. Xem `notebook/README.md` để đối chiếu nguồn và kết quả.

Chạy dịch vụ nhận diện từ `D:/CNM`:

```powershell
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1
```

Trong Unity: vào trận → Kích hoạt → vẽ rồi nhấc tay. Nhận đúng và đủ điều kiện thì tự dùng phép; lỗi hoặc không nhận diện được thì giữ bảng vẽ để thử lại. Backend cục bộ phải hoạt động; địa chỉ localhost trên PC không tự dùng được từ điện thoại.

Chỉ khi cần tạo lại model runtime sau khi đổi môi trường:

```powershell
.\.venv-ml\Scripts\python.exe dl/tools/prepare_inference_model.py --source dl/approved --destination backend/models
```

Không cần chạy lệnh này sau việc dọn thư mục. Model hiện hành và byte trọng số được giữ nguyên. Thử nghiệm mới có thể xuất vào `dl/experiments/` (Git bỏ qua), đánh giá trước khi chốt thay thế. Xem [API](../docs/API.md) và [hướng dẫn Kaggle](notebook/HUONG-DAN-QUICKDRAW-ZIGZAG.txt).
