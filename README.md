# Vệ Binh Cổ Thạch

Game tower defense 2D cho Android, phát triển bằng Unity **6000.6.5f1 / URP 2D**. Repository chứa project Unity, tài nguyên đang dùng, backend Python, model CNN do tác giả huấn luyện, notebook và tài liệu.

## Cập nhật ngày 09/12/2026 — vẽ phép không dây

[Tải APK HTTPS mới — khoảng 167 MB](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/download/android-2026-12-09-https/VeBinhCoThach.apk) · [Trang phát hành và hướng dẫn cài](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/tag/android-2026-12-09-https). Link công khai không cần đăng nhập GitHub. APK Development dùng Internet để vẽ phép qua Render HTTPS, không cần dây USB hoặc laptop; kết quả được gửi lên Adafruit IO. Render Free có thể cần khoảng một phút khi thức dậy. Đã kiểm thử model/cloud và tung phép trong Unity; chưa cài thử APK này trên điện thoại vì người dùng chọn cài sau. AR vẫn cần thiết bị hỗ trợ ARCore. Xem [hướng dẫn HTTPS](docs/HTTPS-RENDER.md) và [bằng chứng mới](docs/release-evidence/https-2026-12-09.json).

[Bản đã chốt hiện hành](docs/CURRENT-STATE.md) mô tả đúng giao diện và gameplay đang dùng. Cài đặt trong trận có **Chơi lại** và **Thoát trận**, đều có hộp thoại Hủy/Xác nhận; mũi tên trở về căn giữa. Animation, AR cổ vật và đường ngưỡng 55% trên Adafruit giữ nguyên. Bản APK 09/12 dùng HTTPS; cách USB chỉ dành cho bản development cấu hình localhost.

Đợt HTTPS mới đạt 63 kiểm thử Python và 84 Edit Mode; hai Play Mode RealModel qua Render xác minh ba phép và cả bốn map. Đã đối chiếu request cuối của Unity trên Adafruit. APK mới build 0 lỗi, 15 cảnh báo, xác minh chữ ký v2, checksum nguồn, ARM64/IL2CPP, đủ 10 scene và đúng URL HTTPS bên trong APK. Windows hiện vẫn là bản 08/12 dùng localhost; lượt này chỉ build APK Android mới.

Kiểm tra sau dọn đạt **47 bài Python có model thật và 78 Unity Edit Mode**. Lượt đầy đủ **153 Play Mode** ngày 08/12 đã đạt trước bước dọn archive/cache; mã runtime tự thiết kế được đối chiếu không đổi. Nguồn đã chốt vẫn đủ 4 map, 52 clip/147 atlas/2.621 khung. Xem [kết quả và phạm vi xác minh](docs/release-evidence/current-2026-12-08.json).

APK và Windows đã được build lại ngày 08/12, đều không có lỗi build. APK đã kiểm tra chữ ký, ARM64/IL2CPP, checksum nguồn và 10 scene; Windows đã đối chiếu 363 tệp và chạy thử khởi động 20 giây. Các bản build cũ đã được thay. APK được tải riêng qua GitHub Releases; APK/EXE không đưa vào cây mã nguồn Git. Dữ liệu NPY và cấu hình riêng vẫn chỉ lưu trên máy theo `.gitignore`.

Đợt dọn hiện tại gỡ **422 tệp lưu trữ trùng byte (~41,3 MiB)** cùng tệp kiểm thử tạm đã kết thúc; giữ nguyên nguồn game, model, notebook đã chạy, dữ liệu train và bản lưu lịch sử độc nhất. Các bản ảnh nguồn/import/viewer giữ riêng vì phục vụ những bước khác nhau.

Đợt dọn bổ sung cùng ngày gỡ thêm **33 tệp / 56.313.438 byte**: 30 ảnh kiểm thử trùng, một bytecode của mã train đã chuyển chỗ và hai tệp tạm cũ. Đã sửa sáu mục trong bảng tra ảnh lịch sử; giữ nguyên 1.303 tệp trong Git và 388 tệp được bảo vệ bổ sung, gồm dữ liệu train/model/build. Kiểm tra riêng sau lượt này đạt **27/27 bài backend** và kiểm tra tài nguyên; không chạy lại Unity hoặc build vì nguồn game không đổi. Không cộng lượt này vào các kết quả kiểm thử trước.

Dữ liệu train gốc lưu cục bộ tại `dl/data`: ba tệp NPY, 366.118 ảnh. Git giữ [hướng dẫn tải dữ liệu](dl/data/README.md), notebook đã chạy, model và báo cáo.

