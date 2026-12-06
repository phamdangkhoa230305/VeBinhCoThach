# Chơi trên laptop Windows

Bấm đúp `Choi-Game.lnk` ở gốc D:/CNM. Nút này kiểm tra/mở dịch vụ nhận diện cục bộ rồi chạy bản EXE, không cần mở Unity. Game tự chọn kích thước cửa sổ vừa màn hình; dùng chuột để chọn ải, đặt tướng và vẽ phép.

File game: `Unity/VeBinhCoThach/Builds/Windows/VeBinhCoThach.exe`. Khi di chuyển bản game phải giữ toàn bộ thư mục Windows, gồm VeBinhCoThach_Data, UnityPlayer.dll và các thư mục đi kèm. Không chỉ chép riêng EXE.

Nhận diện vẫn dùng backend/model trên máy tính. Khi dịch vụ chưa chạy, shortcut sẽ thử khởi động bằng môi trường dự án; không cần mở Docker nếu dịch vụ Python này đã hoạt động. Adafruit dùng cấu hình riêng hiện có, không đóng gói khóa vào game. Shortcut phụ thuộc workspace D:/CNM; bản EXE có thể mở riêng để chơi gameplay khi chưa có backend.

ARCore để quét thẻ cổ vật dùng bản Android trên điện thoại hỗ trợ. Windows không được coi là bản ARCore có camera tracking thật.

Log chạy game/launcher: `.cache/game-windows/`. Đây là bản Windows Development để kết nối HTTP loopback tới model hiện hành; không phải máy chủ nhận diện công khai.
