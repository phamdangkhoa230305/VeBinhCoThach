# Kiểm thử bản hiện hành — 08/12/2026

Chạy từ gốc repository. Trên workspace D:/CNM, nạp `tools/Project-Environment.ps1` trước công cụ Python để dùng cache cục bộ.

## Các lệnh hiện hành

| Lệnh | Phạm vi |
| --- | --- |
| `.venv/Scripts/python.exe tools/validate_assets.py` | SHA-256 nguồn đã duyệt, 52 clip/147 atlas/2.621 khung và cấu hình bốn map; cần `outputs` gốc trên máy |
| `.venv-ml/Scripts/python.exe -m pytest backend/tests tools/tests -q -o pythonpath=backend` | API, model thật, cloud/outbox/chính sách và công cụ kiểm tra; dữ liệu kiểm thử tách riêng |
| `tools/Unity.ps1 -Task Verify` | Danh sách 10 scene/cấu hình hiện hành; không gán lại sprite hoặc tái tạo scene |
| `tools/Unity.ps1 -Task Tests` | Toàn bộ Unity Edit Mode; lấy số lượng/kết quả từ XML mới, không dùng con số foundation cũ |
| `tools/Unity.ps1 -Task PlayTests` | Toàn bộ Play Mode; nhóm RealModel cần backend/model thật chạy ở cổng 18801 |
| `.venv/Scripts/python.exe tools/smoke_backend.py` | Đọc `/health` và `/ready` của API local 18801; yêu cầu model thật sẵn sàng, không ghi tiến trình hoặc restart |
| `.venv/Scripts/python.exe tools/smoke_backend.py --restart` | Thêm vòng ghi/đọc/idempotency bằng profile thử riêng và restart container `api`; chỉ chạy trong cửa sổ kiểm thử khi không ai dùng API |
| `.venv/Scripts/python.exe tools/record_build_evidence.py` | Đối chiếu APK với build report, fingerprint nguồn, ARM64/IL2CPP, CRC và 10 scene |

Không chạy batch Unity khi Editor của cùng project đang mở; dùng MCP và chờ compilation/domain reload. Không chạy `Generate` để kiểm tra. Lệnh smoke `--restart` thay đổi trạng thái dịch vụ, không chạy tự động trong lượt rà tài liệu/GitHub.

## Các kết quả đã ghi

Ngày 09/12, triển khai HTTPS Render: **63/63 Python**, **84/84 Edit Mode** đạt. Lượt 15 bài nhận diện Play Mode local có 13 đạt/2 bị gián đoạn focus; chạy lại riêng hai bài đó với Game View focus đạt 2/2. Sau khi đổi ProjectCatalog sang HTTPS thật, hai bài RealModel riêng đạt: tung cả ba phép/khôi phục tốc độ, và Kết Giới trên ba map còn lại. Đã đọc lại request cuối của Unity trên private feed Adafruit. Không gộp các lượt thành một lần chạy toàn bộ Play Mode; chưa kiểm thử APK không dây trên điện thoại. Xem [HTTPS Render](HTTPS-RENDER.md) và [báo cáo HTTPS](release-evidence/https-2026-12-09.json).

Ngày 08/12 sau dọn archive/cache: **47/47 Python có model thật và 78/78 Edit Mode** đạt. Lượt đầy đủ **153/153 Play Mode** cùng ngày đã đạt trước bước dọn; mã runtime không đổi qua bước dọn. APK/Windows đã build lại, đều 0 lỗi build; APK khớp fingerprint nguồn sau dọn. [Báo cáo hiện hành](release-evidence/current-2026-12-08.json) ghi rõ lượt kiểm tra và giới hạn thiết bị.

Lượt dọn bổ sung sau đó chỉ xóa 33 tệp ảnh kiểm thử trùng/cache/tạm. **27/27 bài trong `backend/tests`** đạt, không bỏ qua bài nào; kiểm tra tài nguyên đạt bốn map, 52 clip/147 atlas/2.621 khung. Đối chiếu SHA-256 giữ nguyên 1.303 tệp Git và 388 tệp bảo vệ bổ sung. Không chạy `tools/tests`, Unity hoặc build lại ở lượt này; không cộng số test vào lượt 47 bài trước. Cảnh báo gồm `cache_dir` do lượt này chủ động tắt pytest cache và cảnh báo deprecation Starlette/httpx hiện có. Xem [báo cáo bổ sung](release-evidence/publication-2026-12-08.json).


Ngày 07/12 sau dọn mã: 35 bài Python và 78 Unity Edit Mode đạt; kiểm tra nguồn animation/map đạt. Đợt dọn ảnh lưu trữ sau đó đối chiếu 2.110 tệp quan trọng không đổi. Xem [workspace-cleanup.json](release-evidence/workspace-cleanup.json).

Bản 06/12 có kết quả 77 Edit Mode + 146 Play Mode trước đợt dọn cuối; sau đó có lượt 78 Edit Mode và một Play Mode smoke riêng. Các lượt không được cộng thành một lần chạy chung. Xem [current-2026-12-06.json](release-evidence/current-2026-12-06.json). Bằng chứng có ngày giữ nguyên; kiểm tra mới được lưu thành báo cáo mới.


Kiểm tra đồng bộ GitHub ngày 07/12: **39 bài Python và 78 Unity Edit Mode đạt**, đã đối chiếu 1.288 tệp trên nhánh main, model/notebook và các tham chiếu asset. Xem [báo cáo đồng bộ 07/12](https://github.com/phamdangkhoa230305/VeBinhCoThach/blob/c63d42c34da981a5522d956d61dbd383e53c8946/docs/release-evidence/github-sync.json). Không có lượt build APK hoặc kiểm thử thiết bị mới.

## Kiểm thử hành vi và thiết bị

Áp dụng T01–T16 trong [kế hoạch](KE-HOACH-14-NGAY.md): tiền/đặt/nâng cấp/bán, mọi tuyến, trạng thái/khống chế, ba đòn thường rồi kỹ năng, tự ra đợt, phép toàn map, cooldown, pause, thắng/thua/mở khóa, save/cloud, phản hồi muộn và vòng đời ứng dụng.

AR phải có video camera thật, mất/nhận lại thẻ và quyền camera; test pose trong Editor không chứng minh tracking. Android cần ghi model máy/OS, hash APK, FPS/bộ nhớ và luồng vẽ tới phép/cloud. Kết quả Quick Draw ba lớp không chứng minh khả năng từ chối mọi nét lạ.

Mỗi lỗi ghi build, bước tái hiện, mong đợi/thực tế, mức độ và lần kiểm tra lại. Log đầy đủ nằm trong `evidence/` cục bộ; bản tóm tắt đã chọn nằm ở `docs/release-evidence/` trên Git.
