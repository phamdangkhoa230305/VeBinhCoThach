# Nguồn của model đã chốt

Model gốc từ lần train 2, phiên `gesture-quickdraw-zigzag-3class-v1-20261129-170821-018971`. `gesture.keras`, metadata và báo cáo ở `reports/` là bản chuẩn duy nhất; các bản byte-for-byte trùng ở thư mục experiments đã được bỏ ngày 06/12/2026.

Các tệp độc nhất từ cùng phiên được giữ tại `archive/dl/checkpoints/` và `archive/dl/training/` ở gốc dự án. Đây là kết quả gốc, không phải model hay số đo mới. Game/API vẫn nạp `backend/models/gesture.keras`; việc sắp xếp thư mục không huấn luyện lại hoặc thay trọng số.
