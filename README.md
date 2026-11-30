# Vệ Binh Cổ Thạch

Game tower defense 2D cho Android, phát triển bằng Unity **6000.6.5f1 / URP 2D**. Repository chứa project Unity, tài nguyên đang dùng, backend Python, model CNN do tác giả huấn luyện, notebook và tài liệu.

## Tính năng hiện hành

- Bốn ải: Rừng Cổ Thạch, Thung Lũng Băng, Đầm Lầy U Ám và Pháo Đài Hắc Ám.
- Bốn vệ binh: Cung thủ Gió, Hỏa Tinh, Băng Lam và Lôi Vũ; sáu loại quái và boss.
- Đặt, nâng cấp, bán quân; chiến dịch, phần thưởng, lưu tiến trình cục bộ, nhạc và cài đặt âm thanh.
- AR trưng bày bốn cổ vật bằng animation 2D trên một thẻ ảnh chung, rộng 20 cm.
- Nhận diện nét vẽ bằng CNN ba lớp: tam giác → Thiên Thạch; zíc zắc → Bão Gió; vòng tròn → Kết Giới.
- Thiên Thạch và Bão Gió tác động lên toàn bộ quái đang có trên mọi tuyến; Bão Gió hất tung rồi làm chậm. Kết Giới bảo vệ thành. Xem [bằng chứng kiểm thử phép toàn bản đồ](docs/release-evidence/global-spells.json).

![Vùng vẽ nhận diện trong Unity](docs/images/gesture-drawing.png)

## Mở project Unity

1. Clone repository rồi mở Unity Hub → Add project from disk → chọn **Unity/VeBinhCoThach**.
2. Dùng Unity **6000.6.5f1**, cài Android Build Support kèm SDK/NDK/OpenJDK nếu build APK.
3. Chờ Unity khôi phục package, mở **Assets/_Project/Scenes/MainMenu.unity** rồi bấm Play.

Các asset, scene, prefab và file .meta cần để chạy game đều được version trong repository. Không chạy Generate để mở project: lệnh đó tái tạo scene/prefab và chỉ dùng khi có chủ đích dựng lại nền.

## Chạy nhận diện nét vẽ

Inference hiện chạy bằng **backend Python cục bộ**, không phải model chạy offline trong APK. Nền tảng cloud đã chốt là **Adafruit IO** ngày 30/11/2026; chưa triển khai kết nối. Dự kiến dùng feeds/dashboard cho trao đổi dữ liệu, còn model tiếp tục chạy trong backend.

Trên workspace gốc D:/CNM đã setup:

```powershell
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1
```

Trong Unity: vào trận → bắt đầu đợt quái → Kích hoạt → vẽ rồi nhấc tay. Game tự nhận diện sau khoảng 0,65 giây ngừng vẽ; nhận đúng và đủ điều kiện sẽ tự dùng phép, đóng bảng. Confidence thấp/lỗi dịch vụ hiện thông báo, giữ bảng vẽ và không tiêu hao cooldown. Nét mới tự thay lượt bị từ chối để vẽ lại. Vẽ tiếp, xóa nét, đóng bảng, rời ứng dụng hoặc kết thúc trận sẽ hủy yêu cầu cũ. Không còn nút Nhận diện trong bảng vẽ.

Trên máy clone mới, dùng Python 3.10 với venv trong thư mục repository, cài dependency theo lock phù hợp Windows/Linux. Ví dụ Windows:

```powershell
python -m venv .venv-ml
.\.venv-ml\Scripts\python.exe -m pip install -r backend/requirements-full-windows.lock.txt
.\.venv-ml\Scripts\python.exe -m uvicorn app.main:app --app-dir backend --host 127.0.0.1 --port 18801
```

Trong workspace gốc, các script tools/Project-Environment.ps1 quản lý cache bằng biến môi trường ở mức process; không thay PATH hay Git/Python global. Các bản Python/Unity/Docker/Android SDK bên ngoài vẫn là prerequisite, không được đóng gói trong Git.

API health: http://127.0.0.1:18801/health; docs: http://127.0.0.1:18801/docs. Khi thiếu/sai model, /ready và /predict trả 503. Backend hiện hành có sẵn model tương thích nhỏ hơn 1 MB tại backend/models.

Dockerfile/Compose dùng wheelhouse offline tại dependencies/python/linux-cp310. Thư mục dependency/cache không đưa lên Git; cần khôi phục theo tools/Setup-Workspace.ps1 -Online trước khi dùng cấu hình Docker này. Không suy ra container/cloud đã chạy chỉ từ Dockerfile.

## Model và dữ liệu

