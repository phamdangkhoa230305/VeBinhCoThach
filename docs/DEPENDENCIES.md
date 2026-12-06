# Bộ gói offline của D:/CNM

Có wheelhouse Windows CPython 3.10 x64, wheelhouse Linux CPython 3.10 x64, 41 archive Unity đúng package lock và archive Docker API CPU + Python base. Danh mục dung lượng và SHA-256: `dependency-download-inventory.json`.

## Khôi phục Python

```powershell
cd D:/CNM
./tools/Setup-Python.ps1 -IncludeML -Offline
```

`.venv` phục vụ API/tests. `.venv-ml` có TensorFlow 2.19.0, Keras và API đầy đủ. Các bản package được khóa trong `backend/requirements*.txt` và `dl/requirements.lock.txt`.

Nếu thiếu gói, dùng `./tools/Fetch-Dependencies.ps1 -PythonOnly` để tải vào wheelhouse Windows. Không cài thư viện global. Linux wheelhouse được Docker build đọc bằng `--no-index`.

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

Đóng Editor của chính project D:/CNM trước khi chạy batch. Không chạy `Generate` trừ khi chủ động muốn tái tạo toàn bộ foundation; dùng `Verify` để kiểm tra và chuẩn hóa ID sprite. Ảnh nguồn đã duyệt được giữ nguyên.

Chưa có model được train hay dataset thật chỉ nhờ cài package. Không đưa credential cloud/token vào source. Không tự tạo dịch vụ công khai hoặc tính phí khi setup.
