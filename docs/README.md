# Tài liệu dự án

Bắt đầu từ [bản đã chốt hiện hành](CURRENT-STATE.md), [README](../README.md) và [cấu trúc thư mục](FOLDER-SCOPE.md).

- [Unity MCP](UNITY-MCP-WORKFLOW.md), [khôi phục dependency](DEPENDENCIES.md).
- [API](API.md), [Deep Learning hiện hành](../dl/README.md).
- [Chiến dịch bốn map](FOUR-MAP-CAMPAIGN.md), [animation đã chốt](ANIMATION-HIEN-HANH.md).
- [Kế hoạch](KE-HOACH-14-NGAY.md), [backlog](BACKLOG.md), [kiểm thử](TEST-PLAN.md), [quyết định](DECISIONS.md).
- `release-evidence/`: bằng chứng gọn có ngày đi kèm mã nguồn; xem [mục lục bằng chứng](release-evidence/README.md). Giữ số đo gốc, không sửa lịch sử thành kết quả mới.
- `../archive/docs/history/`: báo cáo triển khai/kiểm tra theo thời điểm; không dùng các trạng thái cũ làm mô tả hiện tại.
- Các tệp `*-manifest.json` và `*-inventory.json`: nguồn asset, hash và danh mục dependency phục vụ kiểm tra/khôi phục.

Kết quả chạy thực tế nằm tại `../evidence/`. Ảnh/log MCP của bản cập nhật hiện tại ở `Unity/VeBinhCoThach/evidence/`; các đợt cũ đã chuyển vào `../archive/unity-evidence/`.
