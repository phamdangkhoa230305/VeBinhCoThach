# Kiểm thử

## Setup đã có công cụ kiểm chứng

- `python tools/validate_assets.py`: SHA-256 so với bản đã duyệt, số khung/clip và cổng/bệ.
- `./tools/Unity.ps1 -Task Verify`: asset, dữ liệu và missing scripts trong tám scene.
- `./tools/Unity.ps1 -Task Tests`: năm Edit Mode tests, gồm nguồn Lôi Vũ/Băng Lam hiện hành và neo tư thế nhảy của Sói.
- `./tools/Unity.ps1 -Task PlayTests`: scene menu, chọn ải và rừng nạp trong Play Mode.
- `./.venv/Scripts/python.exe -m pytest backend/tests -q -o pythonpath=backend`: model chưa có, auth/profile, save/idempotency/conflict/restart và PNG preprocessing.
- `./.venv/Scripts/python.exe tools/smoke_backend.py`: test API container thật ở local 18800 với profile dùng thử; restart riêng container dự án, kiểm tra dữ liệu còn. Chỉ chạy khi không có người đang dùng API vì lệnh có restart.

## Kiểm thử khi làm gameplay

Theo T01–T16 trong kế hoạch hiện hành. Ưu tiên tự động cho tiền/sát thương/trạng thái, wave, mở khóa và save. Hình ảnh/âm thanh/cảm ứng/AR cần quan sát trên build và điện thoại, ghi rõ thiết bị.

Mỗi lỗi ghi mã, build, bước tái hiện, kết quả mong đợi/thực tế, mức độ, cách sửa và lần kiểm tra lại. Không đánh dấu các test combat/AR/cloud là pass từ các kiểm tra foundation này.