- Notebook hiện hành: [03-train-quickdraw-zigzag.ipynb](ml/kaggle/03-train-quickdraw-zigzag.ipynb).
- Nguồn model Kaggle lần 2: **ml/approved/gesture.keras**, metadata và báo cáo trong **ml/approved/reports/**.
- Model runtime: **backend/models/gesture.keras**; đã xử lý ba trường default cấu hình không tương thích giữa Keras 3.13 và 3.12. Mọi byte trọng số giữ nguyên, không retrain.
- Trên 4.500 ảnh test Quick Draw: accuracy **98,07%**, macro F1 **98,07%**. Ngưỡng 0,55 được chọn trên validation; 57/4.436 dự đoán được chấp nhận trên test là sai (1,28%).
- Kết quả chỉ cho ba lớp đã biết; chưa chứng minh nhận diện nét Android hoặc từ chối mọi nét lạ. Không có lớp invalid.

Dataset không đưa vào Git. Tải ba tệp NPY [triangle](https://storage.googleapis.com/quickdraw_dataset/full/numpy_bitmap/triangle.npy), [zigzag](https://storage.googleapis.com/quickdraw_dataset/full/numpy_bitmap/zigzag.npy), [circle](https://storage.googleapis.com/quickdraw_dataset/full/numpy_bitmap/circle.npy). Nguồn: [Google Quick, Draw! Dataset](https://github.com/googlecreativelab/quickdraw-dataset), CC BY 4.0; xem [SOURCES.txt](ml/approved/SOURCES.txt). Notebook tự tìm ba tệp dưới /kaggle/input, xử lý và chia train/validation/test.

Tái tạo model runtime sau khi đổi môi trường:

```powershell
.\.venv-ml\Scripts\python.exe ml/tools/prepare_inference_model.py --source ml/approved --destination backend/models
```

## Kiểm thử và phạm vi xác minh

Bản phép toàn bản đồ ngày 30/11/2026 đã đạt **72 Unity Edit Mode + 90 Unity Play Mode**, không có test thất bại hoặc bỏ qua. APK ARM64/IL2CPP đã build và xác minh; chưa kiểm thử bản mới trên điện thoại. Xem [bằng chứng bản hiện hành](docs/release-evidence/global-spells.json).

Mốc tích hợp CNN ban đầu đạt **12 backend + 72 Unity Edit Mode + 79 Unity Play Mode**. Thay đổi tự thi triển hiện hành đã đạt **16 kiểm thử chính sách + 19 Play Mode** (14 nhận diện tự động, 5 điều khiển trận). Xem [bằng chứng tự thi triển](docs/release-evidence/auto-gesture.json). Luồng HTTP/model thật đã kích hoạt ba phép trong Unity, có kiểm tra cả bốn map; test lỗi transport/lifecycle dùng test double được ghi rõ và tách riêng. Đối chiếu 4.500 ảnh test giữa Kaggle và runtime khớp mọi nhãn/quyết định chấp nhận.

```powershell
.\.venv-ml\Scripts\python.exe -m pytest backend/tests -q -o pythonpath=backend
```

Unity: Window → General → Test Runner. Các Play Mode test GestureRecognitionGameplayTests cần dịch vụ nhận diện đang chạy. Khi Editor đang mở, dùng Unity MCP; đóng Editor trước khi chạy batch tools/Unity.ps1 trên cùng project.

APK AR trước đây đã được cài và khởi chạy trên Samsung A14 5G. **Nhận diện nét Android và AR tracking thật chưa được xác minh** trong bản tích hợp DL này. Cloud và lần chạy Docker mới chưa được xác minh. Xem [bằng chứng tóm tắt](docs/release-evidence/completion.json), [API](docs/API.md), [AR và thẻ in](ar/README.md).

## Cấu trúc và tệp giữ ngoài Git

| Đường dẫn | Nội dung |
|---|---|
| Unity/VeBinhCoThach | Assets, Packages, ProjectSettings của game |
| backend | FastAPI, model runtime, tiền xử lý, tests, Dockerfile |
| ml | Notebook, công cụ, model gốc và báo cáo lần 2 |
| ar | Thẻ quét và hướng dẫn |
| docs | Kế hoạch, kiến trúc, hướng dẫn, bằng chứng đã chọn |
| tools | Script setup, chạy, kiểm tra và build |

Unity Library/Temp/Logs/UserSettings, .utmp, venv/cache, dataset, save cá nhân/SQLite, credential, APK/build, wheelhouse, outputs và evidence đầy đủ giữ trên máy. Thư mục outputs là nguồn thiết kế/preview tùy chọn; các tài nguyên runtime đã import đầy đủ vào Assets. Một số công cụ kiểm tra nguồn thiết kế cần outputs gốc và không chạy độc lập chỉ từ clone Git.

Repository hiện được giữ Private. Tài nguyên thiết kế/âm thanh do tác giả cung cấp; không tự gán giấy phép mã nguồn mở cho toàn bộ dự án.
