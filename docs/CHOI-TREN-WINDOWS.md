# Chơi trên laptop Windows

Bấm đúp `Choi-Game.lnk` ở gốc D:/CNM. Nút này kiểm tra/mở dịch vụ nhận diện cục bộ rồi chạy bản EXE, không cần mở Unity. Game tự chọn kích thước cửa sổ vừa màn hình; dùng chuột để chọn ải, đặt tướng và vẽ phép.

File game: `Unity/VeBinhCoThach/Builds/Windows/VeBinhCoThach.exe`. Khi di chuyển bản game phải giữ toàn bộ thư mục Windows, gồm VeBinhCoThach_Data, UnityPlayer.dll và các thư mục đi kèm. Không chỉ chép riêng EXE.

`Choi-Game.lnk` và thư mục build Windows không có trong Download ZIP/clone GitHub. Trên máy mới, nhận nguyên bộ build từ tác giả hoặc mở project Unity để build; setup backend theo mục [Chạy nhận diện nét vẽ](../README.md#chạy-nhận-diện-nét-vẽ). Không chép venv từ máy cũ: tạo môi trường Python 3.10 64-bit trên máy mới.

Nhận diện vẫn dùng backend/model trên máy tính. Khi dịch vụ chưa chạy, shortcut sẽ thử khởi động bằng môi trường dự án; không cần mở Docker nếu dịch vụ Python này đã hoạt động. Adafruit dùng cấu hình riêng hiện có, không đóng gói khóa vào game. Shortcut phụ thuộc workspace D:/CNM; bản EXE có thể mở riêng để chơi gameplay khi chưa có backend.

ARCore để quét thẻ cổ vật dùng bản Android trên điện thoại hỗ trợ. Windows không được coi là bản ARCore có camera tracking thật.

Log chạy game/launcher: `.cache/game-windows/`. Đây là bản Windows Development để kết nối HTTP loopback tới model hiện hành; không phải máy chủ nhận diện công khai.

## Bản build ngày 08/12/2026

Bản hiện hành có Chơi lại/Thoát trận kèm xác nhận, các mũi tên trở về căn giữa, AR đã bỏ vòng/bệ trang trí và animation di chuyển mới. Windows đã chạy thử khởi động 20 giây và đối chiếu 363 tệp; đây không phải kiểm thử toàn bộ gameplay trên EXE. APK cũng đã build lại; chỉ giữ gói `Builds/Android/VeBinhCoThach-current.apk` và thư mục `Builds/Windows` trong project. Các bản cài không nằm trong Git; xem [bằng chứng hiện hành](release-evidence/current-2026-12-08.json).

APK Android được phân phối riêng tại [GitHub Releases](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/tag/android-2026-12-08). Đây là cùng tệp đã build, không phải một lần build/kiểm thử thiết bị mới. Lượt dọn 33 tệp kiểm thử/cache bổ sung không thay đổi APK hoặc bộ Windows.
