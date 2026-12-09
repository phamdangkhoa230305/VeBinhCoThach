# VỆ BINH CỔ THẠCH — KẾ HOẠCH ĐẦY ĐỦ TRONG 14 NGÀY

> Cập nhật 07/12/2026: phạm vi bên dưới đã đồng bộ với các quyết định hiện hành. Adafruit IO đã kết nối thật trên Unity Windows, CNN ba lớp đã tích hợp, dashboard phân tích đã cập nhật. Lịch 14 ngày là kế hoạch tổ chức công việc, không phải bảng xác nhận mọi mốc đã đạt. Xem [trạng thái hiện hành](CURRENT-STATE.md), [backlog](BACKLOG.md) và [bằng chứng](release-evidence/current-2026-12-06.json).

Ngày lập: 23/10/2026; cập nhật phạm vi: 07/12/2026. Nguồn yêu cầu: ảnh rubric do người dùng cung cấp và các thiết kế đã chọn trong cuộc trò chuyện.

Điều kiện lập kế hoạch ban đầu: một người thực hiện trong khung 14 ngày, giữ đầy đủ chức năng và yêu cầu hình thức. Đây là cấu trúc kế hoạch, không phải thông báo còn 14 ngày tính từ hiện tại hoặc xác nhận mọi mốc đã đạt. Hạn nộp chính xác chưa được cung cấp; trạng thái thực tế xem CURRENT-STATE.md/BACKLOG.md. Lịch dự trù khoảng 8–10 giờ tập trung/ngày; tiến độ thực tế phải được cập nhật sau mỗi mốc chạy thử. Không quy đổi checklist thành điểm do giảng viên chưa cung cấp thang điểm thành phần.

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
2. Cloud đã chốt là Adafruit IO; model chạy ở backend riêng. Ngày 09/12 đã triển khai Render Free HTTPS và xác minh model/Adafruit thật trong Unity; chưa thay thế kiểm thử APK không dây trên thiết bị. Không suy ra Adafruit chạy CNN. Xem [HTTPS Render](HTTPS-RENDER.md).

Những việc rõ yêu cầu vẫn tiếp tục trong khi chờ trả lời. Không có cam kết chắc chắn 20/20 khi chưa có tiêu chí chi tiết và đánh giá thực tế.

## 2. Phạm vi sản phẩm đầy đủ

### 2.1 Trải nghiệm người chơi

Trang chủ → chọn ải → chọn đội hình → đặt và nâng cấp quân → vượt wave → dùng kỹ năng/phép → thắng hoặc thua → nhận cổ vật/mở khóa → lưu tiến trình → xem cổ vật bằng AR.

Trang chủ giữ thiết kế đã duyệt: nền thành, logo tiếng Việt, bảng Bắt đầu vàng và bốn nút xanh. Cốt truyện, Cách chơi, Cài đặt và Thoát hoạt động từ trang chủ. Nhân vật/Cổ vật mở từ lâu đài trên bản đồ chọn ải. Màn chọn ải giữ lâu đài trung tâm và bốn khu vực tách rõ.

### 2.2 Bốn map và tiến trình

| Ải | Map | Cổng / bệ | Quân dùng lúc bắt đầu | Kết quả thắng lần đầu |
|---|---|---|---|---|
| 1 | Rừng Cổ Thạch | 1 / 8 | Cung thủ | Mở Hỏa Tinh và ải 2; nhận Ấn Phong Lâm |
| 2 | Thung Lũng Băng | 2 / 10 | Cung thủ, Hỏa Tinh | Mở Băng Lam và ải 3; nhận Lõi Hỏa Thành |
| 3 | Đầm Lầy U Ám | 3 / 12 | Thêm Băng Lam | Mở Lôi Vũ và ải 4; nhận Tinh Hoa Băng |
| 4 | Pháo Đài Hắc Ám | 3 / 14 | Đủ bốn quân | Hạ Boss Rắn Chúa; nhận Tâm Lôi Cổ, hoàn thành chiến dịch |

Giữ ảnh map, vị trí cổng và bố cục đã chọn. Tọa độ nguồn là gần đúng nên cần căn lại waypoint, tâm bệ và ngưỡng vào thành trong Unity. Kiểm tra đủ mọi nhánh, không cho quân/quái nằm chìm trong hình nền.

