# Vẽ phép không dây — Render và Adafruit IO

Endpoint của game: **https://ve-binh-co-thach-api.onrender.com**.

Điện thoại có Internet → Unity xuất PNG và request ID → Render HTTPS → Python/TensorFlow và model CNN thật → kết quả trả về Unity → kiểm tra ngưỡng/điều kiện trong trận → tung phép. Backend gửi snapshot nhận diện lên Adafruit IO; Adafruit không chạy model và không lưu/khôi phục tiến trình vượt ải trong bản hiện hành. APK cần được build với endpoint này; APK ngày 08/12 dùng localhost chưa tự đổi sang HTTPS.

## Chơi trên điện thoại

Cài [APK HTTPS mới nhất](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/download/game-2026-12-10/VeBinhCoThach.apk) từ [GitHub Releases](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/tag/game-2026-12-10). Đây là build 09/12 được xác minh và phát hành ngày 10/12, đã bỏ cloud tiến trình và cập nhật API Unity. Bật Wi-Fi hoặc dữ liệu di động, mở game rồi vẽ ký hiệu trong trận. Không cần máy tính, Docker tại nhà, cùng Wi-Fi, USB debugging hoặc ADB reverse để nhận diện. Model vẫn chạy trên máy chủ, không phải offline trên điện thoại.

Tam giác → Thiên Thạch; zíc zắc → Bão Gió; tròn → Kết Giới. Sau khoảng 0,65 giây ngừng vẽ, game tự gửi yêu cầu. Đúng ký hiệu, đủ confidence/cooldown và điều kiện mục tiêu thì tung phép/đóng bảng; lỗi hoặc từ chối giữ bảng để vẽ lại. Đóng bảng hoặc vẽ tiếp hủy yêu cầu cũ.

Render Free ngủ khi không dùng. Lần đầu có thể phải chờ khoảng một phút; bảng vẽ hiển thị trạng thái kết nối, chờ `/ready` tối đa 120 giây trước khi gửi ảnh, rồi cho phép tối đa 30 giây cho nhận diện. Đóng bảng để tiếp tục chơi nếu không muốn đợi. Không dùng HTML trang khởi động làm kết quả model.

## Cấu hình dịch vụ hiện hành

| Thuộc tính | Giá trị |
| --- | --- |
| Nền tảng | Render Web Service, Free, Singapore |
| Repository | `phamdangkhoa230305/VeBinhCoThach`, nhánh `main` |
| Root Directory | `backend` |
| Dockerfile | `Dockerfile.hosted` |
| Docker Build Context | `.` tính từ `backend` |
| Health Check Path | `/ready` |
| Bind | `0.0.0.0:$PORT`, một worker |
| Model | `gesture-quickdraw-zigzag-3class-v1`, ba lớp, ngưỡng 0,55 |
| Khóa cloud | Biến môi trường riêng trên Render; không trong Git/APK |

Hai biến riêng: `ADAFRUIT_IO_USERNAME` và `ADAFRUIT_IO_KEY`. Dashboard chỉ theo dõi nhận diện; biến profile cũ không còn được sử dụng. Giữ khóa cục bộ trong `.env.adafruit` cho môi trường local. Khi đổi khóa phải cập nhật riêng cả môi trường Render nếu vẫn dùng.

`backend/Dockerfile.hosted` cài dependency Linux đã khóa từ mạng và chứa model runtime. Dockerfile/Compose local cũ vẫn phục vụ demo localhost; không cần chạy container local khi dùng APK HTTPS. `render.yaml` là cấu hình tái tạo tương đương, các giá trị bí mật nhập riêng; dịch vụ hiện tại đã tạo qua Dashboard, không phải tự động được quản lý bởi Blueprint.

## Giới hạn gói Free và kiểm chứng

SQLite trên Render nằm ở `/tmp/vbc/progress.sqlite3`, không có persistent disk. Dữ liệu và hàng đợi chưa gửi có thể mất khi instance được khởi động lại; save chiến dịch chỉ ở thiết bị; snapshot nhận diện đã gửi tới Adafruit tuân theo thời hạn lưu của nền tảng. Các kết quả nhận diện liên tiếp được gộp giữ bản mới nhất để tuân thủ giới hạn Adafruit, không phải lịch sử đầy đủ từng phép. Có 30 điểm/phút và tối đa 10 feed ở Adafruit Free; ứng dụng hiện hành chỉ sử dụng bốn feed nhận diện, không tạo feed tiến trình.

Kiểm tra dịch vụ và đọc lại đúng request ID trên private feed bằng máy có cấu hình Adafruit cục bộ:

```powershell
cd D:/CNM
. .\tools\Project-Environment.ps1
.\.venv-ml\Scripts\python.exe tools/check_https_backend.py --url https://ve-binh-co-thach-api.onrender.com --require-cloud --verify-adafruit
```

Lệnh gửi ba ảnh ký hiệu kiểm thử tới model thật và tạo dữ liệu nhận diện thật trên cloud. Bỏ `--verify-adafruit` nếu máy không có khóa riêng; `/cloud/status` chỉ xác nhận trạng thái backend, không thay thế đối chiếu private feed.

Khi tự triển khai một URL mới, kiểm tra trước rồi chạy `tools/configure_https_endpoint.py --url https://TEN-MAY-CHU --apply`, import lại ProjectCatalog và build APK. Công cụ từ chối URL HTTP công khai, URL chứa credential và máy chủ không có đúng model. Không thay URL bằng địa chỉ ví dụ trong bản phân phối.

Ngày 09/12/2026: đã xác minh HTTPS thật, ba lớp nhận diện và đọc lại snapshot trên Adafruit; hai Play Mode kiểm thử thật đã tung ba phép và dùng Kết Giới trên ba map còn lại. Kiểm thử Unity không thay thế chơi trên điện thoại hoặc đo AR tracking. Xem [bằng chứng HTTPS](release-evidence/https-2026-12-09.json).

Tài liệu nền tảng: [Render Free](https://render.com/docs/free), [biến môi trường](https://render.com/docs/configure-environment-variables), [health check](https://render.com/docs/health-checks).
