# VỆ BINH CỔ THẠCH — KẾ HOẠCH ĐẦY ĐỦ TRONG 14 NGÀY

> Cập nhật quyết định 30/11/2026: nền tảng cloud đã chốt là **Adafruit IO**. Phần yêu cầu chọn provider bên dưới là kế hoạch ban đầu; xem docs/DECISIONS.md. Chưa có bằng chứng kết nối Adafruit IO thực tế.

Ngày lập: 23/10/2026. Nguồn yêu cầu: ảnh rubric do người dùng cung cấp và các thiết kế đã chọn trong cuộc trò chuyện.

Điều kiện: một người thực hiện, còn hai tuần; giữ đầy đủ chức năng và yêu cầu hình thức đẹp. Đây là kế hoạch triển khai, không phải xác nhận các chức năng đã được lập trình. Ngày 1 là ngày bắt đầu thực hiện; hạn nộp chính xác chưa được cung cấp. Lịch dự trù khoảng 8–10 giờ tập trung/ngày; tiến độ thực tế phải được cập nhật sau mỗi mốc chạy thử. Không quy đổi checklist thành điểm do giảng viên chưa cung cấp thang điểm thành phần.

## 1. Đọc rubric và xác định bằng chứng

| Mã | Hạng mục ghi trong ảnh | Điểm tối đa | Sản phẩm cần thực hiện | Bằng chứng cần nộp |
|---|---|---:|---|---|
| R1 | Unity 2D and 3D implementation | 20 | Game Unity hoàn chỉnh: bốn map, chiến đấu, UI, tiến trình, animation | Project, APK, video gameplay, cấu trúc scene/prefab/script; xác nhận cách áp dụng phần 3D |
| R2 | AR implementation and deep learning model | 20 tổng cho cả hai | AR cổ vật và mô hình học sâu nhận dạng ký hiệu tích hợp vào phép | Video AR thật; dataset, mã huấn luyện, model, kết quả đánh giá và video dự đoán kích hoạt phép |
| R3 | Mobile deployment | 20 | APK cài và chạy trên Android thật | APK có phiên bản, thiết bị/OS, log build, video thao tác cảm ứng và kết quả kiểm thử |
| R4 | IO cloud integration | 20 | Luồng vào/ra giữa game và cloud: nhận dạng ký hiệu, lưu/đọc tiến trình | Endpoint, request/response thật từ điện thoại, log cùng request ID và dữ liệu được khôi phục |
| R5 | Docker use | 20 | Backend/model chạy trong container, có dữ liệu bền vững | Dockerfile, Compose, phiên bản dependency, hướng dẫn chạy, log build/start/health và request tới container |

Base score là tối đa 100. Ảnh yêu cầu hồ sơ kèm **planning, testing, evidence of integration, documentation, demonstration**. Nếu thiếu phần supporting work thì bị trừ **20 điểm một lần**, kể cả thiếu nhiều mục; đây không phải thêm một hạng mục 20 điểm để cộng vào 100.

### Hai điểm cần hỏi giảng viên ngay ngày 1

1. “Unity 2D and 3D” có bắt buộc hai phần triển khai riêng không? Game hiện được chọn thuần 2D. Không mặc định đặt sprite trong không gian AR là đã đáp ứng phần 3D. Nếu giảng viên yêu cầu có nội dung 3D riêng, ghi lại yêu cầu và thống nhất phần bổ sung trước khi thay đổi phạm vi; một phương án để thảo luận là mô hình cổ vật trưng bày, nhưng chưa đưa vào phạm vi đã chốt.
2. “IO cloud integration” có nghĩa là input/output với cloud hay có nền tảng/thiết bị cụ thể bắt buộc? Kế hoạch dưới đây dùng giả định input/output của ứng dụng và phải điều chỉnh nếu giảng viên định nghĩa khác.

Những việc rõ yêu cầu vẫn tiếp tục trong khi chờ trả lời. Không có cam kết chắc chắn 20/20 khi chưa có tiêu chí chi tiết và đánh giá thực tế.

