# Vệ Binh Cổ Thạch

Game tower defense 2D cho Android, phát triển bằng Unity **6000.6.5f1 / URP 2D**. Repository chứa project Unity, tài nguyên đang dùng, backend Python, model CNN do tác giả huấn luyện, notebook và tài liệu.

## Cập nhật ngày 07/12/2026

Đã kết nối dashboard phân tích ngay trên Adafruit IO; xem [bằng chứng dashboard](docs/release-evidence/adafruit-dashboard.json). Đợt dọn workspace đã gỡ script Editor không dùng, import thừa, tệp tạm sau build và các bản lưu trữ trùng không được tham chiếu. Mã/tài nguyên runtime, model và tiến trình được giữ nguyên.

Kiểm tra sau dọn mã đạt **35 bài Python và 78 Unity Edit Mode**; kiểm tra tài nguyên đạt với 4 map và 52 clip animation. Đợt dọn lưu trữ sau đó đối chiếu 2.110 tệp quan trọng không thay đổi. Xem [phạm vi và bằng chứng dọn workspace](docs/release-evidence/workspace-cleanup.json). Đây không phải một lượt build APK hoặc kiểm thử thiết bị mới; nguồn Unity đã thay đổi do bỏ script Editor, cần build lại trước khi phân phối APK khớp chính xác nguồn hiện tại.

Dữ liệu train gốc hiện nằm tại `dl/data` trên workspace: ba tệp NPY, 366.118 ảnh, đã khớp checksum lần train đã chốt. Git lưu [hướng dẫn dữ liệu](dl/data/README.md), notebook đã chạy, model và báo cáo; dữ liệu NPY lớn vẫn được bỏ qua theo `.gitignore`.

## Tính năng hiện hành

- Bốn ải: Rừng Cổ Thạch, Thung Lũng Băng, Đầm Lầy U Ám và Pháo Đài Hắc Ám.
- Bản đồ chọn ải tràn nền, số/tên ải căn giữa, chữ sáng có viền tối; bốn ô ải và nhãn thành dùng nền trong với viền vàng riêng. Bấm trực tiếp ải đã mở để chọn đội hình. Nút mũi tên trở về và cài đặt dùng chung mẫu khung nhỏ ở cả bản đồ và lâu đài; font Lora có dấu tiếng Việt, kèm font fallback cho ký hiệu.
- Bốn vệ binh: Cung thủ Gió, Hỏa Tinh, Băng Lam và Lôi Vũ; sáu loại quái và boss.
- Lôi Vũ dùng Lôi Vân Phân Nhánh: mây trên đầu pháp sư, một đợt sét tới mọi quái trong tầm, mỗi mục tiêu trúng một lần.
- Đặt, nâng cấp, bán quân; chiến dịch, phần thưởng, lưu tiến trình cục bộ, nhạc và cài đặt âm thanh.
- Thanh đặt quân chỉ hiện các tướng trong đội hình đã chọn và đã mở khóa; tự thu gọn, căn giữa cùng vòng phép. Thiếu vàng hoặc pause chỉ khóa thao tác, giữ nguyên bố cục.
- HUD trong trận: tên ải ở giữa, cờ đợt quái bên trái và huy hiệu HP thành bên phải; tốc độ bên trái, cài đặt bên phải. Quái tự ra đợt, không có nút bắt đầu hoặc đồng hồ đếm ngược.
- Cài đặt ở mọi màn dùng chung âm lượng tổng, nhạc nền, hiệu ứng và tùy chọn bật/tắt; trong trận thêm Chơi tiếp và Thoát trận có xác nhận, lưu âm lượng và khôi phục đúng tốc độ trước khi mở bảng.
- Cả bốn map có khung xanh viền vàng thay phần nền đen; ×1/×2 và Cài đặt sát hai góc trên. Font giao diện Lora kèm fallback ký hiệu, tiêu đề chuẩn hóa NFC và chừa đủ chiều cao cho dấu tiếng Việt.
- AR trưng bày bốn cổ vật bằng animation 2D trên một thẻ ảnh chung, rộng 20 cm.
- Nhận diện nét vẽ bằng CNN ba lớp: tam giác → Thiên Thạch; zíc zắc → Bão Gió; vòng tròn → Kết Giới.
- Thiên Thạch và Bão Gió tác động lên toàn bộ quái đang có trên mọi tuyến; Bão Gió hất tung rồi làm chậm. Kết Giới bảo vệ thành. Xem [bằng chứng kiểm thử phép toàn bản đồ](docs/release-evidence/global-spells.json).