Cấu hình đang áp dụng: 6/8/10/12 đợt theo bốn ải, cấp sao 1–3. Dữ liệu đã có trong game; cân bằng trên điện thoại vẫn cần playtest. Wave cuối ải 4 có boss; quái đất, bay, nhanh và giáp được đưa vào khi đã có quân khắc chế. Không cho quái mà đội hình hiện có không thể đánh.

### 2.3 Đội hình và chiến đấu

| Quân | Vai trò | Kỹ năng riêng giữ theo thiết kế |
|---|---|---|
| Cung thủ Gió | Đơn mục tiêu, đánh đất/bay | Liên Xạ trên không |
| Hỏa Tinh | Nổ vùng, đối phó giáp; mục tiêu đất | Hỏa Tâm Bộc Phá |
| Băng Lam | Phép, khống chế quái đất | Bão Tuyết Xoáy |
| Lôi Vũ | Phép lan, mục tiêu đất/bay | Lôi Vân Phân Nhánh |

- Mỗi bệ một quân; có thể đặt nhiều quân cùng loại nếu đủ vàng.
- Chọn quân, xem phạm vi/chỉ số, đặt, nâng cấp và bán; cập nhật vàng rõ ràng.
- Đạn bay từ đúng vũ khí. Chỉ gây sát thương một lần theo sự kiện ra đòn/va chạm, không theo số frame VFX.
- Chọn địch trong tầm theo tiến độ tới thành; đổi mục tiêu an toàn khi địch cũ chết.
- Kỹ năng riêng tự dùng sau ba đòn đánh thường khi có mục tiêu hợp lệ, độc lập với hồi chiêu ba phép người chơi. Mỗi quân có ba cấp sao; sảnh cho xem thông số và kỹ năng tương ứng.
- Sáu quái hiện hành: Bọ Hung, Sói, Rùa Đá Giáp, Dơi, Boss Rắn Chúa, Slime xanh ngọc. Không đưa lại quái hai chân đã bỏ.
- Khống chế có thời hạn và quy tắc chồng trạng thái; màu đóng băng đồng nhất. Boss có kháng được cấu hình và phản hồi rõ, không âm thầm bỏ hiệu lực.
- Boss có thanh máu và xử lý riêng với Kết Giới/khống chế. Chưa có quyết định bổ sung hệ thống hai pha hoặc gọi quái; không coi đề xuất ban đầu là tính năng đã chốt.

### 2.4 Ba phép chủ động

| Phép | Hành vi gameplay | Ràng buộc hình ảnh |
|---|---|---|
| Thiên Thạch | Tác động lên toàn bộ quái đang sống trên map lúc dùng phép | VFX theo từng mục tiêu, sát thương đúng thời điểm nổ |
| Bão Gió | Hất tung rồi làm chậm toàn bộ quái đang sống trên map | Xoáy theo mục tiêu; boss bị hất thấp/ngắn hơn |
| Kết Giới Cổ Thạch | Bảo vệ thành trong thời gian/số lượt chặn được cấu hình | Bao sát thành của từng map, đứng yên trong pha bảo vệ |

Có hồi chiêu và hiển thị thời gian còn lại. Nút Kích hoạt mở bảng vẽ; sau 0,65 giây ngừng vẽ, model nhận diện và tự thi triển/đóng bảng nếu hợp lệ và đủ điều kiện. Không chọn vùng hoặc bấm xác nhận riêng. Lỗi/không nhận diện giữ bảng để vẽ lại; request cũ bị hủy khi vẽ tiếp, đóng bảng hoặc kết thúc trận. Kết Giới neo tại thành.

### 2.5 Cổ vật và AR

- Nhận đủ bốn cổ vật theo tiến trình; lưu quyền sở hữu, xem tên/mô tả và animation chậm.
- Dùng một thẻ ảnh lâu đài chung, rộng 20 cm, cao theo tỷ lệ khoảng 11,26 cm; chọn cổ vật đã sở hữu trong UI và bấm Quét.
- Camera nhận thẻ rồi hiển thị ảnh/sprite cổ vật cùng thông tin, có thể đổi cổ vật đã mở và trở về game.
- Tôn trọng phạm vi AR trưng bày. Chưa có yêu cầu gameplay AR hoặc mô hình 3D.
- Xử lý từ chối camera, thiết bị không hỗ trợ, mất tracking và quay lại từ nền ứng dụng. Kiểm tra thiết bị thật ngay đầu lịch.
- Công năng tăng chỉ số/trang bị chưa được chốt trong thiết kế hiện tại; đây là quyết định ngày 1. Nếu chọn có, phải nêu hiệu ứng từng món, không xếp chồng ngoài dự kiến và thêm test lưu/trang bị; không coi việc chỉ có ảnh là đã có hệ thống trang bị.