## 2. Phạm vi sản phẩm đầy đủ

### 2.1 Trải nghiệm người chơi

Trang chủ → chọn ải → đặt và nâng cấp quân → vượt wave → dùng kỹ năng/phép → thắng hoặc thua → nhận cổ vật/mở khóa → lưu tiến trình → xem cổ vật bằng AR.

Trang chủ giữ thiết kế đã duyệt: nền thành, logo tiếng Việt, bảng Bắt đầu vàng và bốn nút xanh. Nhân vật, Cổ vật, Cách chơi, Cài đặt phải mở thành màn/cửa sổ hoạt động trong Unity. Màn chọn ải giữ lâu đài trung tâm và bốn khu vực tách rõ.

### 2.2 Bốn map và tiến trình

| Ải | Map | Cổng / bệ | Quân dùng lúc bắt đầu | Kết quả thắng lần đầu |
|---|---|---|---|---|
| 1 | Rừng Cổ Thạch | 1 / 8 | Cung thủ | Mở Pháo thủ và ải 2; nhận Ấn Phong Lâm |
| 2 | Thung Lũng Băng | 2 / 10 | Cung thủ, Pháo thủ | Mở Băng Lam và ải 3; nhận Lõi Hỏa Thành |
| 3 | Đầm Lầy U Ám | 3 / 12 | Thêm Băng Lam | Mở Lôi Vũ và ải 4; nhận Tinh Hoa Băng |
| 4 | Pháo Đài Hắc Ám | 3 / 14 | Đủ bốn quân | Hạ Boss Rắn Chúa; nhận Tâm Lôi Cổ, hoàn thành chiến dịch |

Giữ ảnh map, vị trí cổng và bố cục đã chọn. Tọa độ nguồn là gần đúng nên cần căn lại waypoint, tâm bệ và ngưỡng vào thành trong Unity. Kiểm tra đủ mọi nhánh, không cho quân/quái nằm chìm trong hình nền.

Đề xuất ban đầu để lập dữ liệu: 6/8/10/12 wave theo bốn ải, cấp nâng quân 1–3. Đây là thông số khởi đầu cho playtest, không phải số lượng đã được cân bằng. Wave cuối ải 4 có boss; quái đất, bay, nhanh và giáp được đưa vào khi đã có quân khắc chế. Không cho quái mà đội hình hiện có không thể đánh.

### 2.3 Đội hình và chiến đấu

| Quân | Vai trò | Kỹ năng riêng giữ theo thiết kế |
|---|---|---|
| Cung thủ Gió | Đơn mục tiêu, đánh đất/bay | Liên Xạ Truy Phong |
| Pháo thủ Thiết Giáp | Nổ vùng, đối phó giáp; mục tiêu đất | Đạn Phá Giáp |
| Băng Lam | Phép, khống chế quái đất | Băng Ngục |
| Lôi Vũ | Phép lan, mục tiêu đất/bay | Sét Liên Hoàn |

- Mỗi bệ một quân; có thể đặt nhiều quân cùng loại nếu đủ vàng.
- Chọn quân, xem phạm vi/chỉ số, đặt, nâng cấp và bán; cập nhật vàng rõ ràng.
- Đạn bay từ đúng vũ khí. Chỉ gây sát thương một lần theo sự kiện ra đòn/va chạm, không theo số frame VFX.
- Chọn địch trong tầm theo tiến độ tới thành; đổi mục tiêu an toàn khi địch cũ chết.
- Kỹ năng riêng được quản lý độc lập với ba phép người chơi. Giả định triển khai đề xuất: tự dùng khi đủ hồi chiêu và có mục tiêu hợp lệ; cách kích hoạt này cần chốt trước khi lập trình.
- Sáu quái hiện hành: Bọ Hung, Sói, Rùa Đá Giáp, Dơi, Boss Rắn Chúa, Slime xanh ngọc. Không đưa lại quái hai chân đã bỏ.
- Khống chế có thời hạn và quy tắc chồng trạng thái; màu đóng băng đồng nhất. Boss có kháng được cấu hình và phản hồi rõ, không âm thầm bỏ hiệu lực.
- Boss có thanh máu và nhịp chiến đấu riêng. Đề xuất hai pha: xuống dưới ngưỡng máu thì tăng áp lực/tốc độ hoặc gọi thêm quái; chọn một cơ chế có tín hiệu rõ và kiểm thử, không chỉ tăng kích thước ảnh.

