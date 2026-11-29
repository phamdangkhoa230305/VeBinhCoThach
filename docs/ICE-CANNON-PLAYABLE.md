> Tài liệu lịch sử của bản gameplay trước ngày 26/10. Đội hình/chiến dịch hiện hành xem [FOUR-MAP-CAMPAIGN.md](FOUR-MAP-CAMPAIGN.md).

# Màn Băng và Pháo thủ Thiết Giáp

Project: `D:/CNM/Unity/VeBinhCoThach`. Scene: `Assets/_Project/Scenes/IceBattle.unity`.

## Cách mở và chơi

1. Thắng đủ 6 đợt ở Rừng Cổ Thạch để mở Pháo thủ, Thung Lũng Băng và cổ vật đầu tiên.
2. Vào Thung Lũng Băng. Bắt đầu với **480 vàng, 24 máu thành, 10 bệ**.
3. Chọn bệ trống, chọn **Cung thủ — 90 vàng** hoặc **Pháo thủ — 150 vàng** ở bảng phía trên bên phải, rồi bấm **Đặt quân** ở thanh dưới.
4. Pháo thủ bắn quái mặt đất, đạn rời đúng nòng, theo mục tiêu của lần spawn đó và nổ vùng khi tới nơi. Cung thủ vẫn dùng đánh thường và Liên Xạ Truy Phong đã làm.
5. Tận dụng các bệ quanh điểm nhập hai đường và đoạn chung tới thành. Dành vàng cho Pháo thủ ở vị trí quan trọng và nâng cấp quân khi có đủ phòng tuyến.
6. Bấm bắt đầu từng đợt, dùng tạm dừng / tốc độ ×1, ×2 nếu cần.
7. Thắng **8 đợt / 118 quái** để mở **Băng Lam, Đầm Lầy và Lõi Hỏa Thành**. Đầm Lầy hiện có bản đồ, chưa có gameplay.

Pháo thủ đã mở có thể dùng khi chơi lại màn Rừng. Khóa được kiểm tra cả nút chọn quân và hành vi đặt quân. Không tự cấp mở khóa bằng việc mở thẳng scene Băng trong Editor.

## Pháo thủ

| Cấp | Sát thương đòn thường | Tầm | Chu kỳ | Bán kính nổ | Xuyên giáp thường | Giá nâng tiếp |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 40 | 5,5 | 2,2s | 1,35 | 55% | 140 |
| 2 | 64 | 6,0 | 2,0s | 1,55 | 65% | 200 |
| 3 | 96 | 6,6 | 1,8s | 1,80 | 75% | Tối đa |

Giá đặt 150; bán nhận lại 70% tổng vàng đã đầu tư, làm tròn xuống. Mỗi bệ có một quân. Chỉ số là cấu hình cân bằng đầu để chơi thử, chưa phải cân bằng cuối trên điện thoại.

**Đạn Phá Giáp** tự dùng khi hồi xong và có mục tiêu mặt đất trong tầm:
- Lần đầu sau 5 giây giao chiến; sau khi thi triển, hồi 14 giây giao chiến.
- Một viên đạn gây 220% sát thương đòn thường, **bỏ qua toàn bộ giáp**, bán kính nổ ×1,4.
- Sát thương kỹ năng theo ba cấp: **88 / 141 / 211**, một lần cho mỗi quái trong vùng nổ.
- Giữ animation 12 frame / 2,4 giây; đạn rời nòng tại giây 1,2, ứng với pose giật nòng. VFX 8 frame: 4 bay, 4 nổ.
- Đòn thường không chồng kỹ năng. Nâng cấp giữa đòn áp dụng từ hành động tiếp theo. Tạm dừng giữ nguyên pose, đạn và hồi chiêu; tốc độ ×2 áp dụng đồng bộ.
- Mục tiêu chết trước khi bắn thì chọn lại; đạn đã bay tiếp tục tới vị trí cuối đã biết nếu mục tiêu cũ mất. Object được pool tái dùng không kéo viên đạn cũ sang vị trí mới.
- Nổ có thể trúng các quái mặt đất đang ở trong vùng, kể cả quái mới đi vào vùng đó. Không gây sát thương lặp theo frame.
- Chọn Pháo thủ để xem sát thương, vùng nổ, xuyên giáp và trạng thái/hồi chiêu kỹ năng.

