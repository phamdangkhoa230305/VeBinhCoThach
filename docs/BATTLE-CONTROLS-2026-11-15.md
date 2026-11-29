# Thanh đặt tướng và vòng kỹ năng — 15/11/2026

Đã tích hợp vào bốn scene chiến đấu hiện tại trong D:/CNM/Unity/VeBinhCoThach bằng Unity MCP. Không chạy Generate.

- Chạm chân dung tướng rồi chạm bệ trống để đặt ngay. Ví vàng, giới hạn đội hình và khóa tiến trình được kiểm tra trước khi đặt. Chạm lại tướng đang chọn để hủy; bệ đã có quân không bị ghi đè hoặc trừ vàng.
- Thanh chân dung hiển thị đầu và thân trên; vàng chỉ có ký hiệu và số ở giữa phía trên. Không có dòng chú thích chọn tướng/chạm bệ. Nâng cấp, bán và hồi chiêu kỹ năng riêng nằm trong bảng của tướng đã đặt.
- Vòng ba phần dùng hình Thiên Thạch, Bão Gió và Kết Giới đã chốt; cao bằng thanh tướng. Hình nằm trong phần của mình, không đè viền, vạch chia hoặc nút giữa. Không có tên phép và không có ba nút thi triển riêng.
- Một nút Kích hoạt mở vùng vẽ native nhận chuột/cảm ứng, xóa nét và đóng bằng ×/Escape. Tạm dừng khi vẽ, đóng trả lại đúng tốc độ trước đó. Chặn bấm xuyên bản đồ; kết thúc trận đóng bảng mà không tiếp tục trận đã kết thúc.
- GestureStrokeCanvas lưu nét thật và xuất PNG đen trên trắng 512×336. GestureSpellPanel.DrawingCompleted là điểm nối cho bộ nhận diện sau này. **Chưa có kết nối model/predict; không suy luận giả và không tự tung phép từ nét vẽ.** Bảng báo rõ Chưa kết nối nhận diện. Logic ba phép và kỹ năng tự động của bốn tướng vẫn được giữ và kiểm thử.

14 ảnh UI được xuất từ bản đã duyệt, kết hợp text/nút native Unity; không nhúng WebView. BattleDockArt.asset chỉ chứa tài nguyên dùng chung; lựa chọn, ví vàng, nét vẽ và cooldown là trạng thái từng trận. BattleControlsSetup.Apply gắn tài nguyên vào bốn scene đang có và từ chối nếu Editor đang Play/biên dịch hoặc có scene chưa lưu.

## Kiểm tra thực tế

45 Edit Mode + 63 Play Mode = **108 kiểm thử đạt**, không bỏ qua. Kiểm tra trực tiếp EventSystem cho chân dung → bệ, nâng cấp/bán và mọi bệ của bốn map. Có kiểm thử khóa/đội hình/vàng/pause, nét chạm thật và PNG, clear/close, giữ tốc độ, kết thúc trận và không tự tạo phép. Bộ hồi quy bao gồm chiến đấu, kỹ năng, bốn chiến dịch, menu/cốt truyện/cài đặt và save qua store bộ nhớ.

Asset validator đạt: 52 clip, 2621 khung, 147 atlas, bốn map. Hash ảnh map, hình học đường/bệ/cổng, 147 atlas animation, tiến trình và cài đặt khớp trước cập nhật. 14 PNG runtime khớp bản xuất preview.

APK: builds/Android/VeBinhCoThach-current.apk; 154,110,329 byte, ARM64/IL2CPP. SHA256 6134ba7500bf07b79c182eef5683da6b7912829d31d25a8b817ce219556e3501. CRC, scene và đầu vào build đã xác minh. **Chưa thử trên điện thoại thật.** Kết quả này không xác nhận AR tracking, DL được huấn luyện hoặc cloud đã hoàn thành.

Mở Assets/_Project/Scenes/MainMenu.unity rồi Play để đi theo luồng chọn ải/chọn đội hình. Ảnh native: outputs/giao-dien-unity-hien-hanh/index.html. Bằng chứng: evidence/BattleControls-2026-11-15 (Unity tests, ảnh từng map, đặt quân, nâng cấp và vùng vẽ; build và kiểm tra bảo toàn dữ liệu).
