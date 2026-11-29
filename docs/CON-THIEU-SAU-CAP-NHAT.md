> Trạng thái hiện hành ngày 19/11/2026: [KIEM-TRA-TIEN-DO-2026-11-19.md](KIEM-TRA-TIEN-DO-2026-11-19.md). Model DL đã train, nhạc nền đã đổi thành 5 bài; các số liệu 11/11 bên dưới là lịch sử.

# Phần còn thiếu sau bản cập nhật Unity — 11/11/2026

> Cập nhật UI 15/11/2026: thanh đặt tướng, vòng ba phép và bảng vẽ cảm ứng đã tích hợp; 108 kiểm thử đạt, APK đã build/xác minh. Chưa nối nhận diện/model. Xem BATTLE-CONTROLS-2026-11-15.md. Các số kiểm thử ở phần 11/11 dưới đây là bằng chứng lịch sử.

Đã kiểm tra mã nguồn, scene, tài nguyên, backend/ML/AR và kết quả tích hợp mới. Cập nhật tiếp ngày 11/11: âm thanh và cài đặt đã hoàn thành trong Unity; xem AUDIO-SETTINGS-2026-11-11.md.

## Đã hoàn thành, không còn là phần thiếu

Bốn map chơi được, bốn tướng và kỹ năng riêng, sáu loại quái, logic ba phép được giữ; UI mới dùng vòng ba phần và một nút mở vùng vẽ (chưa nối nhận diện), boss, mở khóa/nhận cổ vật/save local; chọn đội hình native trước trận có quái/gợi ý và đội hình ban đầu trống; chỉ đặt tướng đã chọn, retry giữ đội hình; cánh thuần gió Cung thủ và kỹ năng Hỏa Tinh 1,4× đã vào Unity.

Đã tích hợp **2 nhạc nền + 31 hiệu ứng** và cài đặt native: âm lượng tổng/nhạc/SFX, bật/tắt, mute, tắt âm khi rời app, nghe thử, mặc định và lưu cục bộ. Mở trong trận giữ đúng pause/tốc độ. **44 Edit Mode + 47 Play Mode (91 kiểm thử) đều đạt**. APK hiện hành `builds/Android/VeBinhCoThach-current.apk` (116.4 MB, ARM64/IL2CPP) đã build/xác minh; chưa thử trên điện thoại thật. Tiến trình chơi được giữ nguyên. Xem [hướng dẫn âm thanh/cài đặt](AUDIO-SETTINGS-2026-11-11.md) và `evidence/AudioSettings-2026-11-11/completion.json`.

## Những phần cần hoàn thành

| Mức ưu tiên | Phần còn thiếu | Hiện có | Kết quả cần đạt |
|---|---|---|---|
| Cao — rubric | Deep learning | Công cụ thu/split/train/evaluate và API scaffold. Dataset hiện 0 PNG, không có model train trong ml/models hoặc backend/models | Thu nét vẽ thật, chia dữ liệu theo phiên/người, train CNN cho meteor/wind/barrier/invalid, đánh giá test độc lập, lưu model/nhãn/chỉ số; không tự tạo chỉ số giả |
| Cao — rubric | Nhận dạng trong game | Đã có bảng vẽ native và PNG nét thật; Unity ApiGateway mới có CheckHealth, chưa gọi predict hoặc nối nhãn tới phép | Vẽ ký hiệu → gửi ảnh → model trả nhãn/confidence → chọn phép hợp lệ. Xử lý pause/kết thúc trận, kết quả về muộn và lỗi mạng |
| Cao — rubric | AR cổ vật | Có AR Foundation/ARCore, RelicAR, marker library và dữ liệu ARCore build. Đây chưa là presenter hay bằng chứng tracking thật | Cổ vật đã mở gắn lên thẻ; đổi cổ vật, xử lý mất tracking/quyền camera/thiết bị không hỗ trợ và quay về game; thử thiết bị thật |
| Cao — rubric | Cloud | Backend có /health, /predict, /progress và SQLite, nhưng chưa có luồng Unity predict/save/load hoặc bằng chứng HTTPS public | Deploy API/model đến cloud, Unity gửi/nhận thật, lưu/khôi phục tiến trình đúng profile, xử lý timeout/xung đột và có log tích hợp |
| Cao — rubric | Docker end-to-end | Dockerfile/Compose/volume và bằng chứng API chạy/restart từng đạt; hiện daemon/API local không hoạt động, chưa có trained model | Chạy container có model thật, xác minh health/readiness/predict và tiến trình bền vững qua restart; chứng minh request từ Unity/điện thoại. Không cần cài Docker lại chỉ vì daemon đang tắt |
| Cao — mobile | Thử Android thật | APK build/xác minh đạt, chưa phone-tested | Cài APK, chạm chọn/đặt/nâng cấp/bán, chơi cả bốn map, pause/resume/app background, save/reopen, safe area, FPS/RAM/nhiệt và AR/camera; ghi thiết bị/OS và video |
| Hoàn thiện nộp bài | Tài liệu và demonstration | Có kế hoạch, test log, screenshot, báo cáo build; không tìm thấy video demo trong evidence/outputs | Cập nhật tài liệu khớp bản cuối, hướng dẫn chạy Unity/APK/container/model/cloud/AR, minh chứng tích hợp và video demo theo năm mục rubric |