## Tính năng hiện hành

- Bốn ải: Rừng Cổ Thạch, Thung Lũng Băng, Đầm Lầy U Ám và Pháo Đài Hắc Ám.
- Bản đồ chọn ải tràn nền, số/tên ải căn giữa, chữ sáng có viền tối; bốn ô ải và nhãn thành dùng nền trong với viền vàng riêng. Bấm trực tiếp ải đã mở để chọn đội hình. Nút mũi tên trở về và cài đặt dùng chung mẫu khung nhỏ ở cả bản đồ và lâu đài; font Lora có dấu tiếng Việt, kèm font fallback cho ký hiệu.
- Bốn vệ binh: Cung thủ Gió, Hỏa Tinh, Băng Lam và Lôi Vũ; sáu loại quái và boss.
- Lôi Vũ dùng Lôi Vân Phân Nhánh: mây trên đầu pháp sư, một đợt sét tới mọi quái trong tầm, mỗi mục tiêu trúng một lần.
- Đặt, nâng cấp, bán quân; chiến dịch, phần thưởng, lưu tiến trình cục bộ, nhạc và cài đặt âm thanh.
- Thanh đặt quân chỉ hiện các tướng trong đội hình đã chọn và đã mở khóa; tự thu gọn, căn giữa cùng vòng phép. Thiếu vàng hoặc pause chỉ khóa thao tác, giữ nguyên bố cục.
- HUD trong trận: tên ải ở giữa, cờ đợt quái bên trái và huy hiệu HP thành bên phải; tốc độ bên trái, cài đặt bên phải. Quái tự ra đợt, không có nút bắt đầu hoặc đồng hồ đếm ngược.
- Cài đặt ở mọi màn dùng chung âm lượng tổng, nhạc nền, hiệu ứng và tùy chọn bật/tắt; trong trận có Chơi tiếp, Chơi lại và Thoát trận. Chơi lại/Thoát trận đều cần xác nhận; Hủy giữ nguyên trận và trạng thái tạm dừng, âm lượng được lưu khi đóng bảng.
- Cả bốn map có khung xanh viền vàng thay phần nền đen; ×1/×2 và Cài đặt sát hai góc trên. Font giao diện Lora kèm fallback ký hiệu, tiêu đề chuẩn hóa NFC và chừa đủ chiều cao cho dấu tiếng Việt.
- AR trưng bày bốn cổ vật bằng animation 2D trên một thẻ ảnh chung, rộng 20 cm.
- Nhận diện nét vẽ bằng CNN ba lớp: tam giác → Thiên Thạch; zíc zắc → Bão Gió; vòng tròn → Kết Giới.
- Thiên Thạch và Bão Gió tác động lên toàn bộ quái đang có trên mọi tuyến; Bão Gió hất tung rồi làm chậm. Kết Giới bảo vệ thành. Xem [bằng chứng kiểm thử phép toàn bản đồ](docs/release-evidence/global-spells.json).

![Menu chính hiện hành](docs/images/main-menu.png)

![Bản đồ chọn ải với mũi tên trở về căn giữa](docs/images/campaign-map.png)

![Giao diện chọn đội hình hiện hành trong Unity](docs/images/hero-selection.png)

Ảnh Unity ngày 08/12 dùng profile đã mở bốn vệ binh để xem bố cục; người chơi mới vẫn chỉ thấy tướng đã mở theo tiến trình.

## Chơi trên laptop Windows

Bấm đúp `Choi-Game.lnk` ở gốc workspace để mở game và dịch vụ vẽ phép. File game nằm tại `Unity/VeBinhCoThach/Builds/Windows/VeBinhCoThach.exe`. Xem [hướng dẫn Windows](docs/CHOI-TREN-WINDOWS.md).

Shortcut và bộ Windows là tệp cục bộ, không có trong bản Download ZIP/clone GitHub. Máy mới cần mở project bằng Unity hoặc nhận nguyên thư mục build Windows; không chỉ chép riêng EXE.

## Mở project Unity

1. Clone repository rồi mở Unity Hub → Add project from disk → chọn **Unity/VeBinhCoThach**.
2. Dùng Unity **6000.6.5f1**, cài Android Build Support kèm SDK/NDK/OpenJDK nếu build APK.
3. Chờ Unity khôi phục package, mở **Assets/_Project/Scenes/MainMenu.unity** rồi bấm Play.

