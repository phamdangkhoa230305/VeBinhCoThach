# Âm thanh và cài đặt — 11/11/2026

Đã tích hợp trực tiếp vào project `D:/CNM/Unity/VeBinhCoThach`. Đây là tính năng native Unity UGUI/AudioSource, không phụ thuộc bản HTML, API, mạng hoặc đường dẫn localhost.

## Sử dụng

Trong menu chính, bấm **Cài đặt**. Ở chọn ải, chọn đội hình và trong trận, bấm bánh răng phía trên. Có ba thanh âm lượng tổng/nhạc/hiệu ứng; bật nhạc, bật hiệu ứng, tắt toàn bộ, tắt âm khi rời ứng dụng; nghe thử và khôi phục mặc định. Thay đổi áp dụng ngay, lưu sau 0,25 giây hoặc lúc đóng bảng/rời ứng dụng. Tắt âm không làm mất mức âm lượng đã chọn.

Mở bảng trong trận sẽ tạm dừng. Đóng lại trả về đúng trạng thái trước đó, kể cả tốc độ ×2 hoặc trận vốn đã tạm dừng. Trong bảng có thể dùng chuột/chạm, phím điều hướng và Escape để đóng. Bảng chặn thao tác vào giao diện phía sau.

## Nội dung âm thanh

- Hai bản nhạc fantasy không lời riêng cho menu và trận đấu, lặp hơn 43/34 giây, chuyển nhạc nhẹ 0,65 giây. Các màn menu giữ cùng một bản đang phát.
- 31 hiệu ứng: nút bấm/quay lại/từ chối, đặt/nâng/bán quân, tên gió và va chạm, cầu lửa/tụ lửa/nổ, băng và gió băng, sét/tụ mây/sét đánh, quái chết, boss xuất hiện/chết, thành trúng đòn, đợt quái, ba phép chủ động, chặn kết giới, thắng/thua.
- Âm bắn và va chạm dùng sự kiện release/hit của gameplay; âm không được phát lại theo từng khung animation. Tên thường và tên kỹ năng cùng họ âm thanh. Hỏa Tinh, Băng Lam, Lôi Vũ có âm riêng.
- Tối đa 12 voice hiệu ứng, có khoảng cách phát tối thiểu và ưu tiên cho UI/boss/thắng–thua. Khi pause, dừng hiệu ứng chiến đấu và hạ nhạc; tốc độ ×2 không tăng pitch nhạc/hiệu ứng.
- Nhạc nhập dạng Vorbis streaming stereo, SFX giải nén sẵn mono. 33 file nguồn WAV 44,1 kHz; dữ liệu nguồn khoảng 16,2 MB, bản Android được Unity nén.

Đây là bản nhạc/hiệu ứng tổng hợp bằng DSP, soạn và tạo ngay trong workspace bằng `tools/generate_game_audio.py`, không lấy mẫu từ thư viện bên ngoài. Hòa âm, giai điệu, seed, mức peak/RMS, biên lặp và SHA-256 của từng file nằm trong `Assets/_Project/Audio/audio-assets.json`. Không mô tả các nhạc cụ tổng hợp này như bản thu nhạc cụ thật.

## Lưu trữ và mã

- Editor: `D:/CNM/.cache/game/audio-settings.json`.
- Android: `Application.persistentDataPath/audio-settings.json`.
- File âm thanh tách riêng `campaign.json`; không sử dụng PlayerPrefs, registry hoặc cấu hình âm thanh hệ thống.
- Dữ liệu hỏng/schema không hỗ trợ: dùng mặc định trong phiên, không ghi đè file chỉ vì đọc. Khi người chơi chỉnh/lưu mới ghi cấu hình bằng file tạm và thay thế nguyên tử. Nếu không lưu được, UI báo lỗi và thử lại.
- `Scripts/Audio/GameAudio.cs`: service bền qua scene, hai nguồn nhạc, pool SFX và mix.
- `AudioSettingsPanel.cs`: modal native, safe area, pause/focus và điều khiển.
- `AudioSettingsData.cs`: schema và lưu JSON; `GameAudioCatalog.asset`: cấu hình clip/gain/ưu tiên bất biến trong runtime.
- Mỗi scene có `AudioSceneEntry`/`AudioSettingsAccess`; không tạo nhiều service khi chuyển màn.
- Công cụ Editor `Ve Binh > Audio > Install audio and settings` có thể nối lại catalog/scene sau khi đã lưu scene và thoát Play Mode. Không chạy lại Generate foundation để cập nhật âm thanh.

## Xác minh

Bằng chứng của lần này: `evidence/AudioSettings-2026-11-11/`, gồm kết quả Unity tests, ảnh bảng cài đặt, so sánh save, báo cáo build và xác minh APK. Bản APK phát hành kiểm tra là `builds/Android/VeBinhCoThach-current.apk`.

Chưa thử loa/tai nghe, cuộc gọi/khóa màn hình, mức âm lượng cảm nhận và độ trễ trên điện thoại Android thật. Kiểm thử Editor/build không thay thế các bước này.

Kết quả cuối: **91/91 kiểm thử đạt** (44 Edit Mode, 47 Play Mode), 0 failed/skipped. APK 116.4 MB; SHA-256 `fd3d1e9726344c88cf872a401b5581a9fca12ee27715d08bde184d4bb1678888`. 895 tệp đầu vào build đã được đối chiếu; dữ liệu build phát sinh nếu có chỉ được xác minh bằng phép so sánh trong bộ nhớ, không xóa dữ liệu AR/preload. Tiến trình người chơi không đổi. Xem `completion.json` và `android-verified.json` trong thư mục bằng chứng.