![Vùng vẽ nhận diện trong Unity](docs/images/gesture-drawing.png)

## Chơi trên laptop Windows

Bấm đúp `Choi-Game.lnk` ở gốc workspace để mở game và dịch vụ vẽ phép. File game nằm tại `Unity/VeBinhCoThach/Builds/Windows/VeBinhCoThach.exe`. Xem [hướng dẫn Windows](docs/CHOI-TREN-WINDOWS.md).

## Mở project Unity

1. Clone repository rồi mở Unity Hub → Add project from disk → chọn **Unity/VeBinhCoThach**.
2. Dùng Unity **6000.6.5f1**, cài Android Build Support kèm SDK/NDK/OpenJDK nếu build APK.
3. Chờ Unity khôi phục package, mở **Assets/_Project/Scenes/MainMenu.unity** rồi bấm Play.

Nút Play trong Editor luôn chạy qua `Bootstrap` rồi vào **menu chính**, dù đang mở màn chọn ải hoặc một map khác. Khi dừng Play, Unity trả lại scene đang chỉnh sửa. Unity Test Runner vẫn dùng scene kiểm thử riêng.

Các asset, scene, prefab và file .meta cần để chạy game đều được version trong repository. Không chạy Generate để mở project: lệnh đó tái tạo scene/prefab và chỉ dùng khi có chủ đích dựng lại nền.

## Chạy nhận diện nét vẽ

Inference hiện chạy bằng **backend Python cục bộ**, không phải model chạy offline trong APK. **Adafruit IO đã kết nối ngày 01/12/2026** để lưu/đọc tiến trình và theo dõi kết quả nhận diện; model tiếp tục chạy trong backend Docker. Adafruit IO không chạy model hoặc thay thế máy chủ API.

Trên workspace gốc D:/CNM đã setup:

```powershell
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1
```

Trong Unity: vào trận → chờ quái tự xuất hiện → Kích hoạt → vẽ rồi nhấc tay. Game tự nhận diện sau khoảng 0,65 giây ngừng vẽ; nhận đúng và đủ điều kiện sẽ tự dùng phép, đóng bảng. Confidence thấp/lỗi dịch vụ hiện thông báo, giữ bảng vẽ và không tiêu hao cooldown. Nét mới tự thay lượt bị từ chối để vẽ lại. Vẽ tiếp, xóa nét, đóng bảng, rời ứng dụng hoặc kết thúc trận sẽ hủy yêu cầu cũ. Không còn nút Nhận diện trong bảng vẽ.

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

