# Notebook huấn luyện đã chạy — lần 2

`03-train-quickdraw-zigzag.ipynb` là bản nguyên gốc người dùng gửi dưới tên `notebookd72e96018f.ipynb`, đã chạy trên Kaggle. Giữ nguyên mã, execution count, log và hình output; không chạy lại khi nhập vào dự án.

- Đã chạy đủ 14 cell code, không có output lỗi; 13 cell có output.
- Phiên: `gesture-quickdraw-zigzag-3class-v1-20261129-170821-018971`.
- 21.000 ảnh train, 4.500 validation, 4.500 test; ba lớp meteor/wind/barrier.
- Cấu hình tối đa 100 epoch; thực tế dừng sớm sau 28 epoch.
- Test accuracy 98,0667%; macro F1 98,0679%. Kết quả và hash model khớp `dl/approved`.

Chỉ mở notebook để đọc lại output, không cần Run All. Chạy lại là một lần huấn luyện mới và có thể thay đổi output. Đây là phép đo trên ba lớp Quick Draw đã biết, chưa chứng minh hiệu quả với mọi nét lạ hoặc nét vẽ Android.

Mã chính sách được giữ đầy đủ trong cell `POLICY_SOURCE` của notebook; tệp TXT hướng dẫn dùng Kaggle. Chỉ giữ một tệp notebook chính, bỏ bản mã policy chép riêng và ZIP xuất trùng. Bản mẫu chưa chạy được chuyển sang `archive/dl/notebook-templates/` ở gốc dự án.
