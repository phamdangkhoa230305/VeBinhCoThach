# Bản đã chốt hiện hành — 10/12/2026

Đây là mục lục trạng thái hiện tại của repository. Tên revision nguồn animation và các báo cáo có ngày cũ được giữ đúng nguồn gốc; chúng không phải chỉ dẫn quay về bản giao diện/gameplay cũ.

| Hạng mục | Bản đang dùng | Nguồn đối chiếu |
| --- | --- | --- |
| Project | Unity 6000.6.5f1, URP 2D; 10 scene, vào Bootstrap rồi menu | `ProjectSettings/ProjectVersion.txt`, `EditorBuildSettings.asset`, `Assets/_Project/Editor/ProjectWorkspace.cs` trong project Unity |
| Trang chủ/cốt truyện | Bắt đầu, Cốt truyện, Cách chơi, Cài đặt, Thoát; chương 01–04, chương cuối Thoát | `Scripts/Gameplay/MainMenuPanels.cs`, `MenuStoryContent.cs` |
| Chọn ải/lâu đài | Bản đồ tràn nền, bốn ô ải và nhãn thành; mũi tên trở về căn giữa; Nhân vật/Cổ vật ở lâu đài | `CampaignMapScreen.cs`, `CastleHubScreen.cs` |
| Đội hình | Ban đầu trống, chỉ tướng đã mở; chọn ở dưới, hiện ở trên; trinh sát quái, cột thông tin ải | `HeroSelectionScreen.cs`, cấu hình Levels |
| Trong trận | Tự ra đợt; HUD gọn, cờ/HP thành, ×1/×2 và cài đặt; thanh dưới chỉ đội hình đã chọn | `BattleSession.cs`, `WaveDirector.cs`, `BattleHud.cs` |
| Nâng cấp | Ba cấp sao; bảng gọn nâng cấp/bán, quân mới tự được chọn | `DefenderTower.cs`, UI chiến đấu |
| Kỹ năng riêng | Sau ba đòn thường; cánh gió Cung thủ, Hỏa Tinh 1,4×, Bão Tuyết Xoáy, Lôi Vân phân nhánh | `DefenderTower.cs`, `ArcherTower.cs`, `SelectedMageTower.cs`, `SelectedCombatEffects.cs` |
| Sảnh Vệ Binh | Xem kỹ năng thật, lựa chọn 1/2/3 sao và thông số tương ứng | `HeroHallScreen.cs`, sandbox trình diễn kỹ năng |
| UI/âm thanh | Font Lora và fallback ký hiệu, logo riêng; khung popup thống nhất; cài đặt chung, trong trận có Chơi tiếp/Chơi lại/Thoát; Chơi lại và Thoát đều cần Hủy/Xác nhận | `RoyalDialogFrame.cs`, `Scripts/Audio/`, thư mục Art/Fonts |
| Vẽ phép | Tam giác/zíc zắc/tròn; tự nhận diện sau 0,65 giây, đúng thì cast/đóng, lỗi giữ bảng; có hồi chiêu | `Integration/GestureRecognition.cs`, UI bảng vẽ |
| Tác dụng phép | Thiên Thạch/Bão Gió toàn map; gió hất tung/chậm; Kết Giới tại thành | `SelectedPlayerSpells.cs` |
| Animation | `consolidated-26-10-6.4`: 52 clip nguồn/147 atlas/2.621 khung, cộng VFX runtime đã chốt | [Animation hiện hành](ANIMATION-HIEN-HANH.md), manifest import |
| Deep Learning | CNN ba lớp, ngưỡng 0,55; notebook lần 2 có output; model gốc và runtime giữ nguyên trọng số | [dl](../dl/README.md), [notebook](../dl/notebook/README.md), [data](../dl/data/README.md) |
| Tiến trình | Chỉ lưu trên từng thiết bị; đã bỏ cloud campaign và bộ chọn thiết bị | `CampaignProgress.cs`, [API](API.md) |
| Cloud/Docker | Render Free HTTPS nhận diện thật, ghi nhận diện lên Adafruit; Docker local 18801 vẫn dùng riêng cho phát triển | [HTTPS Render](HTTPS-RENDER.md), [API](API.md) |
| Cổ vật/AR | Bốn món theo tiến trình, gallery mới; AR chọn món đã sở hữu, Quét ở dưới, đã bỏ vòng/bệ trang trí, thẻ lâu đài 20 cm | [AR](../ar/README.md), `Scripts/AR/` |

Các tên tệp/ID nội bộ như `cannon`, alias enum và mốc `26-10` có thể được giữ để tương thích serialization, model/save và manifest đã duyệt. Tên hiển thị của quân là Hỏa Tinh; không đổi ID bằng tìm-thay toàn cục hoặc tái import animation chỉ để làm mới tên.

## Ảnh giao diện hiện hành — 08/12/2026

Ảnh dưới được chụp trực tiếp từ mã hiện hành trong Unity. Profile minh họa đã mở bốn vệ binh/cổ vật; người chơi mới vẫn bị giới hạn theo tiến trình. Ảnh AR là chế độ xem trước trong Editor, không chứng minh tracking camera thật.

![Chọn ải và nút trở về căn giữa](images/campaign-map.png)

![Đội hình và trinh sát](images/hero-selection.png)

![Sảnh xem kỹ năng và cấp sao](images/hero-hall.png)

