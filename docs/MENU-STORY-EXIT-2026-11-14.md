# Menu, cốt truyện và thoát — 14/11/2026

Đã cập nhật trực tiếp D:/CNM/Unity/VeBinhCoThach bằng Unity MCP.

- Bắt đầu dùng nút vàng riêng. Cốt truyện, Cách chơi, Cài đặt và Thoát dùng cùng khung xanh viền vàng, xếp 2×2.
- Cốt truyện mở sử ký bốn chương theo bốn map. Bấm chương để đọc, Chương tiếp để chuyển; chương cuối có Khép sử ký. Về menu hoặc Escape đóng phần đọc. Xem truyện không mở khóa ải hoặc chọn đội hình.
- Nút chính ghi Thoát. Hộp xác nhận có Ở lại / Thoát. Chỉ xác nhận mới gọi đóng ứng dụng. Android dùng Application.Quit; Unity Editor dừng Play Mode và giữ Editor mở. Cài đặt âm thanh được flush trước yêu cầu thoát.
- Hai khung Nhân vật/Cổ vật trong lâu đài đã kéo gần: bề rộng 350, khoảng trống 120 thay vì 580 trên bố cục 1600×900. Luồng Trở về được giữ.
- Giữ bốn map, bốn tướng, sáu quái, animation đã chốt, audio và chọn đội hình ban đầu trống.

Kiểm thử: 45 Edit Mode + 57 Play Mode, tổng 102, không lỗi hoặc bỏ qua. Đã thử trực tiếp xác nhận Thoát làm Editor dừng Play Mode; kiểm thử tự động dùng callback để tránh tắt test runner. Tài nguyên đã xác minh; tiến trình và âm thanh khớp hash trước kiểm thử.

APK: builds/Android/VeBinhCoThach-current.apk, 137,040,569 byte, ARM64/IL2CPP.
SHA256: f23c9f2c59a70c8ec912f1a4370937ced675050339fc8bf91300057cd04091a6. Build 0 lỗi, 13 cảnh báo; chi tiết ở bằng chứng. Đã kiểm CRC, scene và nguồn đầu vào. Chưa kiểm thử trên điện thoại thật.

Mở Assets/_Project/Scenes/MainMenu.unity rồi Play. Không chạy Generate. Nội dung/bố cục trong ScriptableObjects/MenuStoryContent.asset; runtime MainMenuPanels.cs; installer MainMenuStorySetup.cs. Hình trang trí ở Art/MainMenuStory. Text/nút/bản đồ tương tác là Unity native.

Bằng chứng: evidence/MenuStoryExit-2026-11-14; ảnh menu, bốn chương, xác nhận thoát và kết quả build. Thư viện thiết kế offline vẫn ở outputs; ZIP thiết kế không chứa APK. Cập nhật menu không xác nhận AR tracking, DL hoặc cloud đã hoàn tất.
