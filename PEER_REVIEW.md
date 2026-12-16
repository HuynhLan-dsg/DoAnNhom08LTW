# ĐÁNH GIÁ CHÉO THÀNH VIÊN & KIỂM TRA MÃ NGUỒN (PEER REVIEW)

- **Đề tài:** Website Quản Lý Phụ Kiện Điện Thoại (`TLTStore` / `DoAnNhom08LTW`)
- **Công nghệ:** ASP.NET Core 8.0 MVC, Entity Framework Core, SQL Server (`QuanLyPhuKienDienThoai` / `vanlan25`)
- **Kiến trúc:** MVC + Service + Repository Pattern
- **Nhóm thực hiện:** Nhóm 08 (3 thành viên)
- **Ngày đánh giá:** 17/12/2026

---

## 1. Bảng đánh giá chéo mức độ hoàn thành công việc

| STT | Thành viên | Branch Git | Module & Tài liệu phụ trách | Tỷ lệ khối lượng | Mức độ hoàn thành | Đánh giá chất lượng & Tinh thần hợp tác | Điểm đề xuất |
| :-: | :--- | :--- | :--- | :---: | :---: | :--- | :---: |
| 1 | **Huỳnh Văn Lân** | `feature/account-system` | **Tài khoản & Hệ thống:** `TaiKhoan`, `IAccountRepository`/`Service`, `AccountController`, `Views/Account`, Authentication/Authorization (Cookie & Google OAuth), `BlockAdminFromUserPagesFilter`, Logging, Middleware, deploy hosting Somee.com (`README.md`, `DECISIONS.md`) | ~33% | Hoàn thành | Nắm vững kiến trúc hệ thống, xử lý triệt để các vấn đề tích hợp (Google OAuth, phân quyền Admin/User, deploy SQL Server & web lên Somee), chủ động hỗ trợ review code cho nhóm. | 10/10 |
| 2 | **Nguyễn Minh Thư** | `feature/product-shopping` | **Sản phẩm & Mua hàng:** `DanhMuc`, `KhuyenMai`, `SanPham`, `IProductRepository`/`Service`, `HomeController`, `ProductController`, `CartController`, Shared UI (`_Layout_user`, `_Header`, `_Footer`, `_SearchBar`, `_Pagination`), Responsive UI (`TESTPLAN.md`) | ~34% | Hoàn thành | Xây dựng đầy đủ luồng mua sắm từ trang chủ, tìm kiếm, lọc sản phẩm đến giỏ hàng & đặt hàng; giao diện đồng bộ và tương thích tốt trên Desktop/Tablet/Mobile. | 10/10 |
| 3 | **Phan Chí Thành** | `feature/admin-dashboard` | **Admin & Đơn hàng:** `DonHang`, `ChiTietDonHang`, `ICategoryRepository`/`Service`, `IOrderRepository`/`Service`, các Controller & View trong `Areas/Admin` (`Dashboard`, `Category`, `Product`, `Promotion`, `Order`), `CartSummaryViewComponent`, `NotificationViewComponent` (`ARCHITECTURE.md`) | ~33% | Hoàn thành | Hoàn thiện trọn vẹn khu vực quản trị CRUD danh mục, sản phẩm (xóa mềm, tồn kho), khuyến mãi, duyệt đơn hàng, thống kê doanh thu Dashboard và các ViewComponent dùng chung. | 10/10 |

---

## 2. Đánh giá chi tiết từng thành viên

### 2.1. Huỳnh Văn Lân (`feature/account-system`)
- **Điểm mạnh:**
  - Tổ chức đúng chuẩn kiến trúc `Model → Repository → Service → Controller → View` cho module `TaiKhoan`.
  - Xử lý an toàn xác thực người dùng bằng Cookie Authentication kết hợp `PasswordHasher<TaiKhoan>`, tích hợp đăng nhập Google OAuth 2.0 và kiểm tra trạng thái khóa/mở khóa tài khoản.
  - Xây dựng bộ lọc phân quyền `BlockAdminFromUserPagesFilter` ngăn tài khoản `Admin` truy cập nhầm vào trang mua sắm khách hàng, đảm bảo tách biệt vai trò rõ ràng.
  - Đưa toàn bộ hệ thống và cơ sở dữ liệu lên môi trường thực tế (`http://huynhlan.somee.com`) vận hành ổn định.
