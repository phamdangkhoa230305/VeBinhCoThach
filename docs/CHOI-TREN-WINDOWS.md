# Chơi trên laptop Windows

Bấm đúp `Choi-Game.lnk` ở gốc D:/CNM hoặc mở `Unity/VeBinhCoThach/Builds/Windows/VeBinhCoThach.exe`. Bản mới dùng Internet tới Render HTTPS để nhận diện vẽ phép, không cần mở Unity, Docker hoặc backend trên laptop. Render Free có thể mất khoảng một phút khởi động; game có bước chờ máy chủ.

Khi chuyển game sang máy khác, gửi nguyên thư mục `Windows`, gồm EXE, `VeBinhCoThach_Data`, `UnityPlayer.dll`, các thư mục runtime và `build-info.json`; không tách riêng EXE. Bộ build và shortcut không nằm trong bản clone/Download ZIP mã nguồn GitHub. Có thể tải [Windows ZIP tại Releases](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/download/game-2026-12-10/VeBinhCoThach-Windows.zip), giải nén nguyên bộ rồi chạy EXE; bản phát hành bỏ riêng dữ liệu debug `BackUpThisFolder`, giữ đủ runtime/DLL.

Launcher đọc endpoint từ `build-info.json` do bước build tạo. Bản HTTPS không tự mở backend local. Nếu nhận bộ development cũ không có receipt này, launcher vẫn hỗ trợ cách cũ: khởi động nhận diện localhost bằng môi trường Python của dự án. Receipt mô tả bản build, không đổi endpoint đã đóng gói trong game.

Nhận diện chạy trên Render và gửi kết quả lên Adafruit. Khóa cloud chỉ nằm trên máy chủ, không đóng gói vào game. Tiến trình, tướng và cổ vật lưu riêng trên từng máy; đã bỏ đồng bộ vượt ải lên Adafruit.

Log của shortcut ở `.cache/game-windows/`. Windows giữ bố trí cửa sổ đã chốt. ARCore quét thẻ cổ vật cần bản Android và điện thoại hỗ trợ ARCore; Windows không phải bản tracking ARCore thật.

## Kiểm chứng

Xem [bằng chứng build mới](release-evidence/project-update-2026-12-09.json). Kiểm tra khởi động Windows không thay thế một lượt chơi đầy đủ trên EXE. Bản cũ 08/12 và lần kiểm thử 363 tệp/20 giây được giữ trong báo cáo lịch sử [08/12](release-evidence/current-2026-12-08.json).