Nút Play trong Editor luôn chạy qua `Bootstrap` rồi vào **menu chính**, dù đang mở màn chọn ải hoặc một map khác. Khi dừng Play, Unity trả lại scene đang chỉnh sửa. Unity Test Runner vẫn dùng scene kiểm thử riêng.

Các asset, scene, prefab và file .meta cần để chạy game đều được version trong repository. Không chạy Generate để mở project: lệnh đó tái tạo scene/prefab và chỉ dùng khi có chủ đích dựng lại nền.

## Chạy nhận diện nét vẽ

Từ ngày 09/12, cấu hình game dùng **backend HTTPS trên Render Free** tại `https://ve-binh-co-thach-api.onrender.com`; kết quả nhận diện được gửi tiếp lên Adafruit IO. Điện thoại dùng APK HTTPS mới chỉ cần Internet, không cần dây USB/máy tính. Model không chạy offline trong APK. Xem [hướng dẫn HTTPS và giới hạn gói Free](docs/HTTPS-RENDER.md).

Phần lệnh bên dưới dành cho phát triển backend local: Python trực tiếp trong `.venv-ml`, hoặc Python/TensorFlow bên trong Docker. Chỉ dùng một cách trên cổng 18801; localhost không phải URL Render. **Adafruit IO đã kết nối ngày 01/12/2026** để lưu/đọc tiến trình và theo dõi kết quả nhận diện; Adafruit không chạy model hoặc thay thế máy chủ API.

Trên workspace gốc D:/CNM đã setup:

```powershell
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Gesture-Demo.ps1
```

Trong Unity: vào trận → chờ quái tự xuất hiện → Kích hoạt → vẽ rồi nhấc tay. Game tự nhận diện sau khoảng 0,65 giây ngừng vẽ; nhận đúng và đủ điều kiện sẽ tự dùng phép, đóng bảng. Confidence thấp/lỗi dịch vụ hiện thông báo, giữ bảng vẽ và không tiêu hao cooldown. Nét mới tự thay lượt bị từ chối để vẽ lại. Vẽ tiếp, xóa nét, đóng bảng, rời ứng dụng hoặc kết thúc trận sẽ hủy yêu cầu cũ. Không còn nút Nhận diện trong bảng vẽ.

