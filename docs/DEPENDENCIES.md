# Bộ gói offline của D:/CNM

Có wheelhouse Windows CPython 3.10 x64, wheelhouse Linux CPython 3.10 x64, 70 mục dependency Unity theo inventory và archive Docker API CPU + Python base. Danh mục dung lượng và SHA-256: `dependency-download-inventory.json`.

Các bộ gói này là dữ liệu cục bộ của workspace gốc, không được tải xuống cùng repository GitHub. Một máy clone mới không mặc nhiên có wheelhouse hoặc archive Docker. Cần nhận bộ offline tương ứng hoặc chuẩn bị dependency trước khi chạy các lệnh khôi phục dưới đây.

## Khôi phục Python

```powershell
cd D:/CNM
./tools/Setup-Python.ps1 -IncludeML -Offline
```

`.venv` phục vụ API/tests. `.venv-ml` có TensorFlow 2.19.0, Keras và API đầy đủ. Các bản package được khóa trong `backend/requirements*.txt` và `dl/requirements.lock.txt`.

Nếu thiếu gói, dùng `./tools/Fetch-Dependencies.ps1 -PythonOnly` để tải vào wheelhouse Windows. Không cài thư viện global. Linux wheelhouse được Docker build đọc bằng `--no-index`.

`Setup-Workspace.ps1 -Online` gọi cùng bước tải wheel Windows; hiện chưa có bước tự tải wheel Linux cho Docker. Không dùng thành công của bước Windows để kết luận Docker đã đủ dependency. Hướng dẫn chạy Python trực tiếp trên máy mới nằm trong [README](../README.md#chạy-nhận-diện-nét-vẽ).

## Khôi phục Docker

```powershell
./tools/Restore-Docker.ps1
```

Archive `dependencies/docker/ve-binh-api-cpu.tar.gz` chứa tag `ve-binh-co-thach-cnm-api:latest` và `python:3.10-slim`. Docker Engine vẫn dùng kho riêng sẵn có; không đổi Docker storage. API chỉ bind `127.0.0.1:18801`, dữ liệu nằm trong `backend/data`.

## Unity và Android

Unity dùng manifest/lock, PackageCache của project và cache `.cache/upm`. Archive Unity chứa nguồn package để đối chiếu/khôi phục; built-in modules vẫn cần đúng Editor 6000.6.5f1. Android SDK/NDK/JDK được dùng từ Android Build Support đã cài của Editor. Maven/Gradle cache riêng là `.cache/gradle`.

```powershell
./tools/Unity.ps1 -Task BuildAndroid
./tools/Verify-AndroidOffline.ps1
```

Đóng Editor của chính project D:/CNM trước khi chạy batch. Không chạy `Generate` trừ khi chủ động muốn tái tạo toàn bộ foundation; dùng `Verify` để kiểm tra cấu hình hiện hành, không chuẩn hóa ID sprite hoặc viết lại scene. Ảnh nguồn đã duyệt được giữ nguyên.

Model đã train hiện được version tại `dl/approved` và `backend/models`; ba tệp dữ liệu gốc được lưu cục bộ tại `dl/data`. Cài package chỉ khôi phục môi trường, không tự huấn luyện model hoặc chứng minh chất lượng nhận diện. Không đưa credential cloud/token vào source. Không tự tạo dịch vụ công khai hoặc tính phí khi setup.

Archive Docker offline là snapshot tại lúc đóng gói, không bảo đảm đã chứa mã backend/dashboard mới nhất. Sau khi đổi source cần build lại image bằng `tools/Start-Backend.ps1 -Docker`; không dùng tag `latest` để suy ra source đã cập nhật. `Fetch-Dependencies.ps1` hiện khôi phục wheel Windows; clone chỉ có Git chưa có wheelhouse Linux thì cần chuẩn bị các wheel theo `backend/requirements-full-linux.lock.txt` trước khi build Docker offline.