### 2.4 Ba phép chủ động

| Phép | Hành vi gameplay | Ràng buộc hình ảnh |
|---|---|---|
| Thiên Thạch | Chọn vùng, cảnh báo, đá rơi, gây sát thương vùng | Tác động đúng vòng chỉ báo và đúng thời điểm nổ |
| Bão Gió | Chọn vùng, ảnh hưởng nhiều địch và làm chậm theo cấu hình | Xoáy có nhịp dễ nhìn, không tăng tốc gây khó chịu |
| Kết Giới Cổ Thạch | Bảo vệ thành trong thời gian/số lượt chặn được cấu hình | Bao sát thành của từng map, đứng yên trong pha bảo vệ |

Có hồi chiêu, trạng thái sẵn sàng, phản hồi kích hoạt/lỗi. Bảng vẽ ký hiệu dùng mô hình để chọn phép; người chơi chọn vị trí rồi xác nhận. Kết Giới tự neo vào thành. Nút kích hoạt thủ công phục vụ chế độ thông thường và kiểm thử; phải phân biệt rõ với kết quả nhận dạng để bằng chứng DL không bị nhầm.

### 2.5 Cổ vật và AR

- Nhận đủ bốn cổ vật theo tiến trình; lưu quyền sở hữu, xem tên/mô tả và animation chậm.
- Dùng một bộ thẻ ảnh đã biết, hoặc một thẻ chung với chọn cổ vật trong UI; chốt một cách ở ngày 1 để giảm biến số tracking.
- Camera nhận thẻ rồi hiển thị ảnh/sprite cổ vật cùng thông tin, có thể đổi cổ vật đã mở và trở về game.
- Tôn trọng phạm vi AR trưng bày. Chưa có yêu cầu gameplay AR hoặc mô hình 3D.
- Xử lý từ chối camera, thiết bị không hỗ trợ, mất tracking và quay lại từ nền ứng dụng. Kiểm tra thiết bị thật ngay đầu lịch.
- Công năng tăng chỉ số/trang bị chưa được chốt trong thiết kế hiện tại; đây là quyết định ngày 1. Nếu chọn có, phải nêu hiệu ứng từng món, không xếp chồng ngoài dự kiến và thêm test lưu/trang bị; không coi việc chỉ có ảnh là đã có hệ thống trang bị.

### 2.6 Chất lượng hình thức

- Giữ tạo hình và palette hiện hành; Băng Lam đúng góc mặt, Lôi Vũ đúng tay phụ vừa sửa.
- Sprite đúng alpha, pivot/neo chân, tỷ lệ đồng đều; không giật do thay crop hoặc nhảy kích thước.
- Dựng animation Unity có thời gian ra đòn và hồi vị hợp lý. Nội suy WebGL của bản xem không tự có trong Unity; đánh giá độ mượt thực tế trong engine.
- Pháo ra từ nòng, tên khớp lúc buông dây, sét ngắn từ đỉnh trượng. VFX rõ nhưng không che đường đi/mục tiêu.
- UI trong trận có phân cấp thị giác: máu/vàng/wave phía trên, quân/phép dễ bấm, thông tin quân chỉ hiện khi cần. Căn safe area và tỷ lệ màn hình.
- Tween mở/đóng cửa sổ và phản hồi nút vừa phải; hiệu ứng vàng, sát thương, hạ quái và nhận thưởng đồng bộ.
- Có nhạc nền, tiếng vũ khí/kỹ năng, UI, thắng/thua; cài đặt nhạc/hiệu ứng và lưu tùy chọn.
- Hỗ trợ tạm dừng, tiếp tục, chơi lại, về menu; không còn nút bấm không phản hồi hoặc chữ tạm ở bản nộp.

