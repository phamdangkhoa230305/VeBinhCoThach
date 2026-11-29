# Nhận dạng ký hiệu hiện hành — 30/11/2026

Bản clone Git có model gốc đã chốt tại **ml/approved/** và các báo cáo tại **ml/approved/reports/**. Có thể tái tạo bản runtime bằng `python ml/tools/prepare_inference_model.py --source ml/approved --destination backend/models`. Folder experiments đầy đủ chỉ giữ tại máy phát triển và được bỏ qua trong Git.

Model được người dùng train bằng notebook 03 trên Kaggle, ba lớp meteor/triangle, wind/zigzag, barrier/circle. Không có lớp invalid. Lần 2 đã đánh giá test; source ở ml/experiments/gesture-quickdraw-zigzag-3class-v1-20261129-170821-018971. Bản dùng để suy luận là backend/models/gesture.keras và metadata.json, đã chuẩn hóa default config cho Keras cục bộ mà giữ nguyên byte trọng số. Không dùng prototype gesture-public-v1 ở ml/models để triển khai hiện tại.

Khởi động: `powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1`, sau đó Play trong Unity và dùng nút Nhận diện trong bảng vẽ. Xem docs/API.md và evidence/DeepLearning-2026-11-30 để biết phạm vi thật/giới hạn. Dịch vụ chạy trên máy tính, chưa là cloud/offline Android. Không có thay đổi cloud theo yêu cầu chờ xác nhận của người dùng.

Tái tạo runtime: `D:/CNM/.venv-ml/Scripts/python.exe D:/CNM/ml/tools/prepare_inference_model.py --source D:/CNM/ml/experiments/gesture-quickdraw-zigzag-3class-v1-20261129-170821-018971 --destination D:/CNM/backend/models`. Phải kiểm tra parity sau khi đổi phiên bản môi trường; không chỉnh threshold theo tập test.

## Prototype trước khi người dùng tự train

Phần dưới mô tả bộ bốn lớp cũ, không phải pipeline đang được Unity/backend sử dụng. Notebook 01/02 và các lệnh cũ chỉ để đối chiếu nguồn thử nghiệm trước đây.

# Nhận dạng ký hiệu

Đã có dữ liệu công khai và mô hình thử nghiệm `gesture-public-v1`. Xem [nguồn dữ liệu, kết quả và cách huấn luyện lại](PUBLIC-DATA.md). Các lệnh bên dưới dành cho đợt thu mẫu riêng. Giữ các tệp chia nhóm hiện hành để tái lập kết quả của bộ công khai.

Nhãn theo thứ tự cố định: meteor (tam giác), wind (xoắn ốc), barrier (vòng tròn), invalid.

Đặt mẫu PNG thật theo `data/raw/<nguoi-ve>/<phien>/<nhan>/*.png`. Nét đen trên nền trắng/trong suốt. Tối thiểu ba phiên khác nhau; mỗi phiên có đủ bốn nhãn. Không chép mẫu tăng cường sang tập validation/test. Lưu manifest nguồn và chỉ báo rõ nếu toàn bộ mẫu thuộc một người.

Từ thư mục gốc:

```powershell
.\.venv-ml\Scripts\python.exe ml/tools/collect.py --writer user01 --session session01
# Thu các phiên độc lập session02, session03... với đủ bốn nhãn.
.\.venv-ml\Scripts\python.exe ml/tools/split_dataset.py
.\.venv-ml\Scripts\python.exe ml/tools/train.py --epochs 30 --version gesture-v1
.\.venv-ml\Scripts\python.exe ml/tools/evaluate.py
```

Tiền xử lý dùng chung `backend/app/preprocessing.py`; mô hình nhận 64×64×1 và trả bốn xác suất. Điều chỉnh confidence trên validation; báo cáo test độc lập.

Công cụ Tkinter thu nét chuột để khởi đầu. Khi bảng vẽ Unity trên điện thoại có sẵn, bổ sung mẫu chạm từ chính giao diện đó và ghi lại nguồn thiết bị; không suy ra độ chính xác trên điện thoại chỉ từ test nét chuột.

Sau khi đánh giá, chép `ml/models/gesture.keras` và `metadata.json` sang `backend/models/`, rồi restart API. Image CPU hiện hành đã có thư viện TensorFlow (`WITH_MODEL=1` mặc định). `/ready` chỉ trả 200 khi có model đúng hình dạng/thứ tự nhãn. Setup không tự tạo dữ liệu hoặc kết quả đánh giá.

