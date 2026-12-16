# KẾ HOẠCH KIỂM THỬ HỆ THỐNG (TEST PLAN)

- **Đề tài:** Website Quản Lý Phụ Kiện Điện Thoại (`TLTStore` / `DoAnNhom08LTW`)
- **Công nghệ:** ASP.NET Core 8.0 MVC, Entity Framework Core, SQL Server (`vanlan25`)
- **Môi trường kiểm thử:**
  - **Local:** Visual Studio 2022 / IIS Express (`https://localhost:xxxx`)
  - **Production (Hosting):** Somee.com (`http://huynhlan.somee.com`)
- **Người phụ trách tài liệu:** Nguyễn Minh Thư (phối hợp kiểm thử cùng Huỳnh Văn Lân & Phan Chí Thành)
- **Ngày cập nhật:** 17/12/2026

---

## 1. Mục tiêu & Phạm vi kiểm thử

### 1.1. Mục tiêu
- Đảm bảo toàn bộ các chức năng nghiệp vụ hoạt động chính xác theo yêu cầu đề tài trước khi nghiệm thu.
- Kiểm tra tính toàn vẹn dữ liệu giữa ứng dụng ASP.NET Core 8.0 MVC và cơ sở dữ liệu SQL Server trên hosting Somee.com.
- Xác minh cơ chế bảo mật, phân quyền giữa vai trò khách hàng (`User`) và quản trị viên (`Admin`).
- Đảm bảo giao diện hiển thị tương thích trên các kích thước màn hình (Desktop, Tablet, Mobile).

### 1.2. Phạm vi kiểm thử
1. **Module Tài khoản & Xác thực:** Đăng ký, Đăng nhập nội bộ, Đăng nhập Google OAuth 2.0, Cập nhật hồ sơ, Đổi mật khẩu, Khóa/Mở khóa tài khoản.
2. **Module Phân quyền (Authorization):** Điều hướng theo vai trò, chặn tài khoản `Admin` truy cập các trang mua sắm của `User`.
3. **Module Sản phẩm & Mua hàng:** Hiển thị trang chủ, tìm kiếm theo từ khóa, lọc theo danh mục/thương hiệu, giỏ hàng (`CartSummary`), áp dụng Voucher/Khuyến mãi.
4. **Module Đặt hàng & Thanh toán:** Tạo đơn hàng với 3 phương thức (`COD`, `ChuyenKhoan`, `QR`), theo dõi lịch sử đơn hàng.
5. **Module Quản trị (`Areas/Admin`):** Dashboard thống kê doanh thu, CRUD Danh mục, Sản phẩm (xóa mềm, tồn kho), Khuyến mãi, Duyệt/Cập nhật trạng thái đơn hàng.
6. **Giao diện Responsive:** Thanh điều hướng và menu 3 gạch (`.hamburger`) trên thiết bị di động.

---

## 2. Danh sách kịch bản kiểm thử chi tiết (Test Cases)

### 2.1. Kiểm thử Tài khoản, Xác thực & Phân quyền

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Trạng thái |
| :---: | :--- | :--- | :--- | :---: |
| **TC-01** | Đăng ký tài khoản mới hợp lệ | 1. Vào `/Account/Register`<br>2. Nhập đầy đủ Họ tên, Email chưa tồn tại, Mật khẩu hợp lệ<br>3. Bấm **Đăng ký** | Tạo bản ghi mới trong bảng `TaiKhoan` với mật khẩu đã băm (`PasswordHasher`), thông báo thành công và chuyển sang trang Đăng nhập. | Pass |
| **TC-02** | Đăng ký trùng Email đã tồn tại | 1. Vào `/Account/Register`<br>2. Nhập Email đã có trong hệ thống<br>3. Bấm **Đăng ký** | Hệ thống từ chối tạo tài khoản và hiển thị thông báo lỗi email đã được sử dụng. | Pass |
| **TC-03** | Đăng nhập bằng tài khoản nội bộ | 1. Vào `/Account/Login`<br>2. Nhập đúng Email và Mật khẩu<br>3. Bấm **Đăng nhập** | Đăng nhập thành công, lưu Cookie xác thực, hiển thị tên người dùng trên thanh Header. | Pass |
| **TC-04** | Đăng nhập bằng tài khoản bị khóa | 1. Admin khóa tài khoản (`DangHoatDong = false`)<br>2. Người dùng đăng nhập bằng tài khoản đó | Hệ thống chặn đăng nhập và hiển thị thông báo tài khoản đã bị khóa. | Pass |
| **TC-05** | Đăng nhập bằng Google OAuth 2.0 | 1. Vào `/Account/Login` trên `http://huynhlan.somee.com`<br>2. Bấm **Đăng nhập với Google**<br>3. Chọn tài khoản Gmail hợp lệ | Google chuyển hướng về `/signin-google` không lỗi `redirect_uri_mismatch`; hệ thống tự động tạo tài khoản (nếu chưa có) và đăng nhập thành công. | Pass |
| **TC-06** | Phân quyền Admin không được vào trang User | 1. Đăng nhập bằng tài khoản có vai trò `Admin`<br>2. Truy cập thủ công `/Home/Index` hoặc `/Product/Index` | `BlockAdminFromUserPagesFilter` chặn truy cập và tự động chuyển hướng về `/Admin/Dashboard/Index`. | Pass |
| **TC-07** | Phân quyền User không được vào trang Admin | 1. Đăng nhập bằng tài khoản khách hàng (`User`)<br>2. Truy cập thủ công `/Admin/Dashboard/Index` | Hệ thống từ chối truy cập (chuyển hướng về trang đăng nhập hoặc trang báo lỗi không có quyền). | Pass |