- **Đề xuất cải thiện:** Tiếp tục rà soát các thông số cấu hình nhạy cảm (`ConnectionStrings`, `ClientSecret`) trước khi bàn giao mã nguồn công khai.

### 2.2. Nguyễn Minh Thư (`feature/product-shopping`)
- **Điểm mạnh:**
  - Phụ trách khối lượng giao diện người dùng lớn (~34%), tổ chức tốt các Partial View dùng chung (`_Header.cshtml`, `_Footer.cshtml`, `_SearchBar.cshtml`, `_Pagination.cshtml`).
  - Các chức năng cốt lõi của khách hàng (hiển thị sản phẩm nổi bật/mới/khuyến mãi, tìm kiếm theo từ khóa, lọc theo danh mục & thương hiệu, cập nhật giỏ hàng và tạo đơn hàng) hoạt động mạch lạc.
  - Phối hợp hiệu quả trong việc hoàn thiện menu điều hướng responsive (`#navMobileDrawer`) trên thiết bị di động và kiểm thử theo `TESTPLAN.md`.
- **Đề xuất cải thiện:** Có thể bổ sung thêm hiệu ứng loading/thông báo toast khi thêm nhanh sản phẩm vào giỏ hàng để tăng trải nghiệm người dùng.

### 2.3. Phan Chí Thành (`feature/admin-dashboard`)
- **Điểm mạnh:**
  - Thiết kế và triển khai mạch lạc toàn bộ khu vực `Areas/Admin` với 5 Controller (`Dashboard`, `Category`, `Product`, `Promotion`, `Order`), phân tách rõ nghiệp vụ qua `ICategoryService` và `IOrderService`.
  - Xử lý tốt nghiệp vụ xóa mềm sản phẩm, quản lý số lượng tồn kho và luồng cập nhật trạng thái đơn hàng (xác nhận, hủy đơn, giao hàng) đồng bộ với thanh toán `COD`, `ChuyenKhoan`, và `QR`.
  - Xây dựng `CartSummaryViewComponent` và `NotificationViewComponent` giúp tái sử dụng mượt mà trên thanh điều hướng chính.
- **Đề xuất cải thiện:** Bổ sung thêm bộ lọc theo khoảng ngày trên biểu đồ thống kê doanh thu ở `DashboardController` để quản trị viên theo dõi linh hoạt hơn.

---

## 3. Kết quả kiểm tra quy trình Git & Chất lượng mã nguồn (Code Review)

- **Tuân thủ phân nhánh Git:** Cả 3 thành viên đều phát triển trên branch riêng (`feature/account-system`, `feature/product-shopping`, `feature/admin-dashboard`), thực hiện commit theo từng chức năng và tạo Pull Request review chéo trước khi merge vào `main`.
- **Tính nhất quán kiến trúc:** Toàn bộ các module đều áp dụng thống nhất Dependency Injection với cặp `Interface – Implementation` ở cả hai tầng Repository và Service, hạn chế truy vấn trực tiếp `ApplicationDbContext` tại Controller.
- **Kết luận chung:** Nhóm 08 phối hợp đồng đều (~33% – 34% mỗi thành viên), hoàn thành đầy đủ các hạng mục kỹ thuật lẫn bộ tài liệu dự án (`README.md`, `DECISIONS.md`, `TESTPLAN.md`, `ARCHITECTURE.md`, `TASKS.md`, `MEETING_NOTES.md`, `PEER_REVIEW.md`) đúng tiến độ đề ra.