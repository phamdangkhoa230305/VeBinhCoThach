# Làm việc với Unity MCP — D:/CNM

Project hiện hành: `D:/CNM/Unity/VeBinhCoThach`, Unity `6000.6.5f1`, URP 2D Android. MCP hiện có được giữ nguyên, không cài thêm server hoặc đổi cấu hình Codex/máy.

## Khi Editor đang mở

- Đọc `mcpforunity://project/info`, `mcpforunity://instances` và `mcpforunity://editor/state` trước thao tác. Chọn đúng instance của project này nếu có nhiều Editor.
- Dùng MCP để sửa scene/prefab, refresh, xem console, chạy Edit/Play Mode tests và build. Lưu thay đổi scene trước khi đổi scene hoặc target.
- Sau thay đổi script, chờ compile/domain reload hoàn tất rồi kiểm tra console. Đổi target có thể ngắt kết nối tạm thời; xác minh target sau khi MCP kết nối lại trước khi gửi build.
- Không chạy `Unity.ps1` batch song song với Editor trên cùng project. Launcher đã kiểm tra UnityLockfile và báo lỗi rõ khi project đang mở.
- Bộ khung Editor đặt cache Gradle/temp/Android theo process vào `D:/CNM/.cache`; không thay PATH hoặc biến môi trường User/Machine.

## Mở từ script và chạy batch

```powershell
cd D:/CNM
./tools/Start-Project.ps1
# Nếu chỉ cần Unity:
./tools/Start-Project.ps1 -NoDocker
```

Khi Editor đã đóng:

```powershell
./tools/Unity.ps1 -Task Verify
./tools/Unity.ps1 -Task Tests
./tools/Unity.ps1 -Task PlayTests
./tools/Unity.ps1 -Task BuildAndroid
./tools/Verify-AndroidOffline.ps1
```

`Generate` dựng lại scenes/prefabs/clips. Không dùng để kiểm tra thông thường: có thể thay nội dung scene đã chỉnh. `Verify` kiểm tra danh sách 10 scene và cấu hình runtime đã chốt, không chỉnh metadata sprite hoặc tái tạo scene. Các bước chuẩn hóa foundation cũ chỉ dùng khi chủ động dựng lại.

## Cấu hình được giữ và dọn

Giữ package `com.coplaydev.unity-mcp` và hash Git trong `packages-lock.json`. Giữ URP 2D, Sprite/Animation/Tilemap, Input System, UGUI, Timeline và Test Framework. Thêm AR Foundation/ARCore 6.6.2 và XR Management 4.7.0 cho trưng bày cổ vật.

Gỡ các package Unity AI/Inference, Collab Proxy, tutorial, Pipeline, Visual Scripting, bộ tổng 2D Tooling cùng các importer Aseprite/PSD và SpriteShape chưa dùng. Built-in modules cần cho Unity/MCP được giữ. Xóa trang Welcome và SampleScene sau khi sao lưu. Giữ nguồn/animation hiện hành đã chốt. Không khôi phục các gói animation cũ đã được người dùng yêu cầu xóa; viewer hiện hành là outputs/tong-hop-animation-da-chot-31-10.

Các báo cáo setup ban đầu là lịch sử cục bộ; không hướng dẫn khôi phục template/backup cũ để chạy game. Package hiện hành đối chiếu trực tiếp `Packages/manifest.json`, `packages-lock.json` và inventory dependency.

## Phạm vi kiểm chứng hiện hành

Dự án có 10 scene trong build, bốn map chiến dịch, bốn vệ binh, phép chủ động ba ký hiệu. Tiến trình lưu riêng trên từng máy. Model CNN trên Render HTTPS gửi kết quả nhận diện lên Adafruit; đã bỏ cloud tiến trình. Model local nằm trong backend/models; kiểm thử local cần .venv-ml hoặc Docker có TensorFlow.

APK hiện hành: Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk. BuildCurrentAndroid ghi evidence/Setup/android-build-result.json; tools/record_build_evidence.py xác minh checksum nguồn và APK cùng danh sách scene. Không coi APK foundation cũ là bản hiện hành.

Các con số foundation trong báo cáo cũ là lịch sử. Kiểm thử Editor và kiểm tra môi trường không chứng minh AR tracking, luồng vẽ trên điện thoại hoặc hiệu năng thực tế. Từ 09/12, ProjectCatalog dùng Render HTTPS đã kiểm thử với model/Adafruit thật; Docker localhost là môi trường phát triển riêng. Xem [HTTPS Render](HTTPS-RENDER.md).