### 2.6 Chất lượng hình thức

- Giữ tạo hình và palette hiện hành; Băng Lam đúng góc mặt, Lôi Vũ đúng tay phụ vừa sửa.
- Sprite đúng alpha, pivot/neo chân, tỷ lệ đồng đều; không giật do thay crop hoặc nhảy kích thước.
- Dựng animation Unity có thời gian ra đòn và hồi vị hợp lý. Nội suy WebGL của bản xem không tự có trong Unity; đánh giá độ mượt thực tế trong engine.
- Cầu lửa rời tay đúng nhịp, tên khớp lúc buông dây; Lôi Vân tạo mây trên đầu rồi sét phân nhánh tới địch trong tầm. VFX rõ nhưng không che đường đi/mục tiêu.
- HUD trên giữa chứa tên ải, cờ đợt và huy hiệu HP thành; tốc độ ở trái, cài đặt ở phải. Thanh tướng/phép ở dưới; vàng ở giữa phía trên thanh tướng. Bảng quân gọn giữ lựa chọn tới khi chọn quân khác. Căn safe area/tỷ lệ màn hình.
- Tween mở/đóng cửa sổ và phản hồi nút vừa phải; hiệu ứng vàng, sát thương, hạ quái và nhận thưởng đồng bộ.
- Có nhạc nền, tiếng vũ khí/kỹ năng, UI, thắng/thua; cài đặt nhạc/hiệu ứng và lưu tùy chọn.
- Hỗ trợ tạm dừng, tiếp tục, chơi lại, về menu; không còn nút bấm không phản hồi hoặc chữ tạm ở bản nộp.

## 3. Kiến trúc để hoàn thành và kiểm thử được

```mermaid
flowchart LR
    U[Unity Android HTTPS / Windows local] -->|PNG ký hiệu + request ID| A[Render HTTPS / API local phát triển]
    A --> M[CNN đã huấn luyện]
    M -->|Nhãn + độ tin cậy| A
    A -->|Kết quả dự đoán| U
    U -->|Lưu / tải tiến trình| A
    A --> D[(SQLite local / tạm trên Render Free)]
    A -->|HTTPS ghi/đọc tiến trình và nhận diện| IO[Adafruit IO: feeds và dashboard]
    C[Camera + thẻ ảnh] --> R[AR cổ vật trong Unity]
    R --> U
```

- Unity: scene Bootstrap/MainMenu/LevelSelect/Battle/RelicAR hoặc cấu trúc tương đương, dữ liệu map/quân/quái/wave/phép tách khỏi xử lý.
- Đối tượng runtime giữ máu/hồi chiêu/trạng thái riêng; không sửa dữ liệu dùng chung để lưu trạng thái trận.
- Pool địch, đạn, VFX; kiểm soát số hiệu ứng và dung lượng texture. Tối ưu dựa trên đo thiết bị.
- Local save là bản hoạt động khi offline; cloud có lưu/đọc thật, xử lý phiên bản và tránh cấp phần thưởng trùng.
- Backend hiện hành: FastAPI, CNN TensorFlow/Keras, SQLite với volume bền vững cho một instance. Không yêu cầu tài khoản/mạng xã hội hay nhiều dịch vụ phức tạp để chứng minh cloud.
- Mã người chơi/token cài đặt tách biệt dữ liệu giữa các profile; không đặt credential quản trị cloud trong Unity. Request có giới hạn kích thước, kiểm tra đầu vào và timeout.
- Một container API nạp model một lần khi khởi động. Compose quản lý cấu hình/volume; cung cấp ví dụ môi trường không chứa bí mật.

### Hợp đồng API dự kiến

| Endpoint | Đầu vào | Đầu ra / kiểm chứng |
|---|---|---|
| GET /health | Không | Trạng thái dịch vụ và model version |
| POST /predict | Ảnh nét vẽ, request ID | Nhãn, confidence, model version, request ID; từ chối ảnh lỗi |
| GET /progress | Token/profile hiện tại | Ải, quân, cổ vật đã mở và phiên bản save |
| PUT /progress | Tiến trình, phiên bản, thông tin lượt hoàn thành | Save được xác nhận; không cấp thưởng lại khi gửi trùng |

