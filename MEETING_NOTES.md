# BIÊN BẢN HỌP NHÓM — DỰ ÁN TLTSTORE (DoAnNhom08LTW)

- **Dự án:** Website bán phụ kiện điện thoại TLTStore (`DoAnNhom08LTW`)
- **Môn học:** Lập trình Web (ASP.NET Core 8.0 MVC)
- **Thời gian:** 16/12/2026 – 17/12/2026
- **Người ghi biên bản:** Huỳnh Văn Lân
- **Mục tiêu buổi họp:** Triển khai (Deploy) hệ thống lên hosting Somee.com, đồng bộ cơ sở dữ liệu SQL Server, hoàn thiện xác thực Google OAuth, thanh toán QR, giao diện mobile và phân quyền quản trị.

---

## 1. Nội dung công việc đã hoàn thành

### 1.1. Triển khai cơ sở dữ liệu lên Somee (`vanlan25`)
- Khởi tạo database SQL Server `vanlan25` trên Somee (`vanlan25.mssql.somee.com`).
- Xử lý xung đột bảng cũ, nạp đầy đủ 8 bảng dữ liệu (`TaiKhoan`, `DanhMuc`, `KhuyenMai`, `SanPham`, `Voucher`, `DonHang`, `ChiTietDonHang`, `ThongBao`) cùng dữ liệu mẫu.
- Cập nhật ràng buộc `CK_DonHang_ThanhToan` trên bảng `dbo.DonHang` để hỗ trợ đầy đủ 3 phương thức: `COD`, `ChuyenKhoan`, và `QR`.
- Cấu hình chuỗi kết nối trong `appsettings.json` (kèm `TrustServerCertificate=True`) trỏ trực tiếp tới server Somee.

### 1.2. Đăng nhập bằng Google OAuth 2.0
- Bổ sung phương thức `LoginOrCreateGoogleUserAsync` trong `IAccountService` và `AccountService` sử dụng `IAccountRepository` và `PasswordHasher<TaiKhoan>` để tự động tạo tài khoản khách hàng mới (hoặc kiểm tra trạng thái khóa `DangHoatDong`) khi đăng nhập qua Google.
- Cập nhật `GoogleResponse` trong `AccountController` gọi qua tầng Service thay vì truy vấn trực tiếp DbContext.
- Cấu hình **Authorized JavaScript origins** (`http://huynhlan.somee.com`, `http://www.huynhlan.somee.com`) và **Authorized redirect URIs** (`/signin-google`) trên Google Cloud Console để xử lý lỗi `redirect_uri_mismatch`.

### 1.3. Đóng gói (Publish) & Đưa mã nguồn lên Somee
- Đóng gói dự án ở chế độ `Release` ra thư mục `D:\Publish_TLTStore`.
- Khắc phục lỗi khóa file `.dll` (`System.UnauthorizedAccessException`) trên File Manager bằng thao tác dừng website (`STOP WEBSITE`) / đổi tên thư mục `runtimes` trước khi giải nén bản cập nhật mới lên `http://huynhlan.somee.com`.

### 1.4. Tinh chỉnh giao diện & Phân quyền hệ thống
- **Responsive Header (Mobile):** Sửa lỗi vỡ cỡ chữ logo `TLTStore` trên màn hình nhỏ và bổ sung JavaScript + CSS drawer (`#navMobileDrawer`) để nút menu 3 gạch (`.hamburger`) hoạt động mượt mà trên thiết bị di động.
- **Phân quyền Admin:** Xây dựng `BlockAdminFromUserPagesFilter` đăng ký toàn cục trong `Program.cs` để chặn tài khoản có vai trò `Admin` truy cập vào các trang mua sắm của khách hàng (`Home`, `Product`, giỏ hàng) và tự động điều hướng về `Admin/Dashboard/Index`.

---

## 2. Các vấn đề tồn đọng & Hướng xử lý tiếp theo

| STT | Hạng mục | Trạng thái | Hướng xử lý / Kiểm tra |
| :-: | :--- | :--- | :--- |
| 1 | Kiểm thử toàn diện luồng đặt hàng & thanh toán QR trên domain `huynhlan.somee.com` | Đang thực hiện | Quét mã QR thực tế bằng điện thoại để xác nhận tự động chuyển trang qua SignalR trên môi trường production. |
| 2 | Kiểm tra ổn định đăng nhập Google OAuth trên cả `http` và `https` | Đang thực hiện | Đối chiếu `ClientId` trong `appsettings.json` trên Somee và xác nhận redirect sau khi Google đồng bộ cấu hình. |
| 3 | Dọn dẹp file tạm trên hosting Somee | Chờ thực hiện | Xóa thư mục dự