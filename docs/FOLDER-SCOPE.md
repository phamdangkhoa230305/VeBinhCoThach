# Phạm vi setup: D:/CNM

Chỉ tạo/sửa source, môi trường dự án và cấu hình riêng trong **D:/CNM**. Không thay PATH User/Machine, Python global, Git global, Docker Desktop storage hoặc project khác.

- Unity: `Unity/VeBinhCoThach`.
- Python: `.venv` cho API; `.venv-ml` cho TensorFlow/Keras và train/evaluate.
- Bộ gói khôi phục: `dependencies/python`, `dependencies/unity`, `dependencies/docker`.
- Dữ liệu: `backend/data`, `backend/models`, `ml/data`, `ml/models`, `ml/reports`.
- Cache và temp theo process: `.cache/`, do `tools/Project-Environment.ps1` cấu hình.
- Log/APK: `evidence/`, `builds/`.
- API: `127.0.0.1:18801`; Compose `ve-binh-co-thach-cnm` dùng bind mount của chính folder này.

Unity 6000.6.5f1, Python 3.10, Docker và Android SDK/NDK/JDK được gọi từ bản cài sẵn. Các ứng dụng có licensing/log/kho Engine riêng, không phải bản portable đặt trong folder. Không đổi vị trí của chúng để gây ảnh hưởng toàn máy.

D:/CNM_CK được dùng làm nguồn chỉ đọc khi tạo workspace mới. Không sao chép venv cũ, Git cũ, database tiến trình cũ hoặc bằng chứng test cũ. ZIP animation do bạn đặt ở gốc D:/CNM được giữ nguyên.