Cloud Adafruit IO đã được ghi/đọc thật qua backend trên Windows. Từ 09/12, game dùng API HTTPS Render Free, đã xác minh model và ghi nhận diện lên Adafruit. ADB reverse cổng 18801 chỉ dành cho bản development dùng localhost. Luồng APK không dây và AR cần bằng chứng thiết bị riêng; không tự tạo dịch vụ tính phí.

## 4. Deep learning có thể đánh giá được

1. Ba lớp đã chốt: tam giác → Thiên Thạch (`meteor`), zíc zắc → Bão Gió (`wind`), hình tròn → Kết Giới (`barrier`). Không có lớp invalid; giữ ngưỡng 0,55 chọn trên validation.
2. Nguồn là Google Quick, Draw! Numpy bitmap; ba tệp gốc ở `dl/data` trên máy, 366.118 ảnh. Notebook lấy 10.000 mẫu/lớp trước chia train/validation/test, không cần xuất PNG trước khi train.
3. Notebook đã chạy lần 2 tại `dl/notebook/03-train-quickdraw-zigzag.ipynb`; giữ log/output gốc. Model/báo cáo tại `dl/approved`; model tương thích API tại `backend/models`, trọng số không đổi.
4. Bitmap không có writer ID: báo đúng phạm vi chia ảnh sau deduplication, không gọi là test độc lập người vẽ. Nét Android và nét lạ cần tập đánh giá riêng.
5. Tiền xử lý crop/pad/resize 64×64 grayscale/normalize được giữ đồng nhất bằng checksum. Backend kiểm tra nhãn, shape, model/preprocessing hash và ngưỡng; thiếu/sai model giữ 503.
6. Kết quả đã chốt trên 4.500 ảnh test: accuracy 98,0667%, macro F1 98,0679%. Không dùng test để đổi ngưỡng. Số này không phải accuracy với mọi nét lạ hoặc nét Android.
7. Confidence thấp báo vẽ lại, không trừ hồi chiêu. Nét ngoài quy định có confidence cao vẫn có thể bị nhầm; người dùng đã chọn tạm giữ model ba lớp, chưa thêm lớp invalid/retrain.
8. Kiểm thử kết quả muộn, pause, cooldown, mục tiêu và lifecycle riêng với kiểm thử model thật; không tạo dự đoán giả khi dịch vụ/model chưa sẵn sàng.

## 5. Lịch triển khai 14 ngày — một người

Mỗi ngày gồm: kiểm tra bản hôm trước, triển khai, chạy thử trên build, lưu bằng chứng và cập nhật công việc. Không dồn tài liệu và bằng chứng sang ngày cuối. Các mốc sau là mục tiêu; nếu không đạt phải ghi nguyên nhân và điều chỉnh lịch công khai.

