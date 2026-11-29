# Dữ liệu công khai cho ký hiệu phép

Bộ `public-gesture-v1` có 622 ảnh PNG nét đen nền trắng. Mỗi ảnh được tạo từ một bản ghi do người thật thực hiện. Các ảnh có 125 tam giác (`meteor`), 112 xoắn ốc (`wind`), 126 vòng tròn (`barrier`) và 259 nét không hợp lệ (`invalid`). Mẫu chưa bao gồm nét vẽ từ bản Android của game.

| Nguồn | Mẫu sử dụng | Giấy phép và cách chuyển đổi |
|---|---:|---|
| [Complex Upper-Limb Movements, Miranda và cộng sự, PhysioNet](https://doi.org/10.13026/C24T0M) | 219 | [ODC-BY 1.0](https://opendatacommons.org/licenses/by/1-0/). Chiếu quỹ đạo XY, loại đoạn nhấc tay rõ ràng ở bản ghi phẳng, kết xuất PNG. |
| [3cent-dataset, Davide Spano và nhóm nghiên cứu](https://github.com/davidespano/3cent-dataset) | 125 | MIT. Chiếu quỹ đạo tay trong không gian xuống mặt phẳng XY và kết xuất PNG. Bản giấy phép nằm trong `data/3cent-LICENSE.txt`. |
| [Quick, Draw! Dataset, Google, Inc.](https://github.com/googlecreativelab/quickdraw-dataset) | 278 | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Vẽ lại tọa độ gốc. Với nhãn `wind`, tách một nét xoắn ốc độc lập từ nhóm `snail`, lọc theo độ cuộn và xem ảnh trước khi dùng. |

`data/public-source-manifest.json` ghi URL, SHA256, ID bản gốc, quy tắc chuyển đổi và 10 nét xoắn ốc bị loại sau khi xem ảnh. Chỉ mẫu giữ lại được chép vào `data/raw`. `data/splits/split-info.json` ghi 480 mẫu train, 73 validation và 69 test. Hai nguồn quỹ đạo được chia theo người tham gia. Toàn bộ Quick, Draw! nằm ở train vì không có ID người vẽ để xác nhận tính độc lập.

Mô hình `models/gesture.keras` dùng CNN nhận ảnh xám 64 × 64. Chọn kiến trúc và ngưỡng trên validation. Tập test có 5 người giữ riêng, trong đó 2 từ PhysioNet và 3 từ 3cent. Tập test đạt 64/69 đúng nhãn (92,75%), macro F1 0,924. Trong kiểm tra qua FastAPI, 30/32 mẫu phép được chấp nhận đúng. 2/37 nét sai và 1/32 mẫu phép bị chấp nhận thành phép sai. Ảnh trống nhận 422. Chi tiết dự đoán thực trong `evidence/GesturePublicData-2026-11-15/model-api-test.json`.

Đây là mốc thử nghiệm trên dữ liệu công khai. Cần đánh giá thêm bằng nét ngón tay vẽ trong Android và xác minh luồng xác nhận trước khi bật tung phép. Game Unity chưa nối API. Model nằm trong `ml/models` và chỉ được nạp bằng cấu hình riêng trong bài kiểm tra API, chưa đưa vào `backend/models`.

## Huấn luyện lại

Giữ nguyên các tệp trong `data/splits` để tái lập phép đo. Từ `D:/CNM`, chạy:

```powershell
.\.venv-ml\Scripts\python.exe ml/tools/train_public_gestures.py --output .cache/public-gesture-data/retrain
```

Mã nhập lại bộ dữ liệu nằm trong `ml/tools/import_public_gestures.py`. Chạy với `--cache` trỏ tới các tệp trong manifest và `--output` là thư mục mới để xem ảnh. Sau khi kiểm tra dải ảnh, chạy lại với `--split-only` và `--exclude-spiral` cho từng số cần loại. Bộ hiện hành đã loại các số `6, 9, 19, 46, 49, 52, 58, 61, 66, 72` trên bảng xem trước. Các tệp split dùng đường dẫn từ thư mục gốc `D:/CNM`.