Cần đồng bộ API trước khi nối cloud: backend `HEROES` vẫn trả định danh `cannon`, còn tướng hiện hành là `hoatinh`; cần chuẩn hóa hoặc có lớp ánh xạ tương thích. Không thay tên các enum/field Cannon cũ trong Unity chỉ vì tên, vì một số vẫn được dùng làm alias và dữ liệu tương thích.

## Hạng mục cần xác nhận hoặc nâng cấp thêm

- Rubric ghi **Unity 2D and 3D**. Game hiện là 2D theo yêu cầu người dùng; cần xác nhận cách đáp ứng phần 3D với giảng viên. AR sprite/library tự nó chưa chứng minh phần 3D. Không tự chuyển gameplay sang 3D.
- Thiên Thạch và Bão Gió hiện tự chọn vị trí theo mục tiêu. Chưa có thao tác tự chọn vùng rồi xác nhận như phương án trong kế hoạch.
- Boss có máu/giáp, thanh máu và bị Kết Giới đẩy lùi; chưa có hành vi nhiều pha riêng. Đây là hướng nâng cấp trong kế hoạch, không phải lỗi của bản tích hợp mới.
- Cân bằng trên điện thoại và trải nghiệm HUD cần đánh giá bằng chơi thử thật; test tự động không thay thế việc này.

## Thứ tự thực hiện đề nghị

1. Âm thanh/cài đặt đã tích hợp. Bắt đầu thu dataset thật sớm và thử âm thanh/cảm ứng trên Android.
2. Bảng vẽ Unity đã có ngày 15/11; tiếp tục huấn luyện/đánh giá model và nối nhận dạng vào ba phép.
3. Nối save/predict client và triển khai API/model bằng Docker lên cloud.
4. Presenter AR cổ vật, thử tracking/camera và toàn bộ luồng trên điện thoại.
5. Cân bằng/hiệu năng, khóa bản build và hoàn thiện video/tài liệu chứng minh rubric.

Không quy đổi checklist này thành điểm hay tỷ lệ hoàn thành tùy ý. Các phần AR, DL, mobile, cloud/Docker cần bằng chứng thực chạy riêng. Theo ảnh rubric, thiếu supporting work có thể bị trừ 20 điểm một lần.

Nguồn: `evidence/AudioSettings-2026-11-11/completion.json`, `evidence/RuntimeUpdate-2026-11-11/completion.json`, `docs/BACKLOG.md`, mã Integration/Gameplay, `backend/app/main.py`, `ml/data`, `ml/models`, `backend/models` và `ar/README.md`. Âm thanh/cài đặt đã được kiểm thử trực tiếp qua Unity MCP. Các phần AR/DL/cloud vẫn cần bằng chứng tích hợp riêng.