## Quái và hai tuyến đường

| Quái | Máu cơ sở | Tốc độ | Giáp giảm sát thương | Vàng | Sát thương thành |
|---|---:|---:|---:|---:|---:|
| Slime xanh ngọc | 60 | 1,5 | 0% | 14 | 1 |
| Sói | 75 | 2,6 | 0% | 18 | 1 |
| Rùa Đá Giáp | 140 | 1,05 | 60% | 28 | 2 |

Máu tăng theo đợt từ ×1 đến ×2,4. Giảm sát thương được tính sau xuyên giáp; ví dụ Pháo cấp 1 gây 29 sát thương thường lên Rùa giáp 60%, còn kỹ năng gây đủ 88. Cung thủ cấp 1 gây 7 sát thương thường lên cùng loại giáp.

Hai đoạn nguồn từ cổng được nối vào đoạn chung từ nút giao tới cửa thành, không dừng quái ở nút giao. Chiều dài hai tuyến khoảng 20,97 và 26,51 đơn vị. Quái luân phiên qua hai cổng; ưu tiên mục tiêu dựa trên quãng đường còn lại tới thành để không nhầm giữa hai tuyến khác độ dài.

Giữ nguyên toàn bộ ảnh map, vị trí 10 bệ, lâu đài và sprite đã chốt. Chỉ căn hai điểm bắt đầu gameplay tới miệng cổng (tọa độ chuẩn hóa 0,37/0,155 và 0,125/0,758); không chạy Generate.

## Cấu trúc và tiến trình

`BattleSettings` giữ dữ liệu riêng cho ForestBattle / IceBattle; `DefenderTower` cung cấp nâng cấp/bán và trạng thái chung, hai quân có nhịp animation riêng. Quái, tên và đạn pháo dùng pool; runtime state nằm ở từng instance.

Prefab mới: `CannonTower`, `CannonballProjectile`, `Enemy_tortoise`. Hai prefab visual nhân vật/quái gốc được dùng làm nguồn variant, giữ nguyên art.

Save schema 1 cũ vẫn đọc được; các cờ `iceCompleted`, `iceRelic` được bổ sung và ghi khi thắng màn Băng. Không hạ tiến trình người đã mở màn cao hơn. Editor lưu trong `.cache/game/campaign.json`; Android dùng thư mục dữ liệu riêng của ứng dụng.

## Kiểm thử và bằng chứng

**35 kiểm thử đạt: 13 Edit Mode + 22 Play Mode.** Kết quả hiện hành nằm ở `evidence/Gameplay/ice-cannon/editmode.json`, `playmode.json` và `delivery.json`. Có kiểm tra hai tuyến đi tới thành, 10 bệ qua EventSystem, giá/nâng/bán hai quân, khóa mở, nòng pháo đối xứng, nổ vùng một lần, xuyên giáp, pause, mục tiêu tái dùng và hai nhánh thắng/thua.

Bài thử chiến dịch dùng vàng khởi đầu và vàng kiếm được; mở khóa được ghi vào kho trong bộ nhớ, không tạo save thắng giả cho người chơi. `campaign-playtest.json` ghi diễn biến và kết quả thực tế; ảnh `ice-roster.png`, `ice-skill.png` được chụp từ gameplay Unity trong các bài thử này.

APK và fingerprint hiện hành: `evidence/Setup/android-verified-artifact.json`. Chưa thử trên điện thoại thật. Hai màn còn lại, gameplay Băng Lam/Lôi Vũ, ba phép chủ động, AR tracking thiết bị, model DL thật và cloud là phần tiếp theo.
