# Cập nhật thiết kế đã chọn vào Unity — 11/11/2026

Project: D:/CNM/Unity/VeBinhCoThach. Triển khai qua Unity MCP trong Editor đang mở, không chạy batch song song.

## Chọn đội hình

Bốn ô đội hình lớn ở phía trên, danh sách tướng chờ ở phía dưới. Ban đầu cả đội hình và hồ sơ đều chưa có tướng. Xem hồ sơ/quái không tự chọn. Chọn tướng để đưa lên và ẩn khỏi danh sách chờ; giữ thứ tự bấm chọn. Nút × trả tướng xuống danh sách. Chọn đủ bốn người có thông báo danh sách chờ đã hết. Nút Vào trận không hoạt động khi đội hình trống.

Trinh sát quái/boss, gợi ý, khóa tướng, lưu tiến trình, chỉ đặt tướng đã chọn và giữ đội hình khi retry vẫn được kiểm tra. Đổi ải đưa đội hình về trống như bản thiết kế.

## Băng Lam — Bão Tuyết Xoáy

Hiệu ứng số 2 đã chọn được dựng native bằng ba mesh dùng lại: mặt băng, luồng gió sau và luồng gió trước. Tuyết và dải gió có chuyển động liên tục theo thời gian, dừng theo pause; không kéo giãn tạo hình nhân vật. Có shader/material riêng, được tham chiếu từ prefab Băng Lam để đi vào bản Android.

Kỹ năng áp dụng theo vùng tròn 360° quanh tướng, dùng Range của cấp hiện tại (4,6 / 5,3 / 6,1). Tại lúc tung chiêu, những quái còn sống trong vùng được lên lịch nhận sóng theo khoảng cách trong tối đa 0,65 giây; mục tiêu đã chết, đổi lượt spawn hoặc rời khỏi vùng trước lúc sóng chạm tới bị bỏ qua. Gây 2× sát thương thường và đóng băng 1,5 giây, giữ nhịp/cooldown vốn có; không còn kiểm tra hình nón ở phía trước. Bao gồm quái bay và boss khi ở trong vùng.

Dùng clip đóng băng hiện hành với mốc mẫu ổn định. Kiểm tra hình thực tế đã phát hiện Slime/Sói/Rùa có hai bộ phát cùng ghi vào một SpriteRenderer. Các bộ cũ đã được tắt trên ba prefab; BattleActorView cũng bảo đảm chỉ player hiện hành ghi vào renderer. Không xóa atlas hoặc tạo lại animation đã bỏ.

## Cung thủ

Cánh gió giữ mức lớn hơn 25% đã chọn, cùng điểm gắn, nhịp bay và nhịp tan. APK mới đã có thay đổi kích thước đó cùng giao diện và băng.

## Kiểm chứng

Bằng chứng tại evidence/ApprovedIntegration-2026-11-11: ảnh native, kiểm thử riêng và toàn bộ Edit/Play Mode, đối chiếu save, báo cáo/xác minh APK. Xem completion.json để biết kết quả cuối thực tế. APK kiểm tra là builds/Android/VeBinhCoThach-current.apk. Không dùng ảnh HTML làm bằng chứng chức năng Unity và chưa tuyên bố thử trên điện thoại thật.

Đã đưa vào Unity **bố cục chọn tướng mới**, **Bão Tuyết Xoáy 360° của Băng Lam**, và **cánh gió Cung thủ lớn hơn 25%**. **96/96 kiểm thử đạt** (45 Edit Mode, 51 Play Mode). APK `builds/Android/VeBinhCoThach-current.apk` (116.6 MB) đã build/xác minh. Chưa thử trên điện thoại thật. Tiến trình chơi giữ nguyên. Tùy chọn âm thanh hiện tại được giữ, không đặt lại mặc định.

SHA-256 APK: `de7bd0175787e7e23302261b5ddc6e62529c5ccf0498fe90fb5db068df0059a4`. Đối chiếu 906 file đầu vào build; dữ liệu Unity sinh khi build được giữ nguyên và chỉ chuẩn hóa trong bộ nhớ để so sánh.
