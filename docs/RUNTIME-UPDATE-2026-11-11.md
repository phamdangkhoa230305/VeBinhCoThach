# Cập nhật Unity — chọn đội hình, cánh gió và kỹ năng Hỏa Tinh

Project: `D:/CNM/Unity/VeBinhCoThach`. Cập nhật trực tiếp bằng Unity MCP; không tạo project mới, không thay ảnh map hoặc tiến trình của người chơi.

## Luồng chơi

Mở scene `Assets/_Project/Scenes/MainMenu.unity` và Play: **Bắt đầu → chọn ải đã mở → chọn đội hình → Vào trận**. Tướng chỉ xuất hiện trong ô đội hình sau khi bấm Chọn tướng; chưa có ai thì không vào trận được. Xem hồ sơ hoặc gợi ý quái không tự chọn nhân vật.

- `HeroSelect` là scene native UGUI, đã thêm vào Build Settings (tổng 9 scene).
- Quái/boss lấy từ các nhóm thật trong `BattleSettings.Waves`. Bốn ải có 2/3/5/7 mục trinh sát; ải cuối tách Rắn thường và Xà Vương. Bảng chi tiết có máu cơ bản, giáp, tốc độ, đợt xuất hiện và gợi ý tướng đã mở.
- Tướng mở theo save thật, kể cả khi chơi lại ải cũ. Gợi ý là chiến thuật, không thêm hệ số sát thương nguyên tố mới.
- Chỉ các tướng đã chọn được phép đặt trong trận; kiểm tra cả ở HUD và `BattleSession.TryBuildSelected`, không chỉ ẩn nút.
- Chơi lại giữ đội hình đã xác nhận; sang ải tiếp theo quay về chọn đội hình trống. Không ghi đội hình hoặc tiến trình thử vào campaign save thật.
- Mở riêng scene battle trong Editor vẫn cho kiểm thử các quân đã mở khi không có loadout xác nhận; luồng chiến dịch của người chơi luôn qua `HeroSelect`.

## Animation đã nối vào runtime

- Cung thủ: PNG cánh thuần luồng gió `wind-currents-2`, giữ nguyên byte và alpha từ bản đã chọn. Hai SpriteRenderer nằm sau thân, theo đúng độ cao clip bay; mở khi lên, tan khi hạ xuống, dừng theo pause. Không có lông và không kéo giãn người.
- Hỏa Tinh / Hỏa Linh: chỉ tốc độ kỹ năng là **1,4×**. Động tác còn khoảng **2,21 giây**, phóng cầu ở **1,23 giây**. Animation và sát thương dùng cùng một đồng hồ; đạn bay giữ thời gian riêng. Đứng chờ, đánh thường và kỹ năng của Băng Lam/Lôi Vũ giữ nguyên.
- Atlas/timeline nguồn `consolidated-26-10-6.4` giữ nguyên: 52 clip nguồn, 147 atlas. Tốc độ là cấu hình trên prefab Hỏa Tinh; cánh là asset bổ sung ở `Art/CombatEffects`.
- Sửa tên Pháo thủ còn sót trong hướng dẫn Unity thành Hỏa Tinh.

## Chỗ chỉnh sửa

`Scripts/Gameplay/HeroSelectionModel.cs`, `HeroSelectionScreen.cs`, `RosterIdleImage.cs`, `ArcherWindWings.cs`; `BattleSession`, `BattleHud`, `SelectedMageTower`, `Core/SceneLink`. Scene/prefab cài qua `Editor/SelectedRuntimeUpdate.cs`; chỉ chạy Install khi có chủ đích dựng lại scene chọn tướng, không chạy Generate foundation.

Kiểm thử và ảnh Unity thực tế nằm trong `evidence/RuntimeUpdate-2026-11-11`. **Kết quả cuối: 36/36 Edit Mode và 40/40 Play Mode đạt.** APK `builds/Android/VeBinhCoThach-current.apk` (114.791.867 byte) build thành công, 0 lỗi/3 cảnh báo, ARM64/IL2CPP, CRC và scene chọn tướng/bốn map đã xác minh; chưa thử trên điện thoại. Save thật giữ nguyên. Chi tiết tại `completion.json`. AR, model deep learning, cloud và âm thanh không thuộc bản cập nhật này; kiểm thử điện thoại thật vẫn cần làm.

## Đối chiếu nguồn APK

`tools/verify_current_build.py` đối chiếu 801 tệp đầu vào: 799 khớp từng byte; 2 tệp có trường do Unity sinh khi build (ARCore image-library data và preload Input System/XR/ARCore shader). Khi chỉ chuẩn hóa các trường đó trong bộ nhớ để so sánh, hash trở lại đúng bản trước build. Không xóa/sửa dữ liệu phát sinh trong project. Danh sách/hashes ở `build-generated-metadata.json`; bản ghi trước build được giữ nguyên. Bộ mã/timeline/source assets thực sự dùng cho các cập nhật đã kiểm thử không đổi trong build.
