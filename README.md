# nhóm 12
Phạm Thế Anh - 24810310424

Phạm Chí Dũng - 24810310433

Nguyễn Trung Dũng - 24810310634

# XÂY DỰNG PHẦN MỀM QUẢN LÝ SÂN BÓNG

1. Tổng quan

Ứng dụng desktop QuanLySanBong được xây dựng bằng C# WinForms (.NET), sử dụng In-Memory Database (dữ liệu mẫu nạp sẵn trong bộ nhớ) giúp cài đặt và chạy thử trực tiếp trên Visual Studio mà không cần cấu hình SQL Server. Hệ thống hỗ trợ theo dõi trạng thái sân theo thời gian thực, đặt sân – thanh toán hóa đơn, quản lý danh mục sân và thống kê doanh thu.

2. Cấu trúc mã nguồn

Program.cs: Điểm khởi chạy chương trình, mở màn hình chính frmMain.

Models.cs: Định nghĩa các lớp dữ liệu (Sân bóng, Đơn đặt sân, Hóa đơn, Dịch vụ).

FootballBUS.cs: Tầng xử lý nghiệp vụ tập trung (quản lý dữ liệu sân, tính tiền hóa đơn, kiểm tra trạng thái, tổng hợp doanh thu).

Nhóm giao diện WinForms: Gồm frmMain.cs (sơ đồ sân tổng quan), frmBookingBilling.cs (đặt sân & thanh toán), frmPitchManager.cs (quản lý sân CRUD) và frmAsyncAnalytics.cs (báo cáo & đồng bộ bất đồng bộ).

3. Hướng dẫn chạy và sử dụng

Khởi chạy: Mở dự án bằng Visual Studio 2022 và nhấn F5 để biên dịch và chạy ứng dụng.

Xem sơ đồ sân (frmMain): Màn hình chính hiển thị 8 sân mặc định (sân 5, 7, 11 người) phân biệt theo 3 màu: Xanh lá (Trống), Đỏ (Đang đá) và Vàng cam (Bảo trì), kèm đồng hồ thời gian thực ở thanh trạng thái.

Đặt sân & Thanh toán: Nhấn Đặt sân & Hóa đơn trên thanh công cụ (hoặc chọn trực tiếp một sân) để nhận sân, thêm dịch vụ đi kèm và thanh toán. Sơ đồ sân sẽ tự động đổi màu tương ứng sau khi xác nhận.

Quản lý danh mục sân: Mở Quản lý Sân (CRUD) để thêm mới, chỉnh sửa thông tin/giá thuê, xóa sân hoặc chuyển sang trạng thái bảo trì, sau đó chọn Làm mới sơ đồ để cập nhật.

Báo cáo & Đồng bộ (Async): Mở Báo cáo & Đồng bộ (Async) để chạy thống kê doanh thu. Tác vụ áp dụng kỹ thuật bất đồng bộ (async/await) giúp giao diện không bị treo trong quá trình xử lý.

4. Hướng phát triển

Hệ thống có thể dễ dàng mở rộng bằng cách bổ sung tầng kết nối cơ sở dữ liệu (SQL Server/SQLite) để lưu trữ lâu dài, thêm màn hình đăng nhập phân quyền (Quản trị viên / Nhân viên) và hỗ trợ xuất hóa đơn ra định dạng PDF/Excel.