| Ngày | Việc chính | Việc chất lượng / tích hợp | Sản phẩm và điều kiện chốt ngày |
|---|---|---|---|
| 1 | Chốt luật/chỉ số bản đầu, cấu trúc project, import bộ hiện hành | Xác nhận rubric 2D/3D và IO; kiểm tra license/editor, điện thoại AR, Android SDK; build APK thử và thử tracking một thẻ | Project mở/compile, APK cài được, biết thiết bị có AR hay không; bảng dữ liệu và kiến trúc đã ghi |
| 2 | Dựng map rừng: waypoint, bệ, cổng, quái di chuyển/lọt thành | Căn sprite/pivot, UI máu/vàng; kiểm tra bảng vẽ và ghi mẫu Android bổ sung nếu đánh giá nét thực tế | Quái đi đúng ảnh, tới thành trừ máu đúng một lần; mẫu ký hiệu lưu có nhãn |
| 3 | Cung thủ, chọn/đặt/bán/nâng cấp quân, tìm mục tiêu, đạn và sát thương | Neo chân, đồng bộ tên; wave, vàng, thắng/thua; APK kiểm tra chạm | Một ải rừng chơi được từ đầu đến kết quả, không âm vàng/nhận thưởng trùng |
| 4 | Hỏa Tinh, Băng Lam, Lôi Vũ; sáu quái và trạng thái | Kỹ năng riêng của bốn quân, trúng đòn/chết/đóng băng, điểm phát đạn; ghi các nét Android khó để đánh giá riêng | Từng quân có vai trò thật, quái đất/bay/giáp nhận xử lý đúng; kỹ năng có tác dụng gameplay |
| 5 | Ba phép chủ động và boss | Canh vùng/nổ/hồi chiêu, kết giới neo theo thành; boss có thanh máu/xử lý khống chế riêng; animation và âm combat | Cả ba phép dùng được, boss và kết giới xử lý đúng; pause dừng mọi timer gameplay |
| 6 | Dựng ba map còn lại, dữ liệu wave và mở khóa | Tích hợp trang chủ/chọn ải, luồng thắng/thua/chơi lại; APK checkpoint | Chuyển được qua bốn map, các tuyến/cổng và bệ đúng; tiến trình mở quân đúng |
| 7 | Cổ vật, nhận thưởng, lưu/tải local, gallery, settings/help | Đối chiếu dữ liệu Quick Draw đã chốt và phạm vi đánh giá Android; hoàn thiện HUD, menu, popup, âm nhạc và phần thưởng | Chơi/tắt/mở khôi phục đúng; bốn cổ vật hiển thị; UI không còn liên kết giả |
| 8 | Đối chiếu dataset, notebook đã chạy và model đã chốt | Kiểm tra nhãn/hash/tiền xử lý, báo cáo test, nhầm lớp và latency; không retrain khi chưa có yêu cầu | Model gốc/runtime và báo cáo khớp; dữ liệu ba lớp được mô tả đúng giới hạn |
| 9 | Backend nhận dạng + progress; Dockerfile/Compose | Test API, lỗi ảnh/timeout, volume, nạp model; chạy từ môi trường sạch | Container chạy và trả dự đoán; khởi động lại không mất tiến trình; log/build hướng dẫn đầy đủ |
| 10 | Nối Adafruit IO, Unity với API nhận dạng và save | HTTPS tới Adafruit, USB/ADB reverse tới API local, request ID và mạng yếu; kiểm thử APK end-to-end | Vẽ trên điện thoại → backend/model → phép; theo dõi trên Adafruit; lưu/tải cloud được chứng minh bằng log hai đầu |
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
| T06 | Điểm phát tên/cầu lửa/sét, pivot/chân | Khớp pose, không nhảy vị trí hoặc VFX che mục tiêu | Video chậm trong Unity |
| T07 | Ba phép toàn map, hồi chiêu/kết giới | Đúng tập mục tiêu đang sống và đúng thời điểm, không dùng khi chưa sẵn sàng, vòm đứng yên | Video và test cooldown |
| T08 | Pause/tiếp tục | Quái, đạn, wave, status/cooldown cùng dừng; UI còn dùng | Play Mode/Android |
| T09 | Thắng/thua/chơi lại và mở khóa | Kết quả đúng, không thưởng trùng, reset trận sạch | Chơi toàn luồng |
| T10 | Save local/cloud và xung đột/lặp request | Đọc lại đúng profile, không mất/nhân phần thưởng | Log và khởi động lại |
| T11 | Nét vẽ mới, nét sai/ảnh rỗng | Báo đúng chỉ số và ghi lỗi nhận nhầm; không tuyên bố từ chối mọi nét lạ | Test set và report |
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
4. Vẽ ký hiệu mới → Unity gửi ảnh → model trả nhãn → tự thi triển; đối chiếu request ID và dữ liệu theo dõi trên Adafruit.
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
- TensorFlow image classification: https://www.tensorflow.org/tutorials/images/classification — tham khảo quy trình data/model/train/test; dataset ký hiệu hiện dùng Quick Draw ba lớp; nguồn và giới hạn đánh giá được ghi trong dl/approved.
- FastAPI in containers: https://fastapi.tiangolo.com/deployment/docker/ — tham khảo đóng gói dịch vụ; cloud và lưu trữ phải được kiểm thử trong môi trường triển khai thực tế.

Các lựa chọn kiến trúc, lịch, wave, dataset và mục tiêu chất lượng trong tài liệu là đề xuất cho dự án, không phải yêu cầu chi tiết được suy ra từ tài liệu kỹ thuật hoặc số điểm đã đạt.