## 3. Kiến trúc để hoàn thành và kiểm thử được

```mermaid
flowchart LR
    U[Unity Android: game 2D] -->|PNG ký hiệu + request ID| A[HTTPS API trong Docker]
    A --> M[CNN đã huấn luyện]
    M -->|Nhãn + độ tin cậy| A
    A -->|Kết quả dự đoán| U
    U -->|Lưu / tải tiến trình| A
    A --> D[(Kho lưu tiến trình bền vững)]
    C[Camera + thẻ ảnh] --> R[AR cổ vật trong Unity]
    R --> U
```

- Unity: scene Bootstrap/MainMenu/LevelSelect/Battle/RelicAR hoặc cấu trúc tương đương, dữ liệu map/quân/quái/wave/phép tách khỏi xử lý.
- Đối tượng runtime giữ máu/hồi chiêu/trạng thái riêng; không sửa dữ liệu dùng chung để lưu trạng thái trận.
- Pool địch, đạn, VFX; kiểm soát số hiệu ứng và dung lượng texture. Tối ưu dựa trên đo thiết bị.
- Local save là bản hoạt động khi offline; cloud có lưu/đọc thật, xử lý phiên bản và tránh cấp phần thưởng trùng.
- Backend đề xuất: FastAPI, CNN TensorFlow/Keras, SQLite với volume bền vững cho một instance. Không yêu cầu tài khoản/mạng xã hội hay nhiều dịch vụ phức tạp để chứng minh cloud.
- Mã người chơi/token cài đặt tách biệt dữ liệu giữa các profile; không đặt credential quản trị cloud trong Unity. Request có giới hạn kích thước, kiểm tra đầu vào và timeout.
- Một container API nạp model một lần khi khởi động. Compose quản lý cấu hình/volume; cung cấp ví dụ môi trường không chứa bí mật.

### Hợp đồng API dự kiến

| Endpoint | Đầu vào | Đầu ra / kiểm chứng |
|---|---|---|
| GET /health | Không | Trạng thái dịch vụ và model version |
| POST /predict | Ảnh nét vẽ, request ID | Nhãn, confidence, model version, request ID; từ chối ảnh lỗi |
| GET /progress | Token/profile hiện tại | Ải, quân, cổ vật đã mở và phiên bản save |
| PUT /progress | Tiến trình, phiên bản, thông tin lượt hoàn thành | Save được xác nhận; không cấp thưởng lại khi gửi trùng |

Cloud phải được gọi từ điện thoại bằng endpoint cloud thật. Địa chỉ localhost trên máy phát triển hoặc ảnh Swagger không đủ chứng minh luồng này. Nhà cung cấp được chọn theo tài khoản và khả năng chạy container/HTTPS hiện có; chưa giả định ngân sách hoặc tự tạo dịch vụ tính phí.

## 4. Deep learning có thể đánh giá được

