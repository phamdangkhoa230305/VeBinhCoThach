# AR cổ vật — cập nhật 07/12/2026

Đã triển khai trong project Unity hiện hành. Phần trưng bày dùng sprite/animation 2D đã chốt đặt trong không gian AR; không phải mô hình cổ vật 3D.

## Cách dùng trên Android

1. Cài D:/CNM/Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk trên điện thoại hỗ trợ ARCore.
2. Vượt ít nhất một ải để sở hữu cổ vật. Từ chọn ải → lâu đài → Cổ vật → chọn món đã mở → Xem cổ vật AR.
3. Chấp nhận quyền camera. Nếu thiết bị yêu cầu, cài/cập nhật Google Play Services for AR.
4. In nguyên ảnh [thẻ lâu đài](markers/castle-marker.png), rộng chính xác 20 cm, cao theo tỷ lệ khoảng 11,26 cm; không crop, không méo. Đặt phẳng, đủ sáng, tránh lóa; đưa toàn bộ thẻ vào camera.
5. Cổ vật xuất hiện nổi trên thẻ, dùng animation hiện hành. Chọn món đã sở hữu trong thanh dưới để đổi; nút Quét nằm dưới danh sách và căn giữa. Nút mũi tên trở về dùng cùng kiểu với các màn khác. Món khóa không chọn được.
6. Khi mất tracking/che thẻ hoặc ứng dụng xuống nền, cổ vật ẩn. Khi quét lại thẻ, cổ vật đã chọn được phục hồi. Trở về kho giữ lựa chọn; không cấp phần thưởng hay ghi tiến trình từ AR.

## Xử lý lỗi

- Từ chối camera: có thông báo, trở về vẫn dùng game được; cho phép camera trong cài đặt ứng dụng rồi bấm Quét.
- Thiết bị không hỗ trợ ARCore: có thông báo, dùng kho cổ vật thông thường.
- Cần dịch vụ AR: có thông báo, thử lại sau khi cài/cập nhật.
- Chưa có cổ vật: chỉ xem trạng thái khóa, không khởi động camera để quét.
- Editor không được coi là camera AR thật; màn hình nói rõ giới hạn, không tạo tracking giả.

## Cài đặt kỹ thuật

AR Foundation/ARCore 6.6.2; ARCore vẫn optional. RelicAR có session/camera/image manager được bật sau bước quyền và availability. Dùng trackablesChanged mới để nhận added/updated/removed; chỉ chấp nhận castle-marker có trạng thái Tracking.

Camera có TrackedPoseDriver và AR Input Manager, với binding XR/HandheldAR position/rotation/tracking state. Camera AR chọn Universal Renderer có ARBackgroundRendererFeature; renderer mặc định của menu/map vẫn là Renderer2D index 0. Sprite và vòng ánh sáng dùng URP unlit.

Mã nằm tại Assets/_Project/Scripts/AR. Menu Editor Ve Binh > AR > Install relic presentation chỉ cài scene AR, không Generate foundation. Có nút AR trong CastleHubScreen.

## Bằng chứng và phần chưa xác minh

Xem D:/CNM/archive/evidence/RelicAR-2026-11-28. Công cụ arcoreimg eval-img chấm marker 80/100; đây là điểm đặc trưng ảnh, không phải accuracy/tracking thành công. Bài kiểm tra presenter dùng pose trong bộ kiểm thử, không phải camera thiết bị.

APK đã build/xác minh; kiểm thử Edit/Play Mode và ảnh native đã ghi. Ở mốc tích hợp AR 28/11 chưa có điện thoại kết nối; APK sau đó đã được cài và khởi chạy trên Samsung SM-A146P ngày 06/12, nhưng việc cài/khởi chạy không chứng minh tracking. Chưa xác minh camera permission thực tế, cài dịch vụ AR, tracking/mất tracking, background/resume, hiệu năng hoặc trải nghiệm trên Android thật. Chỉ sau bước đó mới có bằng chứng demo AR hoàn chỉnh theo rubric.