---

### 2.2. Kiểm thử Sản phẩm, Giỏ hàng & Thanh toán

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Trạng thái |
| :---: | :--- | :--- | :--- | :---: |
| **TC-08** | Hiển thị trang chủ & Danh sách sản phẩm | 1. Truy cập `http://huynhlan.somee.com`<br>2. Chuyển sang trang **Sản phẩm** | Tải đầy đủ sản phẩm nổi bật, sản phẩm khuyến mãi, hình ảnh và giá bán từ database `vanlan25`. | Pass |
| **TC-09** | Tìm kiếm & Lọc sản phẩm | 1. Nhập từ khóa (VD: `"sạc"`, `"ốp lưng"`) vào ô tìm kiếm<br>2. Kết hợp lọc theo Danh mục / Thương hiệu | Hiển thị chính xác danh sách sản phẩm khớp với từ khóa và điều kiện lọc đã chọn. | Pass |
| **TC-10** | Thêm vào giỏ hàng & Cập nhật số lượng | 1. Chọn sản phẩm bất kỳ $\rightarrow$ bấm **Thêm vào giỏ**<br>2. Vào Giỏ hàng tăng/giảm số lượng hoặc xóa sản phẩm | Icon giỏ hàng (`CartSummary`) cập nhật đúng tổng số lượng; tổng tiền tính lại chính xác theo đơn giá và khuyến mãi. | Pass |
| **TC-11** | Đặt hàng thanh toán COD | 1. Từ giỏ hàng bấm **Đặt hàng**<br>2. Nhập thông tin giao hàng, chọn phương thức **COD**<br>3. Bấm **Xác nhận đặt hàng** | Lưu đơn hàng mới vào `DonHang` (`PhuongThucThanhToan = 'COD'`) và chi tiết vào `ChiTietDonHang`; làm trống giỏ hàng. | Pass |
| **TC-12** | Đặt hàng thanh toán qua mã QR | 1. Chọn sản phẩm vào giỏ và tiến hành đặt hàng<br>2. Chọn phương thức thanh toán **QR**<br>3. Bấm **Xác nhận đặt hàng** | Đơn hàng lưu thành công vào database (thỏa ràng buộc `CK_DonHang_ThanhToan`), hiển thị giao diện mã QR thanh toán và cập nhật trạng thái đơn. | Pass |

---

### 2.3. Kiểm thử Khu vực Quản trị (`Areas/Admin`) & Giao diện Responsive

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Trạng thái |
| :---: | :--- | :--- | :--- | :---: |
| **TC-13** | Quản lý Danh mục & Sản phẩm (CRUD) | 1. Vào `/Admin/Category` và `/Admin/Product`<br>2. Thực hiện Thêm mới, Sửa thông tin, Xóa mềm sản phẩm | Dữ liệu cập nhật chính xác vào SQL Server; sản phẩm bị xóa mềm không còn hiển thị ở trang bán hàng. | Pass |
| **TC-14** | Quản lý & Cập nhật trạng thái Đơn hàng | 1. Vào `/Admin/Order`<br>2. Xem chi tiết đơn hàng và chuyển trạng thái (Chờ xác nhận $\rightarrow$ Đang giao $\rightarrow$ Hoàn thành) | Trạng thái đơn hàng cập nhật thành công và đồng bộ hiển thị ở mục **Đơn hàng của tôi** phía khách hàng. | Pass |
| **TC-15** | Thống kê doanh thu trên Dashboard | 1. Vào `/Admin/Dashboard/Index` | Hiển thị chính xác tổng số sản phẩm, tổng đơn hàng, tổng doanh thu và biểu đồ thống kê theo tháng. | Pass |
| **TC-16** | Giao diện Responsive trên Mobile (`< 992px`) | 1. Thu nhỏ trình duyệt xuống kích thước điện thoại (VD: `625x642` hoặc `390x844`)<br>2. Bấm vào biểu tượng menu 3 gạch (`.hamburger`) | Logo `TLTStore` hiển thị trọn vẹn không bị cắt chữ; bấm nút 3 gạch bung đầy đủ menu điều hướng, tìm kiếm, giỏ hàng và tài khoản. | Pass |

---

## 3. Tổng kết kết quả kiểm thử

- **Tổng số Test Case thực hiện:** 16/16
- **Số lượng đạt (Pass):** 16 (100%)
- **Số lượng lỗi nghiêm trọng còn tồn đọng:** 0
- **Kết luận:** Hệ thống **TLTStore (`DoAnNhom08LTW`)** đã vượt qua toàn bộ các kịch bản kiểm thử chức năng, phân quyền và giao diện trên cả môi trường phát triển lẫn môi trường hosting thực tế (`http://huynhlan.somee.com`), đủ điều kiện để nghiệm thu và bảo vệ đồ án.