1. Chốt ba ký hiệu đã dự kiến: tam giác → Thiên Thạch; xoắn ốc → Bão Gió; vòng tròn → Kết Giới. Thêm nhãn nét không hợp lệ hoặc cơ chế từ chối kết hợp ngưỡng confidence, được đánh giá bằng mẫu sai thật.
2. Thu mẫu trên cùng bảng vẽ dùng trong game. Mục tiêu ban đầu 200–300 mẫu/ký hiệu và 150–250 mẫu không hợp lệ; điều chỉnh theo kết quả và thời gian. Thu nhiều phiên, độ dày, vị trí, tốc độ và kích cỡ khác nhau.
3. Giữ dữ liệu gốc, nhãn, người/phiên thu. Chia train/validation/test theo nhóm phiên/người; ví dụ khoảng 70/15/15 nếu nhóm dữ liệu cho phép. Không để ảnh gốc và biến thể augmentation rơi sang tập khác.
4. Nếu chỉ có người dùng tự vẽ, báo rõ đánh giá trên các phiên của một người; không tuyên bố tổng quát cho nhiều người. Có thêm người thử là dữ liệu kiểm tra bổ sung, không là điều kiện phụ thuộc để làm được bài.
5. Tiền xử lý đồng nhất Unity/server: crop nét, padding, resize 64×64 grayscale, chuẩn hóa; không dùng quy tắc hình học thay cho model rồi gọi đó là DL.
6. Huấn luyện CNN nhỏ với Conv/Pooling, classifier, lưu checkpoint tốt theo validation. Augmentation vừa phải, chỉ tập train. Ghi seed, phiên bản môi trường và thứ tự nhãn.
7. Lưu loss/accuracy theo epoch; đánh giá test tách biệt với accuracy, macro-F1, confusion matrix, recall từng lớp, tỷ lệ chấp nhận nét sai và ví dụ lỗi. Không đổi threshold dựa trên test liên tục.
8. Đồng bộ model/tiền xử lý/nhãn với backend. Kết quả trả về phải gắn request; không thi triển nếu trận đã thua/đóng, đang pause hoặc phép hết điều kiện.

Mục tiêu nội bộ ban đầu: macro-F1 khoảng 0,90 trên test đúng phạm vi dữ liệu và ít kích hoạt nhầm. Đây là mục tiêu để cải thiện, không phải kết quả đã có hoặc yêu cầu do rubric ghi. Báo cáo đúng số đo thực tế nếu chưa đạt.

## 5. Lịch triển khai 14 ngày — một người

Mỗi ngày gồm: kiểm tra bản hôm trước, triển khai, chạy thử trên build, lưu bằng chứng và cập nhật công việc. Không dồn tài liệu và bằng chứng sang ngày cuối. Các mốc sau là mục tiêu; nếu không đạt phải ghi nguyên nhân và điều chỉnh lịch công khai.

