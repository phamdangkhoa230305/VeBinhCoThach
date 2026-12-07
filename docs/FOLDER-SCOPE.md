# Cấu trúc workspace D:/CNM

| Vị trí | Vai trò |
| --- | --- |
| `Unity/VeBinhCoThach/Assets/_Project/` | Source C#, scene, prefab, cấu hình và tài nguyên game hiện hành |
| `Unity/VeBinhCoThach/Packages/`, `ProjectSettings/` | Package và cấu hình Unity |
| `Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk` | APK hiện hành duy nhất |
| `Unity/VeBinhCoThach/Builds/Windows/` | Bản Windows hiện hành, luôn giữ EXE cùng thư mục dữ liệu/DLL |
| `backend/app/`, `backend/tests/` | API nhận diện, đồng bộ Adafruit và kiểm thử |
| `backend/models/` | Model runtime và metadata |
| `backend/data/` | Dữ liệu cục bộ, hàng đợi đồng bộ; không xóa khi dọn cache |
| `dl/` | Notebook/model/báo cáo đã chốt; xem `dl/README.md` |
| `dl/data/` | Ba tệp NPY Quick Draw để train; Git giữ README, bỏ qua dữ liệu lớn |
| `archive/dl/research/baseline-4class/` | Bộ thử nghiệm trước đây cùng dữ liệu nguồn; tách khỏi pipeline hiện hành |
| `ar/` | Thẻ ảnh AR để in và hướng dẫn kiểm thử thiết bị |
| `docs/` | Tài liệu hiện hành, manifest và inventory |
| `archive/` | Một nơi lưu chung nghiên cứu cũ, checkpoint phụ, tài liệu lịch sử và các đợt kiểm thử cũ |
| `tools/` | Lệnh mở/chạy/build/kiểm tra và khôi phục workspace |
| `evidence/` | Báo cáo build/setup và các log đang được công cụ sử dụng |
| `outputs/` | Bộ thiết kế, animation đã chốt và gói chia sẻ; Git bỏ qua |
| `dependencies/` | Bộ gói khôi phục offline Python/Unity/Docker; cần cho quy trình setup/build hiện tại |
| `.venv/` | Python dành cho API và công cụ kiểm tra |
| `.venv-ml/` | TensorFlow/Keras để train và inference; giữ tên vì venv chứa đường dẫn nội bộ |
| `.cache/` | Cache dùng theo process do `tools/Project-Environment.ps1` quản lý |

`.env` và `.env.adafruit` là cấu hình riêng, Git bỏ qua; không đưa khóa vào mã nguồn hoặc log. `.git` là lịch sử và cấu hình repository.

Unity đang mở cần `Library/`, `Temp/` và các tệp trạng thái của Editor. Không xóa chúng trong lúc Editor chạy. Gradle/UPM và `dependencies/` được giữ để không làm hỏng build/khôi phục offline. Các bản staging cũ `.utmp/` và preview cũ trong Unity đã được dọn; thiết kế chuẩn tiếp tục nằm ở `outputs/`.

Chỉ thay đổi trong **D:/CNM**; không thay PATH, Git/Python global, Docker Desktop storage hay project khác. Unity 6000.6.5f1, Python, Docker và Android SDK/NDK/JDK là phần mềm cài sẵn bên ngoài workspace.

API Docker bind `127.0.0.1:18801`. Adafruit IO là nền tảng đồng bộ, không thay thế máy chủ inference; địa chỉ này không mặc nhiên dùng được từ Android.

Chỉ các phần đang dùng để chơi/phát triển ở ngoài `archive/`. Nội dung lưu trữ có danh mục tại `archive/README.md`; không tạo bản sao và không đổi đường dẫn Unity/backend đang chạy.

`.cache/tmp` chứa tệp tạm do công cụ sinh ra; các lượt pytest và warmup Unity đã kết thúc có thể dọn sau khi xác nhận tiến trình đã dừng. Không áp dụng việc dọn này cho `.cache/game`, `backend/data`, model hoặc dữ liệu train.

Dọn ngày 08/12 loại bỏ bản lưu trữ trùng SHA-256 và thư mục pytest đã ngừng sử dụng, gỡ cache AR sinh từ build khỏi cấu hình nguồn; không gỡ những script được gọi từ menu Unity. `tmp/` là vùng scratch riêng, được Git bỏ qua và không nằm trong nguồn game. Báo cáo/tệp lịch sử độc nhất trong archive vẫn được giữ.
