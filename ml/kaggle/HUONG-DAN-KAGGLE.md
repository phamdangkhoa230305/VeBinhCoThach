# Hướng dẫn dùng bộ Kaggle

Gói này gồm dữ liệu và hai notebook tiếng Việt. Không có model đã train hoặc kết quả cũ. Bạn tự chạy và giữ log phiên của mình.

1. Tạo Kaggle Dataset từ vebinh-gestures-raw-v1.zip. Kiểm tra danh sách file có dataset-manifest.json, images/, splits/, preprocessing.py. Có thể để Private. Không upload ZIP Starter nguyên gói thành dataset.
2. Tạo Notebook mới, chọn Import Notebook để nhập 01-xu-ly-du-lieu.ipynb. Add Input bộ raw vừa tạo. CPU đủ; chạy lần lượt các cell.
3. Notebook 01 kiểm tra hash/nhãn/nhóm, xem ảnh, tiền xử lý và xuất gestures.npz cùng processing-metadata.json. Nếu báo tìm nhiều bộ dữ liệu, chỉ thêm một bộ hoặc điền DATASET_ROOT.
4. Save Version / Save & Run All notebook 01. Chờ chạy xong để output được giữ.
5. Tạo Notebook mới, import 02-huan-luyen-cnn.ipynb. Add Input → Notebook Output → chọn đúng phiên notebook 01 đã chạy. Có thể dùng cách tải ZIP processed từ 01 rồi tạo Dataset mới để thêm vào 02. Nếu nhập ZIP vào Dataset, kiểm tra nó đã được giải nén.
6. Bật Accelerator GPU nếu tài khoản có sẵn; CPU cũng train được. Chạy 02 từng ô. Mặc định RUN_FINAL_TEST=False: train/validation và xuất model, chưa tạo test-metrics.
7. Khi chốt kiến trúc/tham số bằng validation, đặt RUN_FINAL_TEST=True và chạy lại từ đầu. Ghi đúng kết quả test; không chỉnh model dựa trên test rồi gọi lại là đánh giá độc lập.
8. Save Version / Save & Run All 02. Sau khi xong, tải ZIP kết quả trong Output và notebook .ipynb. ZIP có gesture.keras, metadata.json, environment.json, lịch sử/learning curves, validation, và test metrics/confusion matrix nếu đã bật test.
9. Giải nén kết quả vào D:/CNM/ml/experiments/gesture-user-v1. Kiểm tra tương thích TensorFlow/Keras và thử model trước khi cập nhật backend; chưa tự thay đổi game.

Nhận dạng: meteor=tam giác, wind=xoắn ốc, barrier=vòng tròn, invalid=nét khác. Thứ tự không được đổi khi tích hợp.
622 ảnh công khai: 480 train, 73 validation, 69 test; chia nhóm người, không random lại từng ảnh. Quick Draw chỉ ở train. Đọc SOURCES.md để giữ ghi công/giấy phép và mô tả chuyển đổi dữ liệu.
PNG nguồn nét đen nền trắng; đầu vào CNN đã đảo thành nét=1 nền=0 và chuẩn hóa [0,1]. Không đảo màu/chia 255 lần nữa.

Model trong bộ hướng dẫn là CNN tham khảo bạn có thể tự sửa và giải thích. Kết quả không được bảo đảm bằng số đo cũ. Cần tập kiểm tra nét chạm Android trước khi khẳng định hiệu quả trong game.

Tài liệu: https://www.kaggle.com/docs/datasets ; https://www.kaggle.com/docs/notebooks ; https://keras.io/api/callbacks/model_checkpoint/