| Ngày | Việc chính | Việc chất lượng / tích hợp | Sản phẩm và điều kiện chốt ngày |
|---|---|---|---|
| 1 | Chốt luật/chỉ số bản đầu, cấu trúc project, import bộ hiện hành | Xác nhận rubric 2D/3D và IO; kiểm tra license/editor, điện thoại AR, Android SDK; build APK thử và thử tracking một thẻ | Project mở/compile, APK cài được, biết thiết bị có AR hay không; bảng dữ liệu và kiến trúc đã ghi |
| 2 | Dựng map rừng: waypoint, bệ, cổng, quái di chuyển/lọt thành | Căn sprite/pivot, UI máu/vàng; tạo bảng vẽ thu dataset và thu phiên đầu | Quái đi đúng ảnh, tới thành trừ máu đúng một lần; mẫu ký hiệu lưu có nhãn |
| 3 | Cung thủ, chọn/đặt/bán/nâng cấp quân, tìm mục tiêu, đạn và sát thương | Neo chân, đồng bộ tên; wave, vàng, thắng/thua; APK kiểm tra chạm | Một ải rừng chơi được từ đầu đến kết quả, không âm vàng/nhận thưởng trùng |
| 4 | Pháo thủ, Băng Lam, Lôi Vũ; sáu quái và trạng thái | Kỹ năng riêng của bốn quân, trúng đòn/chết/đóng băng, điểm phát đạn; thu dataset phiên hai | Từng quân có vai trò thật, quái đất/bay/giáp nhận xử lý đúng; kỹ năng có tác dụng gameplay |
| 5 | Ba phép chủ động và boss | Canh vùng/nổ/hồi chiêu, kết giới neo theo thành; boss hai pha có tín hiệu; animation và âm combat | Cả ba phép dùng được, boss chuyển pha đúng; pause dừng mọi timer gameplay |
| 6 | Dựng ba map còn lại, dữ liệu wave và mở khóa | Tích hợp trang chủ/chọn ải, luồng thắng/thua/chơi lại; APK checkpoint | Chuyển được qua bốn map, các tuyến/cổng và bệ đúng; tiến trình mở quân đúng |
| 7 | Cổ vật, nhận thưởng, lưu/tải local, gallery, settings/help | Thu dataset phiên test độc lập; hoàn thiện HUD, menu, popup, âm nhạc và phần thưởng | Chơi/tắt/mở khôi phục đúng; bốn cổ vật hiển thị; UI không còn liên kết giả |
| 8 | Chuẩn hóa dataset, huấn luyện và đánh giá CNN | Phân tích nhầm lớp, threshold, latency; kiểm tra dữ liệu không rò rỉ | Model/checkpoint, script tái lập, chỉ số test và confusion matrix thật; chưa coi là tích hợp game |
| 9 | Backend nhận dạng + progress; Dockerfile/Compose | Test API, lỗi ảnh/timeout, volume, nạp model; chạy từ môi trường sạch | Container chạy và trả dự đoán; khởi động lại không mất tiến trình; log/build hướng dẫn đầy đủ |
| 10 | Deploy cloud, nối Unity với API nhận dạng và save | HTTPS, request ID, UI chờ/không hợp lệ, mạng yếu; APK kiểm thử end-to-end | Vẽ trên điện thoại → model cloud → phép; lưu/tải cloud được chứng minh bằng log hai đầu |
| 11 | Hoàn thiện AR cả bốn cổ vật dựa trên thử nghiệm ngày 1 | Mất tracking, quyền camera, đổi cổ vật, quay về game; polish các chuyển màn | AR chạy trên điện thoại thật, giữ phạm vi trưng bày; video bằng chứng |
| 12 | Chơi thử chiến dịch và kiểm tra tích hợp | Cân wave/chỉ số, quái khắc chế, memory/FPS; sửa animation/VFX/UI/âm chưa đạt | Có lượt hoàn thành bốn ải bằng luật thật; báo cáo test, lỗi và số đo thiết bị |
| 13 | Sửa lỗi ưu tiên cao và hồi quy; khóa phiên bản | Chốt APK/source/model/container cùng phiên bản; hoàn thiện tài liệu, bảng đối chiếu rubric | Release candidate cài sạch, save/load và tích hợp đúng; bộ hồ sơ nộp đầy đủ bản nháp cuối |
| 14 | Dự phòng lỗi còn lại và diễn tập demo | Kiểm tra cloud sống, camera, model/version, APK và đường dẫn nộp; quay demo cuối | Gói nộp có thể mở/chạy lại; video xuyên suốt năm mục và tài liệu khớp bản build |

AR, mobile và dataset được thử sớm dù phần hoàn thiện nằm ở các ngày sau. Ngày 13–14 dành cho sửa lỗi/đóng gói, không dự kiến thêm một hệ thống mới vào cuối lịch.

## 6. Tiêu chí kiểm thử và bằng chứng