- Notebook đã chạy lần 2: [03-train-quickdraw-zigzag.ipynb](dl/notebook/03-train-quickdraw-zigzag.ipynb).
- Nguồn model Kaggle lần 2: **dl/approved/gesture.keras**, metadata và báo cáo trong **dl/approved/reports/**.
- Model runtime: **backend/models/gesture.keras**; đã xử lý ba trường default cấu hình không tương thích giữa Keras 3.13 và 3.12. Mọi byte trọng số giữ nguyên, không retrain.
- Trên 4.500 ảnh test Quick Draw: accuracy **98,07%**, macro F1 **98,07%**. Ngưỡng 0,55 được chọn trên validation; 57/4.436 dự đoán được chấp nhận trên test là sai (1,28%).
- Kết quả chỉ cho ba lớp đã biết; chưa chứng minh nhận diện nét Android hoặc từ chối mọi nét lạ. Không có lớp invalid.

Dataset không đưa vào Git. Tải ba tệp NPY [triangle](https://storage.googleapis.com/quickdraw_dataset/full/numpy_bitmap/triangle.npy), [zigzag](https://storage.googleapis.com/quickdraw_dataset/full/numpy_bitmap/zigzag.npy), [circle](https://storage.googleapis.com/quickdraw_dataset/full/numpy_bitmap/circle.npy). Nguồn: [Google Quick, Draw! Dataset](https://github.com/googlecreativelab/quickdraw-dataset), CC BY 4.0; xem [SOURCES.txt](dl/approved/SOURCES.txt). Notebook tự tìm ba tệp dưới /kaggle/input, xử lý và chia train/validation/test.

Tái tạo model runtime sau khi đổi môi trường:

```powershell
.\.venv-ml\Scripts\python.exe dl/tools/prepare_inference_model.py --source dl/approved --destination backend/models
```

## Đồng bộ Adafruit IO

Luồng hiện hành: Unity → API trong Docker → Adafruit IO HTTPS. Mỗi lần khởi chạy và mỗi 30 giây, Unity hợp nhất tiến trình theo hướng giữ số ải hoàn thành cao hơn. Local save vẫn hoạt động khi mất mạng. Backend giữ hàng đợi SQLite, dành tối thiểu 5 giây cho mỗi điểm dữ liệu, kể cả các điểm gửi chung thành nhóm, thử lại sau 60 giây khi lỗi; các kết quả nhận diện liên tiếp được gộp giữ bản mới nhất, không phải nhật ký đầy đủ mọi phép.

Trên workspace D:/CNM, nhập khóa tại chỗ bằng PowerShell, không đưa khóa vào Unity hoặc Git:

```powershell
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Setup-Adafruit.ps1
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Backend.ps1 -Docker
D:/CNM/.venv/Scripts/python.exe D:/CNM/tools/check_adafruit.py
```

`D:/CNM/.env.adafruit` chứa cấu hình riêng và được Git bỏ qua; `.env.adafruit.example` chỉ có mẫu trống. `/cloud/status` phân biệt chưa cấu hình, lỗi kết nối, lần đồng bộ thành công và số mục còn chờ. Một feed riêng cho mỗi mã cài đặt (`vbc-progress-…`), một feed chung `vbc-recognition`; tất cả private. Chỉ gửi tiến trình, nhãn/confidence/modelVersion và request ID; không gửi ảnh nét vẽ, AIO Key hoặc token cài đặt lên feeds.

Dashboard riêng của game: https://io.adafruit.com/pdkhoa03/dashboards/ve-binh-co-thach (đăng nhập tài khoản sở hữu). Từ ngày 07/12/2026, dashboard có biểu đồ/gauge confidence, kết quả nhận diện dễ đọc và tiến trình bốn ải; dùng thêm ba feed hiển thị, còn snapshot JSON gốc được giữ nguyên. Xem [cấu hình dashboard](docs/API.md#dashboard-phân-tích-adafruit--07122026) và [bằng chứng cập nhật](docs/release-evidence/adafruit-dashboard.json). Có thể dựng lại dashboard cho profile Unity hiện tại bằng `tools/setup_adafruit_dashboard.py`. Muốn khôi phục cùng profile trên máy/cài đặt khác cần giữ file token cùng bản lưu; hiện chưa có màn đăng nhập tài khoản người chơi.

Gói miễn phí có 10 feed, 30 điểm dữ liệu/phút và lưu lịch sử 30 ngày; cần tính số máy/profile và giữ bản lưu cục bộ. Khi cloud mất snapshot, backend gửi lại từ SQLite trong lần đọc tiến trình tiếp theo. Xem [giới hạn chính thức](https://adafruit.github.io/Adafruit_IO_Documentation/http.html#plan-limits).

**Phạm vi đã thử:** Unity trên Windows, backend Docker, ghi/đọc cloud thật và dashboard. API vẫn bind `127.0.0.1:18801`; chưa có API HTTPS công khai và chưa xác minh luồng này trên Android. Không coi địa chỉ localhost là endpoint cloud có thể gọi từ điện thoại. APK Development đã build/cài và khởi động trên Samsung A14 ngày 06/12/2026; chưa xác minh đồng bộ cloud khi chơi trên điện thoại độc lập. Xem [bằng chứng Adafruit](docs/release-evidence/adafruit-io.json).

## Build APK hiện hành

Chỉ có một đường dẫn APK hiện hành: `Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk`. Không dùng các APK setup hoặc bản cũ trong thư mục `builds/Android` ở gốc workspace.

- Khi Editor mở: gọi `VeBinhCoThach.Editor.SelectedRuntimeUpdate.BuildCurrentAndroid` qua Unity MCP.
- Khi Editor đóng: chạy `tools/Unity.ps1 -Task BuildAndroid`. Lệnh này gọi cùng phương thức build, không tái tạo scene/prefab.
- Báo cáo build chuẩn: `evidence/Setup/android-build-result.json`. Sau build chạy `.venv/Scripts/python.exe tools/record_build_evidence.py`; công cụ xác minh checksum APK, checksum nguồn hiện tại, ARM64/IL2CPP và đủ 10 scene. Nguồn thay đổi sau build thì phải build lại. Fingerprint dùng thứ tự tên tệp thống nhất giữa C#/Python, chỉ chuẩn hóa dữ liệu ARCore/preload tự sinh trong bộ nhớ; nội dung marker và preload thủ công vẫn được bảo vệ.
- Đây là APK Development để kiểm thử USB. Chưa coi là bản phát hành hoặc bằng chứng AR tracking/nhận diện nét vẽ trên thiết bị thật.
- `tools/Unity.ps1 -Task Verify` kiểm tra danh sách scene mà không chạy các bước cấu hình/gán lại sprite của foundation. `Generate` và các menu setup cũ là thao tác tái tạo, không dùng để kiểm tra thông thường.

## Kiểm thử và phạm vi xác minh

Mốc sửa lỗi ngày 06/12/2026: **77/77 Edit Mode, 146/146 Play Mode**, 19 kiểm thử backend/model (11 trong .venv, 8 model thật trong .venv-ml) và 10 kiểm thử công cụ xác minh APK đều đạt. Đã kiểm tra domain reload thật khi chạy MainMenu: audio giữ nguyên bài nhạc, 14 nguồn và cài đặt; console không có lỗi. UI cập nhật sau khôi phục cloud, bảo toàn đội hình đã chọn. Bằng chứng tại `Unity/VeBinhCoThach/evidence/Fixes-2026-12-06/`.

Các mốc có ngày trước đó bên dưới là lịch sử, không phải kết quả kiểm thử của mã nguồn/APK hiện tại.


Giao diện chọn ải/lâu đài đã kiểm tra font tiếng Việt, căn giữa, viền khung và nút điều hướng. Phạm vi kiểm thử và ảnh Unity được ghi trong [bằng chứng giao diện chọn ải](docs/release-evidence/campaign-map.json). APK và các gói thiết kế không đưa lên Git. Các báo cáo có ngày bên dưới là mốc lịch sử; không thay thế việc xác minh APK với mã nguồn hiện tại.

Khung map đã chốt ngày 01/12 đạt **74 Edit Mode + 21 Play Mode liên quan**, không thất bại hoặc bỏ qua; có ảnh Unity cả bốn map, kiểm tra ký tự tiếng Việt và đối chiếu pixel chứng minh khung không đổi phần trong map. Xem [bằng chứng khung và font](docs/release-evidence/battle-frame.json). APK đã xuất lại; chưa thử trên điện thoại.

Ngày 01/12/2026: giao diện trận mới và tự ra đợt đã vào cả bốn map. **73 Edit Mode, 99 kiểm thử Play Mode hiện có và 5 kiểm thử HUD mới** đã đạt qua lượt chạy toàn bộ và lượt kiểm tra lại. Ảnh GPU, phạm vi từng lượt chạy và APK mới nằm trong [bằng chứng HUD](docs/release-evidence/battle-hud.json). Chưa thử APK mới trên điện thoại.

Kỹ năng Lôi Vân Phân Nhánh đạt **73 Edit Mode + 12 Play Mode liên quan** sau chỉnh vật liệu; đã kiểm chứng tia sét hiển thị trên cả bốn map bằng ảnh GPU. Lượt toàn bộ 99 Play Mode đạt trước chỉnh vật liệu, được ghi riêng. Xem [bằng chứng kỹ năng](docs/release-evidence/lightning-branch.json).

Thay đổi thanh tướng theo đội hình đã đạt **72 Edit Mode + 14 Play Mode liên quan**, gồm bố cục 1–4 tướng trên cả bốn map, đặt quân và retry. Xem [bằng chứng thanh tướng](docs/release-evidence/selected-hero-dock.json).

Bản phép toàn bản đồ ngày 30/11/2026 đã đạt **72 Unity Edit Mode + 90 Unity Play Mode**, không có test thất bại hoặc bỏ qua. APK ARM64/IL2CPP đã build và xác minh; chưa kiểm thử bản mới trên điện thoại. Xem [bằng chứng bản hiện hành](docs/release-evidence/global-spells.json).

Mốc tích hợp CNN ban đầu đạt **12 backend + 72 Unity Edit Mode + 79 Unity Play Mode**. Thay đổi tự thi triển hiện hành đã đạt **16 kiểm thử chính sách + 19 Play Mode** (14 nhận diện tự động, 5 điều khiển trận). Xem [bằng chứng tự thi triển](docs/release-evidence/auto-gesture.json). Luồng HTTP/model thật đã kích hoạt ba phép trong Unity, có kiểm tra cả bốn map; test lỗi transport/lifecycle dùng test double được ghi rõ và tách riêng. Đối chiếu 4.500 ảnh test giữa Kaggle và runtime khớp mọi nhãn/quyết định chấp nhận.

```powershell
.\.venv-ml\Scripts\python.exe -m pytest backend/tests -q -o pythonpath=backend
```

Unity: Window → General → Test Runner. Các Play Mode test GestureRecognitionGameplayTests cần dịch vụ nhận diện đang chạy. Khi Editor đang mở, dùng Unity MCP; đóng Editor trước khi chạy batch tools/Unity.ps1 trên cùng project.

APK AR trước đây đã được cài và khởi chạy trên Samsung A14 5G. **Nhận diện nét Android và AR tracking thật chưa được xác minh** trong bản tích hợp DL này. Docker và Adafruit IO đã xác minh trên máy phát triển ngày 01/12/2026, theo phạm vi bên trên. Xem [bằng chứng tóm tắt](docs/release-evidence/completion.json), [API](docs/API.md), [AR và thẻ in](ar/README.md).

## Cấu trúc và tệp giữ ngoài Git

Xem [sơ đồ thư mục và quy tắc lưu trữ](docs/FOLDER-SCOPE.md); các báo cáo triển khai cũ đã được gom vào `archive/docs/history/`.

| Đường dẫn | Nội dung |
|---|---|
| Unity/VeBinhCoThach | Assets, Packages, ProjectSettings của game |
| backend | FastAPI, model runtime, tiền xử lý, tests, Dockerfile |
| dl | Notebook đã chạy, model gốc và báo cáo lần 2; data/ lưu NPY cục bộ kèm hướng dẫn trên Git |
| ar | Thẻ quét và hướng dẫn |
| archive | Nghiên cứu, checkpoint phụ, tài liệu và bằng chứng cũ; không dùng khi chạy game |
| docs | Kế hoạch, kiến trúc, hướng dẫn, bằng chứng đã chọn |
| tools | Script setup, chạy, kiểm tra và build |

Unity Library/Temp/Logs/UserSettings, .utmp, venv/cache, dataset, save cá nhân/SQLite, credential, APK/build, wheelhouse, outputs và evidence đầy đủ giữ trên máy. Thư mục outputs là nguồn thiết kế/preview tùy chọn; các tài nguyên runtime đã import đầy đủ vào Assets. Một số công cụ kiểm tra nguồn thiết kế cần outputs gốc và không chạy độc lập chỉ từ clone Git.

Repository hiện được giữ Public theo lựa chọn của tác giả. Tài nguyên thiết kế/âm thanh do tác giả cung cấp; không tự gán giấy phép mã nguồn mở cho toàn bộ dự án.