![Cài đặt có nút Chơi lại](images/battle-settings.png)

![Xác nhận Chơi lại](images/retry-confirmation.png)

![Kho cổ vật](images/relic-collection.png)

![AR cổ vật đã bỏ vòng/bệ trang trí](images/relic-ar.png)

## Phạm vi đã xác minh và phần còn lại

- Rà soát ngày 09/12: 60 Python, 81 Edit Mode và toàn bộ 152 Play Mode đạt. Sau sửa API âm thanh/quyền camera và setup: 61 Python, 81 Edit Mode và 19 Play Mode liên quan đạt; không cộng hai lượt thành một bộ. Xem [bản cập nhật và build](release-evidence/project-update-2026-12-09.json).
- Cài/khởi chạy APK trên Samsung SM-A146P và bản Windows đã có bằng chứng. Chưa coi đó là kiểm thử Android/AR/cloud toàn luồng hoặc đo hiệu năng hoàn chỉnh.
- Model đạt 98,0667% accuracy trên 4.500 ảnh Quick Draw ba lớp; không phải kết quả mọi nét lạ. Chưa thêm lớp invalid theo quyết định người dùng.
- Dashboard ngày 09/12 đã đối chiếu trực tiếp: sáu ô nhận diện, không còn ô vượt ải; biểu đồ/ngưỡng 55% được giữ. AR tracking thật, hiệu năng Android và cảnh báo shader Windows vẫn cần theo dõi trong [BACKLOG](BACKLOG.md).
- Cây mã nguồn Git chứa mã, asset runtime, notebook đã chạy, model và báo cáo đã chọn. APK/EXE, data NPY, outputs, archive, môi trường/cache và credential được bỏ qua theo [quy tắc thư mục](FOLDER-SCOPE.md). APK build 09/12, phát hành 10/12 có [link tải GitHub Releases](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/download/game-2026-12-10/VeBinhCoThach.apk), khoảng 167 MB, không cần đăng nhập; Windows hiện đã build lại dùng Render HTTPS; bộ 08/12 là lịch sử. Xem [bản cập nhật mới](release-evidence/project-update-2026-12-09.json).
- APK và Windows đã build lại ngày 08/12, đều 0 lỗi build. APK đã xác minh chữ ký/checksum/ARM64/IL2CPP/10 scene; Windows đã đối chiếu 363 tệp và chạy thử khởi động 20 giây. Fingerprint APK vẫn khớp sau dọn cache AR. Chưa cài lại APK hoặc kiểm thử AR thật trong lượt này.

Các báo cáo có ngày trước được giữ trong lịch sử Git và `release-evidence`; không dùng chúng để suy ra bản cài hiện tại. Mã nguồn, model, tài nguyên và ảnh giao diện hiện hành phải được đối chiếu cùng commit trên nhánh `main`.

Ngày 09/12 đã build APK HTTPS mới: 0 lỗi, 15 cảnh báo; xác minh chữ ký v2, fingerprint nguồn, ARM64/IL2CPP, 10 scene và URL Render bên trong APK. Đã kiểm thử model/Adafruit thật qua HTTPS và hai bài Play Mode trên bốn map. Người dùng chọn cài APK sau; chưa có lượt điện thoại không dây hoặc AR mới. Xem [báo cáo HTTPS](release-evidence/https-2026-12-09.json).

## Bổ sung sau phát hành APK và dọn tệp trùng

APK trong release `android-2026-12-08` có checksum giống bản build đã kiểm tra; không có build mới khi tạo link tải. Lượt dọn bổ sung gỡ 33 tệp / 56.313.438 byte, chỉ gồm ảnh kiểm thử trùng, bytecode mồ côi và tệp tạm. 1.303 tệp Git cùng 388 tệp bảo vệ bổ sung không đổi; 27 kiểm thử backend và kiểm tra tài nguyên đạt. Không chạy lại Unity trong lượt này. Xem [publication-2026-12-08.json](release-evidence/publication-2026-12-08.json).

Hướng dẫn máy mới phân biệt Python trực tiếp, Docker local và Render HTTPS. `Setup-Workspace.ps1 -Online` hiện kiểm tra Python 3.10 x64 và tải wheel Linux bằng `Fetch-DockerDependencies.ps1` trước khi build Docker; `-SkipDocker` bỏ bước Docker. Đã thử tải theo lock, build Docker không cache và ba ký hiệu qua model thật trên máy hiện tại; chưa có lượt setup đầy đủ trên một máy Windows mới hoàn toàn. ADB reverse chỉ dành cho bản development dùng loopback.

## Đối chiếu ngày 10/12/2026

Bản phân phối mới nhất: [Android và Windows](https://github.com/phamdangkhoa230305/VeBinhCoThach/releases/tag/game-2026-12-10); các release 08/12 và HTTPS đầu 09/12 là lịch sử. Source game/model không đổi trong lượt dọn; 61 Python và kiểm tra tài nguyên đạt, 1.681 tệp quan trọng giữ nguyên checksum. Xem [báo cáo dọn](release-evidence/cleanup-2026-12-10.json). Theo xác nhận của tác giả, phạm vi Unity chỉ cần 2D; phần còn thiếu chủ yếu là AR tracking thiết bị thật, kiểm thử APK mới đầy đủ và video demo. Xem [rubric](RUBRIC.md).