| Test | Nội dung | Kết quả mong đợi | Loại bằng chứng |
|---|---|---|---|
| T01 | Đặt, nâng cấp, bán; tiền không đủ | Đúng giá, không âm vàng/đặt chồng | Test logic và video thao tác |
| T02 | Mọi tuyến/cổng của bốn map | Quái không đi ra khỏi đường/kẹt/đi xuyên thành | Video có mã map/tuyến |
| T03 | Quái chết, lọt thành, mục tiêu chết giữa chuyến đạn | Vàng, máu thành, sát thương chỉ xử lý hợp lệ một lần | Test logic/Play Mode |
| T04 | Chọn mục tiêu đất/bay/giáp | Đúng vai trò và tầm; không có wave không thể đánh | Test và bảng wave |
| T05 | Băng/chậm/phá giáp/boss | Hiệu lực, thời hạn, kháng và màu phản hồi đúng | Play Mode/video |
| T06 | Điểm phát tên/pháo/sét, pivot/chân | Khớp pose, không nhảy vị trí hoặc VFX che mục tiêu | Video chậm trong Unity |
| T07 | Ba phép, hồi chiêu, chọn vùng/kết giới | Phát đúng vùng, không dùng khi chưa sẵn sàng, vòm đứng yên | Video và test cooldown |
| T08 | Pause/tiếp tục | Quái, đạn, wave, status/cooldown cùng dừng; UI còn dùng | Play Mode/Android |
| T09 | Thắng/thua/chơi lại và mở khóa | Kết quả đúng, không thưởng trùng, reset trận sạch | Chơi toàn luồng |
| T10 | Save local/cloud và xung đột/lặp request | Đọc lại đúng profile, không mất/nhân phần thưởng | Log và khởi động lại |
| T11 | Nét vẽ mới, nét sai/ảnh rỗng | Báo đúng chỉ số; từ chối phù hợp; không tự cast nhầm | Test set và report |
| T12 | API chậm/mất mạng/kết quả về muộn | Không treo trận, không cast sau pause/kết thúc; thông báo rõ | Log hai đầu và video |
| T13 | Container chạy mới/restart | Nạp đúng model, health tốt, dữ liệu volume còn | Log build/run/restart |
| T14 | AR tracking/mất thẻ/từ chối camera | Không crash/treo; phản hồi và khôi phục đúng | Video thiết bị thật |
| T15 | Android cài mới, tiếp tục sau background, tỷ lệ màn hình | Không vỡ UI, mất save hoặc lỗi vòng đời | Bảng thiết bị/OS và log |
| T16 | Hiệu năng và phiên chơi dài | Ghi FPS, bộ nhớ, thời gian load, lỗi/crash trên thiết bị mục tiêu | Profiler/log, điều kiện đo |

Mục tiêu hiệu năng: hướng tới 60 FPS nếu thiết bị cho phép và giữ ít nhất 30 FPS ở cảnh chiến đấu đã định; báo đúng kết quả đo. Cloud/DL: đo độ trễ từ lúc gửi tới lúc hiện kết quả, tách cold start khỏi request thường; mục tiêu thao tác phản hồi khoảng dưới 2 giây trong điều kiện mạng đã ghi, không hứa thời gian cố định trên mọi mạng.

Không cần tự động hóa mọi kiểm tra hình thức. Tập trung test tự động cho tính toán vàng/sát thương/trạng thái, kết thúc wave, mở khóa và save; dùng chơi thử/video/Profiler cho hình ảnh, cảm ứng, AR và trải nghiệm.

## 7. Hồ sơ supporting work — làm mỗi ngày

| Thành phần bắt buộc | Tệp/đầu ra | Thời điểm |
|---|---|---|
| Planning | Kế hoạch này, phạm vi, bảng công việc, thay đổi và sơ đồ hệ thống | Ngày 1; cập nhật hằng ngày |
| Testing | Test plan, kết quả T01–T16, lỗi đã sửa/chưa sửa, thiết bị và số đo | Bắt đầu ngày 2; tổng hợp ngày 12–14 |
| Evidence of integration | APK/video Unity; AR thật; model report; request ID ở Unity/API; Docker/cloud log | Ghi ngay khi mỗi tích hợp chạy được |
| Documentation | Hướng dẫn Unity/build APK, train/evaluate, chạy API/Docker, deploy, dùng AR, API và cấu hình | Viết cùng từng tính năng; chốt ngày 13 |
| Demonstration | Kịch bản và video demo; bản live chuẩn bị sẵn | Tập ngày 12; chốt ngày 14 |

Ảnh chụp thiết kế, HTML preview hoặc Dockerfile chưa chạy không thay thế bằng chứng chức năng thực tế. Mỗi bằng chứng ghi ngày, phiên bản build/model và hạng mục rubric liên quan.

### Cấu trúc gói nộp dự kiến

