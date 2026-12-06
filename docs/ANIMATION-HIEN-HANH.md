# Animation hiện hành — 07/12/2026

Nguồn đã duyệt: `consolidated-26-10-6.4`. Các hiệu ứng runtime bổ sung dưới đây đã vào Unity, không còn chỉ là HTML preview.

| Vệ binh | Đánh thường | Kỹ năng sau ba đòn đánh thường |
| --- | --- | --- |
| Cung thủ Gió | Một tên gió, giữ hình/cánh tay đã chọn | Liên Xạ trên không: bay lên, đôi cánh thuần gió, bắn 5 tên rồi đáp |
| Hỏa Tinh | Một cầu lửa | Hỏa Tâm Bộc Phá: cả cánh tay tụ/quăng cầu lửa; prefab phát kỹ năng 1,4×, giữ tỷ lệ thân/chân |
| Băng Lam | Đòn băng theo clip đã chọn | Bão Tuyết Xoáy 360°, tác động/đóng băng các địch trong phạm vi |
| Lôi Vũ | Đòn sét theo clip đã chọn | Lôi Vân Phân Nhánh: mây trên đầu pháp sư, một đợt sét tới mỗi quái trong tầm, mỗi mục tiêu nhận một lần |

Mỗi quân có ba cấp sao. Sảnh Vệ Binh xem thông số 1/2/3 sao và dùng cùng hệ thống chiến đấu/VFX để trình diễn; không ghép chồng tướng từ lượt xem trước.

Sáu quái giữ bộ di chuyển/trúng đòn/chết/đóng băng: Slime xanh ngọc, Sói, Rùa Đá Giáp, Bọ Hung Gai, Dơi, Rắn Chúa Hắc Thạch. Boss cuối dùng tạo hình Rắn Chúa đã duyệt, phóng tỷ lệ đồng đều.

Ba phép người chơi: Thiên Thạch/Bão Gió áp dụng cho quái đang sống trên toàn map; Bão Gió hất tung rồi làm chậm. Kết Giới neo tại thành và có tối đa hai lượt chặn. Kỹ năng riêng của quân và hồi chiêu ba phép là hai cơ chế khác nhau.

## Dữ liệu chuẩn

- `Unity/VeBinhCoThach/Assets/_Project/Art/SelectedAnimations`: 147 atlas được kiểm tra bằng manifest.
- `Assets/_Project/SourceData/selected-animations.json` trong project Unity: 52 clip đầu vào, 2.621 khung.
- `Assets/_Project/ScriptableObjects/SelectedAnimations/Library.asset`: clip runtime và phần VFX/portrait dùng chung; không coi mỗi clip phụ là một động tác thiết kế mới.
- [Manifest import animation](selected-animation-import-manifest.json) và [manifest nguồn map/UI](asset-import-manifest.json).
- Viewer chuẩn cục bộ: `outputs/tong-hop-animation-da-chot-31-10`, cùng ZIP. Git chứa asset runtime, không chứa outputs hoặc gói animation đã loại.

Không chạy `Generate` hoặc import lại foundation để xem game. Chỉ chạy các menu cài nội dung khi chủ động tái dựng. Kiểm tra thường dùng `tools/validate_assets.py` và `tools/Unity.ps1 -Task Verify`/MCP.

## Bằng chứng

Kiểm tra nguồn/atlas/bốn map ngày 07/12 đạt; xem [workspace-cleanup.json](release-evidence/workspace-cleanup.json). Hành vi Lôi Vân có [bằng chứng riêng](release-evidence/lightning-branch.json); phép toàn map có [global-spells.json](release-evidence/global-spells.json). Các mốc có ngày là phạm vi tại lần kiểm tra đó, không thay cho video/đo hiệu năng Android mới.
