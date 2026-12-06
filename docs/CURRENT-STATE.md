# Bản đã chốt hiện hành — 07/12/2026

Đây là mục lục trạng thái hiện tại của repository. Tên revision nguồn animation và các báo cáo có ngày cũ được giữ đúng nguồn gốc; chúng không phải chỉ dẫn quay về bản giao diện/gameplay cũ.

| Hạng mục | Bản đang dùng | Nguồn đối chiếu |
| --- | --- | --- |
| Project | Unity 6000.6.5f1, URP 2D; 10 scene, vào Bootstrap rồi menu | `ProjectSettings/ProjectVersion.txt`, `EditorBuildSettings.asset`, `Assets/_Project/Editor/ProjectWorkspace.cs` trong project Unity |
| Trang chủ/cốt truyện | Bắt đầu, Cốt truyện, Cách chơi, Cài đặt, Thoát; chương 01–04, chương cuối Thoát | `Scripts/Gameplay/MainMenuPanels.cs`, `MenuStoryContent.cs` |
| Chọn ải/lâu đài | Bản đồ tràn nền, bốn ô ải và nhãn thành; mũi tên trở về; Nhân vật/Cổ vật ở lâu đài | `CampaignMapScreen.cs`, `CastleHubScreen.cs` |
| Đội hình | Ban đầu trống, chỉ tướng đã mở; chọn ở dưới, hiện ở trên; trinh sát quái, cột thông tin ải | `HeroSelectionScreen.cs`, cấu hình Levels |
| Trong trận | Tự ra đợt; HUD gọn, cờ/HP thành, ×1/×2 và cài đặt; thanh dưới chỉ đội hình đã chọn | `BattleSession.cs`, `WaveDirector.cs`, `BattleHud.cs` |
| Nâng cấp | Ba cấp sao; bảng gọn nâng cấp/bán, quân mới tự được chọn | `DefenderTower.cs`, UI chiến đấu |
| Kỹ năng riêng | Sau ba đòn thường; cánh gió Cung thủ, Hỏa Tinh 1,4×, Bão Tuyết Xoáy, Lôi Vân phân nhánh | `DefenderTower.cs`, `ArcherTower.cs`, `SelectedMageTower.cs`, `SelectedCombatEffects.cs` |
| Sảnh Vệ Binh | Xem kỹ năng thật, lựa chọn 1/2/3 sao và thông số tương ứng | `HeroHallScreen.cs`, sandbox trình diễn kỹ năng |
| UI/âm thanh | Font Lora và fallback ký hiệu, logo riêng; khung popup thống nhất; cài đặt chung, trong trận thêm Chơi tiếp/Thoát | `RoyalDialogFrame.cs`, `Scripts/Audio/`, thư mục Art/Fonts |
| Vẽ phép | Tam giác/zíc zắc/tròn; tự nhận diện sau 0,65 giây, đúng thì cast/đóng, lỗi giữ bảng; có hồi chiêu | `Integration/GestureRecognition.cs`, UI bảng vẽ |
| Tác dụng phép | Thiên Thạch/Bão Gió toàn map; gió hất tung/chậm; Kết Giới tại thành | `SelectedPlayerSpells.cs` |
| Animation | `consolidated-26-10-6.4`: 52 clip nguồn/147 atlas/2.621 khung, cộng VFX runtime đã chốt | [Animation hiện hành](ANIMATION-HIEN-HANH.md), manifest import |
| Deep Learning | CNN ba lớp, ngưỡng 0,55; notebook lần 2 có output; model gốc và runtime giữ nguyên trọng số | [dl](../dl/README.md), [notebook](../dl/notebook/README.md), [data](../dl/data/README.md) |
| Cloud/Docker | Backend local 18801; Adafruit IO private feeds/dashboard phân tích; không có API inference HTTPS công khai | [API](API.md), [bằng chứng dashboard](release-evidence/adafruit-dashboard.json) |
| Cổ vật/AR | Bốn món theo tiến trình, gallery mới; AR chọn món đã sở hữu, Quét ở dưới, thẻ lâu đài 20 cm | [AR](../ar/README.md), `Scripts/AR/` |

Các tên tệp/ID nội bộ như `cannon`, alias enum và mốc `26-10` có thể được giữ để tương thích serialization, model/save và manifest đã duyệt. Tên hiển thị của quân là Hỏa Tinh; không đổi ID bằng tìm-thay toàn cục hoặc tái import animation chỉ để làm mới tên.

## Hình Unity đã ghi ngày 06/12

Đây là ảnh runtime đã lưu từ các lượt kiểm tra Unity, không phải ảnh mockup mới hoặc một lượt kiểm thử thiết bị mới. Ảnh đội hình/kho dùng profile đã mở bốn tướng/cổ vật để quan sát bố cục; người chơi mới vẫn bị giới hạn theo tiến trình.

![Đội hình và trinh sát trong Unity](images/hero-selection.png)

![Kho cổ vật dùng font và nút hiện hành](images/relic-collection.png)

## Phạm vi đã xác minh và phần còn lại

- Kiểm thử và nguồn bằng chứng được ghi tại [TEST-PLAN](TEST-PLAN.md), [bản 06/12](release-evidence/current-2026-12-06.json), [đợt dọn 07/12](release-evidence/workspace-cleanup.json).
- Cài/khởi chạy APK trên Samsung SM-A146P và bản Windows đã có bằng chứng. Chưa coi đó là kiểm thử Android/AR/cloud toàn luồng hoặc đo hiệu năng hoàn chỉnh.
- Model đạt 98,0667% accuracy trên 4.500 ảnh Quick Draw ba lớp; không phải kết quả mọi nét lạ. Chưa thêm lớp invalid theo quyết định người dùng.
- Ảnh xác nhận cuối của dashboard sau sửa, AR tracking thật, hiệu năng Android và cảnh báo shader Windows vẫn cần theo dõi trong [BACKLOG](BACKLOG.md).
- Git chứa mã, asset runtime, notebook đã chạy, model và báo cáo đã chọn. APK/EXE, data NPY, outputs, archive, môi trường/cache và credential chỉ nằm trên máy theo [quy tắc thư mục](FOLDER-SCOPE.md).
- APK hiện có chưa build lại sau khi bỏ script Editor không dùng; phải đối chiếu fingerprint và build lại trước khi phân phối bản tuyên bố khớp chính xác nguồn đã dọn.

Kiểm tra đồng bộ GitHub ngày 07/12: **39 bài Python và 78 Unity Edit Mode đạt**, đã đối chiếu 1.288 tệp trên nhánh main, model/notebook và các tham chiếu asset. Xem [báo cáo đồng bộ](release-evidence/github-sync.json). Không có lượt build APK hoặc kiểm thử thiết bị mới.