```text
VeBinhCoThach_Submission/
  UnityProject/        Assets, Packages, ProjectSettings, README
  Android/             APK, version.txt, build-log
  Backend/             source, Dockerfile, compose.yaml, dependency lock, .env.example
  DeepLearning/        data manifest, train/evaluate, model, metrics, confusion matrix
  AR/                  marker/thẻ in, hướng dẫn và danh sách thiết bị đã thử
  Docs/                kế hoạch, kiến trúc, luật chơi, API, hướng dẫn chạy, test report
  Evidence/            R1_Unity, R2_AR_DL, R3_Mobile, R4_Cloud, R5_Docker
  Demo/                video, kịch bản trình bày, hướng dẫn tái hiện
```

Không nộp cache Unity Library/Temp, credential thật, token cá nhân hay dữ liệu không liên quan. Giữ nguồn tài nguyên/prompt đã chọn để tra cứu; chỉ tham chiếu animation hiện hành trong game.

## 8. Kịch bản demo đề xuất 10–12 phút

1. Giới thiệu mục tiêu và năm mục rubric; nêu phần nào làm thật, giới hạn nào còn tồn tại.
2. APK trên điện thoại: trang chủ, chọn ải, đặt/nâng cấp quân, wave, kỹ năng và hiệu ứng.
3. Cho thấy map và mở khóa/cổ vật; phần còn lại của chiến dịch có video hoặc save demo ghi rõ, không tuyên bố save demo là lượt hoàn thành mới.
4. Vẽ ký hiệu mới → Unity gửi ảnh → log cloud cùng request ID → model trả nhãn → thi triển phép đúng vị trí.
5. Thử nét không hợp lệ hoặc lỗi mạng để chứng minh có xử lý lỗi.
6. Lưu/tải tiến trình; trình chiếu cổ vật bằng camera AR và thử che/mở thẻ.
7. Chứng minh container chạy đúng model; kết thúc bằng metrics DL, test report và hướng dẫn mở mã nguồn.

## 9. Mốc bắt buộc theo dõi

- Cuối ngày 1: thiết bị Android/AR và khả năng mở/compile Unity được xác minh; ghi câu trả lời rubric khi có.
- Cuối ngày 3: một ải thật chơi được.
- Cuối ngày 7: chiến dịch, UI, cổ vật và local save chạy; tài nguyên mới nhất được dùng thống nhất.
- Cuối ngày 10: CNN, Docker và cloud đã nối với điện thoại thật.
- Cuối ngày 11: AR hoàn chỉnh trên thiết bị.
- Cuối ngày 12: chiến dịch và tích hợp được kiểm thử chung.
- Ngày 13–14: khóa phiên bản, sửa lỗi và hoàn thiện hồ sơ/demo.

Nếu một mốc trễ, cập nhật nguyên nhân và việc chuyển sang ngày dự phòng; không tự đánh dấu đạt hoặc âm thầm bỏ hạng mục người dùng yêu cầu. Tận dụng tài nguyên đã duyệt, công cụ sinh cấu hình và tái sử dụng prefab để tiết kiệm công, nhưng vẫn nghiệm thu chức năng thật.

## 10. Tài liệu kỹ thuật chính thức tham khảo

- Unity AR Foundation image tracking: https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/image-tracking.html — tham khảo cơ chế tracking; phiên bản package phải kiểm tra tương thích với editor/project thực tế.
- Unity Android build process: https://docs.unity3d.com/6000.0/Documentation/Manual/android-BuildProcess.html — tham khảo quy trình build/run Android.
- TensorFlow image classification: https://www.tensorflow.org/tutorials/images/classification — tham khảo quy trình data/model/train/test; dataset ký hiệu là phần tự thu và đánh giá của dự án.
- FastAPI in containers: https://fastapi.tiangolo.com/deployment/docker/ — tham khảo đóng gói dịch vụ; cloud và lưu trữ phải được kiểm thử trong môi trường triển khai thực tế.

Các lựa chọn kiến trúc, lịch, wave, dataset và mục tiêu chất lượng trong tài liệu là đề xuất cho dự án, không phải yêu cầu chi tiết được suy ra từ tài liệu kỹ thuật hoặc số điểm đã đạt.
