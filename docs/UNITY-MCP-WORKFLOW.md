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

`Generate` dựng lại scenes/prefabs/clips. Không dùng để kiểm tra thông thường: có thể thay nội dung scene đã chỉnh. `Verify` chuẩn hóa metadata sprite và kiểm tra bộ khung hiện có.

## Cấu hình được giữ và dọn

Giữ package `com.coplaydev.unity-mcp` và hash Git trong `packages-lock.json`. Giữ URP 2D, Sprite/Animation/Tilemap, Input System, UGUI, Timeline và Test Framework. Thêm AR Foundation/ARCore 6.6.2 và XR Management 4.7.0 cho trưng bày cổ vật.

Gỡ các package Unity AI/Inference, Collab Proxy, tutorial, Pipeline, Visual Scripting, bộ tổng 2D Tooling cùng các importer Aseprite/PSD và SpriteShape chưa dùng. Built-in modules cần cho Unity/MCP được giữ. Xóa trang Welcome và SampleScene sau khi sao lưu. Không xóa art đã chốt, history hoặc ZIP animation gốc.

Bản sao project template trước setup: `evidence/Setup/mcp-reconfiguration/project-before-setup.zip`. Thay đổi package được ghi tại `evidence/Setup/mcp-reconfiguration/package-changes.json`.

## Phạm vi còn phải phát triển

8 scene, 10 prefab hình ảnh và 41 clip/372 frame là foundation. Gameplay hoàn chỉnh, UI tương tác đầy đủ, AR tracking trên thiết bị, dataset/model thật và cloud HTTPS vẫn thuộc công việc phát triển. Không dùng kiểm tra môi trường hay APK foundation để tuyên bố các phần này đã hoàn thành.

API localhost `127.0.0.1:18801` dành cho máy phát triển; không phải endpoint cloud/Android. Khi thiếu model, readiness/prediction giữ HTTP 503.