Trên máy Windows mới, giải nén/clone sao cho `D:/CNM` chứa ngay `tools`, `backend`, `dl` và `Unity`. Cần Git cho các Unity package lấy từ Git, Unity 6000.6.5f1 và Python **3.10 64-bit** kèm Python Launcher. Mở một phiên PowerShell với quyền chạy script chỉ trong phiên hiện tại:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass
```

Sau đó chạy lần lượt trong phiên vừa mở:

```powershell
cd D:/CNM
. .\tools\Project-Environment.ps1
py -3.10 -m venv .venv
py -3.10 -m venv .venv-ml
.\tools\Setup-Python.ps1 -IncludeML
.\tools\Start-Gesture-Demo.ps1
Invoke-RestMethod http://127.0.0.1:18801/health
```

Chỉ tiếp tục khi cài thư viện thành công và `modelReady` là `true`. Model đã nằm trong Git; không cần train lại hoặc tải NPY để chơi. Nếu `.venv`/`.venv-ml` đã tồn tại, tạo venv lần nữa không chuyển chắc chắn sang Python 3.10: kiểm tra bằng `.\.venv\Scripts\python.exe -c "import sys, struct; print(sys.version); print(struct.calcsize('P') * 8)"` và kiểm tra tương tự `.venv-ml` trước khi sửa môi trường. Lỗi NumPy `metadata-generation-failed` cần xem phiên bản/kiến trúc Python và log, không tự đổi dependency lock hoặc cài compiler chỉ để bỏ qua lỗi.

Chỉ khi chủ động cấu hình một bản development dùng localhost mới cần USB/ADB reverse: bật USB debugging rồi chạy `.\tools\Start-Gesture-Demo.ps1 -Android`. Script tạo `adb reverse tcp:18801 tcp:18801`; cắm dây đơn thuần chưa tạo đường truyền tới API. Script này không đổi endpoint HTTPS trong APK mới. Các bước local trên chưa được kiểm thử lại trên một máy mới hoàn toàn trong lượt cập nhật tài liệu này.

Trong workspace gốc, các script tools/Project-Environment.ps1 quản lý cache bằng biến môi trường ở mức process; không thay PATH hay Git/Python global. Các bản Python/Unity/Docker/Android SDK bên ngoài vẫn là prerequisite, không được đóng gói trong Git.

API health: http://127.0.0.1:18801/health; docs: http://127.0.0.1:18801/docs. Khi thiếu/sai model, /ready và /predict trả 503. Backend hiện hành có sẵn model tương thích nhỏ hơn 1 MB tại backend/models.

Dockerfile/Compose dùng wheelhouse offline tại `dependencies/python/linux-cp310`, theo `backend/requirements-full-linux.lock.txt`. Thư mục dependency/cache không đưa lên Git. `tools/Setup-Workspace.ps1 -Online` và `tools/Fetch-Dependencies.ps1` hiện tải wheel **Windows**, chưa tự khôi phục wheel Linux; clone GitHub đơn thuần chưa đủ để build Docker offline. Cần chuẩn bị wheel Linux hoặc nhận bộ dependency offline đã kiểm tra trước khi gọi `tools/Start-Backend.ps1 -Docker`. Xem [phạm vi bộ gói offline](docs/DEPENDENCIES.md). Không suy ra container/cloud đã chạy chỉ từ Dockerfile.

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

Luồng đồng bộ: Unity → backend Python (chạy trực tiếp hoặc trong Docker) → Adafruit IO HTTPS. Mỗi lần khởi chạy và mỗi 30 giây, Unity hợp nhất tiến trình theo hướng giữ số ải hoàn thành cao hơn. Local save vẫn hoạt động khi mất mạng. Backend giữ hàng đợi SQLite, dành tối thiểu 5 giây cho mỗi điểm dữ liệu, kể cả các điểm gửi chung thành nhóm, thử lại sau 60 giây khi lỗi; các kết quả nhận diện liên tiếp được gộp giữ bản mới nhất, không phải nhật ký đầy đủ mọi phép.

Trên workspace D:/CNM, nhập khóa tại chỗ bằng PowerShell, không đưa khóa vào Unity hoặc Git:

```powershell
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Setup-Adafruit.ps1
powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Backend.ps1 -Docker
D:/CNM/.venv/Scripts/python.exe D:/CNM/tools/check_adafruit.py
```

Nếu dùng Python trực tiếp, thay lệnh khởi động bằng `powershell -ExecutionPolicy Bypass -File D:/CNM/tools/Start-Backend.ps1 -WithModel`; lệnh này nạp `.env.adafruit` rồi chạy API trong cửa sổ hiện tại. Dừng đúng dịch vụ cũ trước khi đổi cách chạy hoặc nạp lại cấu hình, tránh trùng cổng. `Start-Gesture-Demo.ps1` tự mở backend nhận diện khi cần nhưng không tự đọc `.env.adafruit` cho tiến trình mới; không suy ra Adafruit đã kết nối chỉ vì vẽ phép hoạt động. Kiểm tra riêng `/cloud/status` và dữ liệu thật trên dashboard. Máy mới cần nhập khóa cục bộ; GitHub không cung cấp khóa hoặc token cài đặt của máy cũ.

`D:/CNM/.env.adafruit` chứa cấu hình riêng và được Git bỏ qua; `.env.adafruit.example` chỉ có mẫu trống. `/cloud/status` phân biệt chưa cấu hình, lỗi kết nối, lần đồng bộ thành công và số mục còn chờ. Một feed riêng cho mỗi mã cài đặt (`vbc-progress-…`), một feed chung `vbc-recognition`; tất cả private. Chỉ gửi tiến trình, nhãn/confidence/modelVersion và request ID; không gửi ảnh nét vẽ, AIO Key hoặc token cài đặt lên feeds.

Dashboard riêng của game: https://io.adafruit.com/pdkhoa03/dashboards/ve-binh-co-thach (đăng nhập tài khoản sở hữu). Từ ngày 07/12/2026, dashboard có biểu đồ/gauge confidence, kết quả nhận diện dễ đọc và tiến trình bốn ải; dùng thêm bốn feed hiển thị, còn snapshot JSON gốc được giữ nguyên. Xem [cấu hình dashboard](docs/API.md#dashboard-phân-tích-adafruit--08122026) và [bằng chứng cập nhật](docs/release-evidence/adafruit-dashboard.json). Có thể dựng lại dashboard cho profile Unity hiện tại bằng `tools/setup_adafruit_dashboard.py`. Muốn khôi phục cùng profile trên máy/cài đặt khác cần giữ file token cùng bản lưu; hiện chưa có màn đăng nhập tài khoản người chơi.

Gói miễn phí có 10 feed, 30 điểm dữ liệu/phút và lưu lịch sử 30 ngày; cần tính số máy/profile và giữ bản lưu cục bộ. Khi cloud mất snapshot, backend gửi lại từ SQLite trong lần đọc tiến trình tiếp theo. Xem [giới hạn chính thức](https://adafruit.github.io/Adafruit_IO_Documentation/http.html#plan-limits).

**Phạm vi đã thử:** HTTPS Render đã Live ngày 09/12; đã gửi ba ký hiệu tới model thật, đối chiếu đúng request ID trên Adafruit và tung phép trong Unity trên cả bốn map. Đây chưa phải kiểm thử APK không dây trên điện thoại; người dùng chọn cài sau. Docker local vẫn bind `127.0.0.1:18801` và không tự trở thành endpoint cloud. APK cũ đã cài/khởi động trên Samsung A14 ngày 06/12. Xem [hướng dẫn/bằng chứng HTTPS mới](docs/HTTPS-RENDER.md) và [bằng chứng Adafruit trước đó](docs/release-evidence/adafruit-io.json).

## Build APK hiện hành

Chỉ có một đường dẫn APK hiện hành: `Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk`. Không dùng các APK setup hoặc bản cũ trong thư mục `builds/Android` ở gốc workspace.

- Khi Editor mở: gọi `VeBinhCoThach.Editor.SelectedRuntimeUpdate.BuildCurrentAndroid` qua Unity MCP.
- Khi Editor đóng: chạy `tools/Unity.ps1 -Task BuildAndroid`. Lệnh này gọi cùng phương thức build, không tái tạo scene/prefab.
- Báo cáo build chuẩn: `evidence/Setup/android-build-result.json`. Sau build chạy `.venv/Scripts/python.exe tools/record_build_evidence.py`; công cụ xác minh checksum APK, checksum nguồn hiện tại, ARM64/IL2CPP và đủ 10 scene. Nguồn thay đổi sau build thì phải build lại. Fingerprint dùng thứ tự tên tệp thống nhất giữa C#/Python, chỉ chuẩn hóa dữ liệu ARCore/preload tự sinh trong bộ nhớ; nội dung marker và preload thủ công vẫn được bảo vệ.
- APK Development HTTPS hiện được phân phối qua [GitHub Releases](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/tag/android-2026-12-09-https) để cài thử. Có link tải không đồng nghĩa đã có bản production hoặc bằng chứng AR tracking/nhận diện nét vẽ trên thiết bị thật. SHA-256: `503c224627690db1f64ad624a2e3ce8bfa94bf91b140462e43084d91cd3bff86`.
- `tools/Unity.ps1 -Task Verify` kiểm tra danh sách scene mà không chạy các bước cấu hình/gán lại sprite của foundation. `Generate` và các menu setup cũ là thao tác tái tạo, không dùng để kiểm tra thông thường.

## Kiểm thử và phạm vi xác minh

Sau dọn ngày 08/12: 47/47 kiểm thử Python có model thật và 78/78 Edit Mode đạt. Lượt đầy đủ 153/153 Play Mode cùng ngày đã đạt trước dọn archive/cache, mã runtime không thay đổi. APK/Windows đã build lại và xác minh; xem [phạm vi và bằng chứng hiện hành](docs/release-evidence/current-2026-12-08.json).

Lượt đầy đủ trước đó ngày 06/12 đạt 77 Edit Mode và 146 Play Mode; sau dọn cuối có 78 Edit Mode và một Play Mode smoke riêng. Không cộng các lượt này thành một lần chạy. Xem [báo cáo 06/12](docs/release-evidence/current-2026-12-06.json) và [hướng dẫn kiểm thử hiện hành](docs/TEST-PLAN.md).

```powershell
. .\tools\Project-Environment.ps1
.\.venv-ml\Scripts\python.exe -m pytest backend/tests tools/tests -q -o pythonpath=backend
```

Unity: Window → General → Test Runner; nhóm RealModel cần backend đang chạy. Khi Editor mở, dùng MCP; đóng Editor trước batch cùng project. Các XML/log gốc nằm trong `evidence/` trên workspace, bản tóm tắt trên Git ở `docs/release-evidence/`.

APK Development đã cài/khởi chạy trên Samsung A14 ngày 06/12; AR tracking thật, luồng Android đầy đủ và hiệu năng chưa được xác minh bằng lượt thử mới. Theo dõi [công việc còn lại](docs/BACKLOG.md); không suy ra đạt toàn bộ rubric chỉ từ ảnh giao diện hoặc build thành công.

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
