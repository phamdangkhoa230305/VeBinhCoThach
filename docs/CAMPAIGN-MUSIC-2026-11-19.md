# Nhạc nền đã chọn — 19/11/2026

Đã nhập năm bài người dùng cung cấp trong Downloads/sounds/sounds vào Unity và bản nghe thử hiện hành.

| Nơi phát | File Unity | Thời lượng |
|---|---|---|
| Trang chủ và các màn menu | 01-menu.mp3 | 3:24 |
| Rừng Cổ Thạch | 02-forest.mp3 | 3:02 |
| Thung Lũng Băng | 03-ice.mp3 | 3:16 |
| Đầm Lầy U Ám | 04-swamp.mp3 | 3:42 |
| Pháo Đài Hắc Ám | 05-fortress.mp3 | 3:35 |

File game: D:/CNM/Unity/VeBinhCoThach/Assets/_Project/Audio/Music/Campaign.
Nghe thử: D:/CNM/outputs/am-thanh/index.html.
APK: D:/CNM/builds/Android/VeBinhCoThach-current.apk.

MP3 nguồn được giữ nguyên; riêng map3.damLay.mp4 được tách âm thanh thành MP3 192 kbps. Không chép video vào game. Không đổi tốc độ hay cao độ nhạc. Các bài lặp toàn bộ; chưa biên tập điểm nối thành loop liền mạch.

Catalog có năm clip riêng, streaming Vorbis stereo, không preload toàn bài. Mỗi map lấy đúng bài theo cấp 1–4; menu giữ một bài qua các scene menu. Chuyển bài crossfade 0,65 giây. Giữ 31 SFX, âm lượng, tắt âm và lưu cài đặt hiện có. Hai WAV cũ chỉ là dự phòng trong catalog; manifest audio-assets.json gốc của Unity mô tả bộ DSP trước đây. Manifest của bản nghe thử đã tách rõ nhạc người dùng cung cấp và SFX tổng hợp.

18 kiểm thử âm thanh đạt (10 Edit Mode, 8 Play Mode), bao gồm định tuyến cả bốn map, trở về menu, loop/pitch, crossfade và âm lượng. Trang nghe thử offline phát được đủ năm bài. APK Android build thành công, kiểm tra CRC, ARM64 IL2CPP và các scene. Bằng chứng: D:/CNM/evidence/CampaignMusic-2026-11-19. Animation, cấu hình map và save được đối chiếu SHA-256. Chưa nghe thử trên điện thoại thật.
