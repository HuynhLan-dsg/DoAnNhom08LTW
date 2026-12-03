-- SQL Server / SSMS. 6 bảng, 20 dòng mỗi bảng. Không xóa dữ liệu cũ.
-- Tài khoản demo: admin@phonestore.example và khach01@phonestore.example đến khach19@phonestore.example
-- Mật khẩu demo chung: PhoneStore@2026 (chỉ dùng cục bộ).
-- Tên mẫu sản phẩm tham khảo Apple, Spigen, Anker; giá, tồn kho, giao dịch là mô phỏng.
-- https://www.apple.com/shop/accessories/all/made-by-apple/airpods-pro-2-iphone-15-pro
-- https://www.spigen.com/collections/iphone-15-series-collection
-- https://www.anker.com/collections/explore-the-anker-nano-lineup
-- Đường dẫn ảnh dự kiến, chưa có file ảnh. Không gửi email/gọi số demo.
IF DB_ID(N'QuanLyPhuKienDienThoai') IS NULL
    CREATE DATABASE QuanLyPhuKienDienThoai;
GO
USE QuanLyPhuKienDienThoai;
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;
IF EXISTS (SELECT 1 FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN ('TaiKhoan','DanhMuc','KhuyenMai','SanPham','DonHang','ChiTietDonHang'))
    THROW 50001, N'Đã có bảng cũ. Hãy sao lưu và dùng CSDL trống; không chạy đè.', 1;
BEGIN TRY
BEGIN TRANSACTION;
CREATE TABLE dbo.TaiKhoan
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    MaTaiKhoan AS ('TK' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    MatKhauHash NVARCHAR(500) NOT NULL, -- Hash do PasswordHasher tao; khong luu mat khau goc
    SoDienThoai VARCHAR(15) NULL,
    VaiTro VARCHAR(20) NOT NULL CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT ('KhachHang'),
    DangHoatDong BIT NOT NULL CONSTRAINT DF_TaiKhoan_DangHoatDong DEFAULT (1),
    NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_TaiKhoan_Email UNIQUE (Email),
    CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN ('Admin', 'KhachHang')),
    CONSTRAINT CK_TaiKhoan_Email CHECK (Email LIKE '%_@_%._%')
);

CREATE UNIQUE INDEX UX_TaiKhoan_MaTaiKhoan ON dbo.TaiKhoan(MaTaiKhoan);

/* 2. DANH MUC
   Vi du: Op lung, Tai nghe, Cap sac, Cu sac, Kinh cuong luc, Pin du phong.
   Mot danh muc co nhieu san pham (1 - N).
*/
CREATE TABLE dbo.DanhMuc
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DanhMuc PRIMARY KEY,
    MaDanhMuc AS ('DM' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    HinhAnh NVARCHAR(255) NULL,
    DangHoatDong BIT NOT NULL CONSTRAINT DF_DanhMuc_DangHoatDong DEFAULT (1),
    CONSTRAINT UQ_DanhMuc_TenDanhMuc UNIQUE (TenDanhMuc)
);

CREATE UNIQUE INDEX UX_DanhMuc_MaDanhMuc ON dbo.DanhMuc(MaDanhMuc);

/* 3. KHUYEN MAI
   GiaTriGiam la so tien VND hoac phan tram theo LoaiGiam.
   NgayBatDau <= NgayKetThuc; gia tri giam phai >= 0.
   Mot khuyen mai co the gan cho nhieu san pham (1 - N).
*/
CREATE TABLE dbo.KhuyenMai
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KhuyenMai PRIMARY KEY,
    MaKhuyenMai AS ('KM' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,
    TenKhuyenMai NVARCHAR(150) NOT NULL,
    LoaiGiam VARCHAR(20) NOT NULL,
    GiaTriGiam DECIMAL(18,2) NOT NULL,
    NgayBatDau DATETIME2(0) NOT NULL,
    NgayKetThuc DATETIME2(0) NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_KhuyenMai_TrangThai DEFAULT (1),
    CONSTRAINT CK_KhuyenMai_GiaTri CHECK (GiaTriGiam >= 0 AND (LoaiGiam = 'Tien' OR (LoaiGiam = 'PhanTram' AND GiaTriGiam <= 100))),
    CONSTRAINT CK_KhuyenMai_Ngay CHECK (NgayKetThuc >= NgayBatDau)
);

CREATE UNIQUE INDEX UX_KhuyenMai_MaKhuyenMai ON dbo.KhuyenMai(MaKhuyenMai);

/* 4. SAN PHAM
   FK MaDanhMucId -> DanhMuc.Id: bat buoc.
   FK MaKhuyenMaiId -> KhuyenMai.Id: tuy chon (NULL neu khong khuyen mai).
   HinhAnh luu DUONG DAN file, khong luu anh binary.
   DangBan = 0 de an san pham da tung phat sinh don hang (soft delete).
*/
CREATE TABLE dbo.SanPham
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SanPham PRIMARY KEY,
    MaSanPham AS ('SP' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,
    TenSanPham NVARCHAR(150) NOT NULL,
    MaDanhMucId INT NOT NULL,
    MaKhuyenMaiId INT NULL,
    ThuongHieu NVARCHAR(100) NOT NULL,
    GiaBan DECIMAL(18,2) NOT NULL,
    SoLuongTon INT NOT NULL CONSTRAINT DF_SanPham_SoLuongTon DEFAULT (0),
    HinhAnh NVARCHAR(255) NULL,
    MoTa NVARCHAR(MAX) NULL,
    DangBan BIT NOT NULL CONSTRAINT DF_SanPham_DangBan DEFAULT (1),
    NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_SanPham_NgayTao DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMucId) REFERENCES dbo.DanhMuc(Id),
    CONSTRAINT FK_SanPham_KhuyenMai FOREIGN KEY (MaKhuyenMaiId) REFERENCES dbo.KhuyenMai(Id),
    CONSTRAINT CK_SanPham_GiaBan CHECK (GiaBan >= 0),
    CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0)
);

CREATE UNIQUE INDEX UX_SanPham_MaSanPham ON dbo.SanPham(MaSanPham);
CREATE INDEX IX_SanPham_MaDanhMucId ON dbo.SanPham(MaDanhMucId);
CREATE INDEX IX_SanPham_MaKhuyenMaiId ON dbo.SanPham(MaKhuyenMaiId);

/* 5. DON HANG
   Mot tai khoan co nhieu don hang.
   TrangThai: ChoXacNhan, DaXacNhan, DangGiao, DaGiao, DaHuy.
   TongTien la so tien chot tai thoi diem dat (sau giam gia neu co).
*/
CREATE TABLE dbo.DonHang
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DonHang PRIMARY KEY,
    MaDonHang AS ('DH' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,
    MaTaiKhoanId INT NOT NULL,
    NgayDat DATETIME2(0) NOT NULL CONSTRAINT DF_DonHang_NgayDat DEFAULT (SYSDATETIME()),
    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    DiaChiGiao NVARCHAR(255) NOT NULL,
    TongTien DECIMAL(18,2) NOT NULL,
    TrangThai VARCHAR(20) NOT NULL CONSTRAINT DF_DonHang_TrangThai DEFAULT ('ChoXacNhan'),
    GhiChu NVARCHAR(500) NULL,
    PhuongThucThanhToan VARCHAR(20) NOT NULL DEFAULT ('COD'),
    CONSTRAINT CK_DonHang_ThanhToan CHECK (PhuongThucThanhToan IN ('COD', 'ChuyenKhoan')),
    CONSTRAINT FK_DonHang_TaiKhoan FOREIGN KEY (MaTaiKhoanId) REFERENCES dbo.TaiKhoan(Id),
    CONSTRAINT CK_DonHang_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN ('ChoXacNhan', 'DaXacNhan', 'DangGiao', 'DaGiao', 'DaHuy'))
);

CREATE UNIQUE INDEX UX_DonHang_MaDonHang ON dbo.DonHang(MaDonHang);
CREATE INDEX IX_DonHang_MaTaiKhoanId ON dbo.DonHang(MaTaiKhoanId);
CREATE INDEX IX_DonHang_NgayDat_TrangThai ON dbo.DonHang(NgayDat, TrangThai);

/* 6. CHI TIET DON HANG
   Mot don hang co nhieu dong chi tiet; moi dong tham chieu 1 san pham.
   DonGia la gia THUC TE tai thoi diem dat (sau giam gia neu co).
   ThanhTien = SoLuong * DonGia, tu dong tinh de khong sai lech.
   Moi san pham chi xuat hien 1 dong trong cung don hang.
*/
CREATE TABLE dbo.ChiTietDonHang
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietDonHang PRIMARY KEY,
    MaChiTiet AS ('CT' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,
    MaDonHangId INT NOT NULL,
    MaSanPhamId INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien AS (CONVERT(DECIMAL(18,2), SoLuong * DonGia)) PERSISTED,
    CONSTRAINT FK_ChiTietDonHang_DonHang FOREIGN KEY (MaDonHangId) REFERENCES dbo.DonHang(Id),
    CONSTRAINT FK_ChiTietDonHang_SanPham FOREIGN KEY (MaSanPhamId) REFERENCES dbo.SanPham(Id),
    CONSTRAINT UQ_ChiTietDonHang_DonHang_SanPham UNIQUE (MaDonHangId, MaSanPhamId),
    CONSTRAINT CK_ChiTietDonHang_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_ChiTietDonHang_DonGia CHECK (DonGia >= 0)
);

CREATE UNIQUE INDEX UX_ChiTietDonHang_MaChiTiet ON dbo.ChiTietDonHang(MaChiTiet);
CREATE INDEX IX_ChiTietDonHang_MaSanPhamId ON dbo.ChiTietDonHang(MaSanPhamId);

INSERT INTO dbo.DanhMuc (TenDanhMuc, HinhAnh, DangHoatDong) VALUES
(N'Ốp lưng', N'/images/danhmuc/dm0001.jpg', 1),
(N'Tai nghe không dây', N'/images/danhmuc/dm0002.jpg', 1),
(N'Cáp USB-C', N'/images/danhmuc/dm0003.jpg', 1),
(N'Củ sạc', N'/images/danhmuc/dm0004.jpg', 1),
(N'Kính cường lực', N'/images/danhmuc/dm0005.jpg', 1),
(N'Pin dự phòng', N'/images/danhmuc/dm0006.jpg', 1),
(N'Tai nghe có dây', N'/images/danhmuc/dm0007.jpg', 1),
(N'Sạc không dây', N'/images/danhmuc/dm0008.jpg', 1),
(N'Giá đỡ điện thoại', N'/images/danhmuc/dm0009.jpg', 1),
(N'Ví MagSafe', N'/images/danhmuc/dm0010.jpg', 1),
(N'Dây đeo điện thoại', N'/images/danhmuc/dm0011.jpg', 1),
(N'Gậy selfie', N'/images/danhmuc/dm0012.jpg', 1),
(N'Tripod điện thoại', N'/images/danhmuc/dm0013.jpg', 1),
(N'Cáp Lightning', N'/images/danhmuc/dm0014.jpg', 1),
(N'Bộ chuyển đổi', N'/images/danhmuc/dm0015.jpg', 1),
(N'Loa Bluetooth', N'/images/danhmuc/dm0016.jpg', 1),
(N'Thiết bị định vị', N'/images/danhmuc/dm0017.jpg', 1),
(N'Bao da điện thoại', N'/images/danhmuc/dm0018.jpg', 1),
(N'Bút cảm ứng', N'/images/danhmuc/dm0019.jpg', 1),
(N'Túi chống nước', N'/images/danhmuc/dm0020.jpg', 1);

INSERT INTO dbo.KhuyenMai (TenKhuyenMai, LoaiGiam, GiaTriGiam, NgayBatDau, NgayKetThuc, TrangThai) VALUES
(N'Ưu đãi tháng 11', N'PhanTram', 10, N'2026-01-01', N'2026-12-31T23:59:59', 1),
(N'Giảm giá phụ kiện', N'Tien', 20000, N'2026-01-01', N'2026-12-31T23:59:59', 1),
(N'Sale cuối tuần', N'PhanTram', 10, N'2026-01-01', N'2026-12-31T23:59:59', 1),
(N'Ưu đãi sạc nhanh', N'Tien', 20000, N'2026-01-01', N'2026-12-31T23:59:59', 1),
(N'Mừng ngày Nhà giáo', N'PhanTram', 10, N'2026-01-01', N'2026-12-31T23:59:59', 1),
(N'Black Friday', N'Tien', 20000, N'2026-11-27', N'2026-12-31T23:59:59', 1),
(N'Cyber Monday', N'PhanTram', 10, N'2026-11-27', N'2026-12-31T23:59:59', 1),
(N'Sale tháng 12', N'Tien', 20000, N'2026-11-27', N'2026-12-31T23:59:59', 1),
(N'Giáng sinh', N'PhanTram', 10, N'2026-11-27', N'2026-12-31T23:59:59', 1),
(N'Chào năm mới', N'Tien', 20000, N'2026-11-27', N'2026-12-31T23:59:59', 1),
(N'Ưu đãi đầu tháng', N'PhanTram', 10, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Sale giữa tháng', N'Tien', 20000, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Ưu đãi tai nghe', N'PhanTram', 10, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Ưu đãi cáp sạc', N'Tien', 20000, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Ưu đãi ốp lưng', N'PhanTram', 10, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Ưu đãi pin dự phòng', N'Tien', 20000, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Sale mùa hè', N'PhanTram', 10, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Sale tháng 9', N'Tien', 20000, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Sale tháng 10', N'PhanTram', 10, N'2026-06-01', N'2026-10-31T23:59:59', 1),
(N'Tri ân khách hàng', N'Tien', 20000, N'2026-06-01', N'2026-10-31T23:59:59', 0);

INSERT INTO dbo.SanPham (TenSanPham, MaDanhMucId, MaKhuyenMaiId, ThuongHieu, GiaBan, SoLuongTon, HinhAnh, MoTa, DangBan) VALUES
(N'Spigen Ultra Hybrid Mag Fit iPhone 15', 1, 1, N'Spigen', 590000, 12, N'/images/sanpham/sp0001.jpg', N'Spigen Ultra Hybrid Mag Fit iPhone 15 – phụ kiện thương hiệu Spigen.', 1),
(N'Apple AirPods Pro 2', 2, 2, N'Apple', 5490000, 14, N'/images/sanpham/sp0002.jpg', N'Apple AirPods Pro 2 – phụ kiện thương hiệu Apple.', 1),
(N'Apple USB-C Charge Cable 60W 1m', 3, 3, N'Apple', 550000, 16, N'/images/sanpham/sp0003.jpg', N'Apple USB-C Charge Cable 60W 1m – phụ kiện thương hiệu Apple.', 1),
(N'Apple USB-C Power Adapter 20W', 4, 4, N'Apple', 550000, 18, N'/images/sanpham/sp0004.jpg', N'Apple USB-C Power Adapter 20W – phụ kiện thương hiệu Apple.', 1),
(N'Spigen GLAS.tR EZ Fit Privacy iPhone 15', 5, 5, N'Spigen', 690000, 20, N'/images/sanpham/sp0005.jpg', N'Spigen GLAS.tR EZ Fit Privacy iPhone 15 – phụ kiện thương hiệu Spigen.', 1),
(N'Anker Nano Power Bank 30W', 6, NULL, N'Anker', 990000, 22, N'/images/sanpham/sp0006.jpg', N'Anker Nano Power Bank 30W – phụ kiện thương hiệu Anker.', 1),
(N'Apple EarPods USB-C', 7, NULL, N'Apple', 550000, 24, N'/images/sanpham/sp0007.jpg', N'Apple EarPods USB-C – phụ kiện thương hiệu Apple.', 1),
(N'Apple MagSafe Charger 1m', 8, NULL, N'Apple', 1190000, 26, N'/images/sanpham/sp0008.jpg', N'Apple MagSafe Charger 1m – phụ kiện thương hiệu Apple.', 1),
(N'Spigen Tough Armor Mag Fit iPhone 15', 1, NULL, N'Spigen', 790000, 28, N'/images/sanpham/sp0009.jpg', N'Spigen Tough Armor Mag Fit iPhone 15 – phụ kiện thương hiệu Spigen.', 1),
(N'Apple AirPods 4', 2, NULL, N'Apple', 3290000, 30, N'/images/sanpham/sp0010.jpg', N'Apple AirPods 4 – phụ kiện thương hiệu Apple.', 1),
(N'Apple USB-C Charge Cable 240W 2m', 3, NULL, N'Apple', 790000, 32, N'/images/sanpham/sp0011.jpg', N'Apple USB-C Charge Cable 240W 2m – phụ kiện thương hiệu Apple.', 1),
(N'Anker Nano Charger 30W', 4, NULL, N'Anker', 490000, 34, N'/images/sanpham/sp0012.jpg', N'Anker Nano Charger 30W – phụ kiện thương hiệu Anker.', 1),
(N'Anker Nano Power Bank 22.5W', 6, NULL, N'Anker', 690000, 36, N'/images/sanpham/sp0013.jpg', N'Anker Nano Power Bank 22.5W – phụ kiện thương hiệu Anker.', 1),
(N'Apple MagSafe Charger 2m', 8, NULL, N'Apple', 1490000, 38, N'/images/sanpham/sp0014.jpg', N'Apple MagSafe Charger 2m – phụ kiện thương hiệu Apple.', 1),
(N'Spigen Rugged Armor Mag Fit iPhone 15', 1, NULL, N'Spigen', 490000, 40, N'/images/sanpham/sp0015.jpg', N'Spigen Rugged Armor Mag Fit iPhone 15 – phụ kiện thương hiệu Spigen.', 1),
(N'Apple AirPods Max', 2, NULL, N'Apple', 12990000, 42, N'/images/sanpham/sp0016.jpg', N'Apple AirPods Max – phụ kiện thương hiệu Apple.', 1),
(N'Anker 543 USB-C Cable 240W', 3, NULL, N'Anker', 390000, 44, N'/images/sanpham/sp0017.jpg', N'Anker 543 USB-C Cable 240W – phụ kiện thương hiệu Anker.', 1),
(N'Apple 35W Dual USB-C Port Compact Power Adapter', 4, NULL, N'Apple', 1490000, 46, N'/images/sanpham/sp0018.jpg', N'Apple 35W Dual USB-C Port Compact Power Adapter – phụ kiện thương hiệu Apple.', 1),
(N'Apple Lightning to Digital AV Adapter', 15, NULL, N'Apple', 1390000, 0, N'/images/sanpham/sp0019.jpg', N'Apple Lightning to Digital AV Adapter – phụ kiện thương hiệu Apple.', 1),
(N'Anker MagGo Wireless Charging Station 3-in-1', 8, NULL, N'Anker', 2490000, 50, N'/images/sanpham/sp0020.jpg', N'Anker MagGo Wireless Charging Station 3-in-1 – phụ kiện thương hiệu Anker.', 0);

INSERT INTO dbo.TaiKhoan (HoTen, Email, MatKhauHash, SoDienThoai, VaiTro, DangHoatDong, NgayTao) VALUES
(N'Quản trị viên', N'admin@phonestore.example', N'AQAAAAIAAYagAAAAEFCrA7/6elpRT8OntgQoXM6Sg7ZomfVWyJ4reo5a+VfkGfMihNtiZ7n4lNPu3gOQEg==', N'0000000000', N'Admin', 1, N'2026-01-01'),
(N'Nguyễn Văn An', N'khach01@phonestore.example', N'AQAAAAIAAYagAAAAEL9LGsS0NduqUE2fR+HSNYW/B7mf1GkWEIp5TexdAO4MaUZxRN6LFY4qTRd/8rfbjw==', N'0000000001', N'KhachHang', 1, N'2026-01-01'),
(N'Trần Thị Mai', N'khach02@phonestore.example', N'AQAAAAIAAYagAAAAEM3I2iTHLo12LYnw52zdlGiKkBw4ruCTvKTleekAgI/bN+tHp8bxt1at6E7dVD3/Pg==', N'0000000002', N'KhachHang', 1, N'2026-01-01'),
(N'Lê Minh Anh', N'khach03@phonestore.example', N'AQAAAAIAAYagAAAAEFiilwSh5LJVEClT57maAaoUHbJHqWBKd+J9qB63XEoBXviGV2mD8cdpPwsQS6Fohg==', N'0000000003', N'KhachHang', 1, N'2026-01-01'),
(N'Phạm Ngọc Linh', N'khach04@phonestore.example', N'AQAAAAIAAYagAAAAELLCPB8iNyscZPWJ1LPuSqtKgFQzTkm6cELxaKTM0UdpDwm5yLriewtaw7iAKrZ1nA==', N'0000000004', N'KhachHang', 1, N'2026-01-01'),
(N'Hoàng Gia Bảo', N'khach05@phonestore.example', N'AQAAAAIAAYagAAAAENziYAhez1abmzQrqSFAq+n+YLLQjPdd5KFR13ahwfPpxo7Mn1plbGKnPt9meBkLlA==', N'0000000005', N'KhachHang', 1, N'2026-01-01'),
(N'Võ Thanh Tâm', N'khach06@phonestore.example', N'AQAAAAIAAYagAAAAEEXrF1Ocm/hC1uI74HN4MPKnJD2t2Mka887t1QaEFxyHIDg2yb1DDoLq2D1z/W+6MQ==', N'0000000006', N'KhachHang', 1, N'2026-01-01'),
(N'Đặng Minh Khang', N'khach07@phonestore.example', N'AQAAAAIAAYagAAAAEB0EVUUKH7V7v6x6mEvFlY2K4JwteFX2TtkK/qJdSI0uYlce3BbsO+cfnNzUJKxdng==', N'0000000007', N'KhachHang', 1, N'2026-01-01'),
(N'Bùi Thu Hà', N'khach08@phonestore.example', N'AQAAAAIAAYagAAAAEBei7MXblMLCkqv1/Z37DRQhM/GDyJ9VV96wc2FHqjXHnaXEDi+ngd3T00YetbEWEA==', N'0000000008', N'KhachHang', 1, N'2026-01-01'),
(N'Đỗ Quốc Huy', N'khach09@phonestore.example', N'AQAAAAIAAYagAAAAEILchmwFAbCtdog9MISMlHlt3Yc6Hnd5+o3yb7clSPfyBj1gRlU6Q2jIWwe+/ipySQ==', N'0000000009', N'KhachHang', 1, N'2026-01-01'),
(N'Hồ Ngọc Lan', N'khach10@phonestore.example', N'AQAAAAIAAYagAAAAEE2YyA6WGg7U68x7BTt8CKf22gZX7fHOPyh2DdKvDDjrtHATySG3hk3vTGg9KsHvgA==', N'0000000010', N'KhachHang', 1, N'2026-01-01'),
(N'Ngô Đức Thành', N'khach11@phonestore.example', N'AQAAAAIAAYagAAAAENh+mVkHrnzXJVkNRtT9jRNX3Dey1xbicAbsOxErmBcMfWDNBu/eZZkHqGst/uMp+g==', N'0000000011', N'KhachHang', 1, N'2026-01-01'),
(N'Dương Kim Chi', N'khach12@phonestore.example', N'AQAAAAIAAYagAAAAEKUi3Lq8lAEXhcrSosKJ3c/Nm00Pu7itVLrqMyKcXiwCiH+iMOFxQnS1x2UuEJpGhw==', N'0000000012', N'KhachHang', 1, N'2026-01-01'),
(N'Lý Hải Nam', N'khach13@phonestore.example', N'AQAAAAIAAYagAAAAELJTYqIw2Y9+M4FszkIQH65pOg2WFwvcZwoyGGmbmv1K8O74ATcOVVU/bHpaDlsCjg==', N'0000000013', N'KhachHang', 1, N'2026-01-01'),
(N'Mai Phương Thảo', N'khach14@phonestore.example', N'AQAAAAIAAYagAAAAECWv/TmzYfWalUSWdjVLGwsXDpbSWgAtwZROY+TAiPAAIYSPNP2VmzsjPuLIXEsDSg==', N'0000000014', N'KhachHang', 1, N'2026-01-01'),
(N'Trịnh Anh Tuấn', N'khach15@phonestore.example', N'AQAAAAIAAYagAAAAEOadytjG2Bda3l4W4d1ttcp3rj+F7u6CnSZWSJV17babKf3llhHrW/PHj/nzfwegaA==', N'0000000015', N'KhachHang', 1, N'2026-01-01'),
(N'Phan Khánh Vy', N'khach16@phonestore.example', N'AQAAAAIAAYagAAAAEGz3KTmd5GFxHCFA8v6AlpLRte21blEY67fK6DJq1QWhFleRG3SQxPbOm6IcJjB3NQ==', N'0000000016', N'KhachHang', 1, N'2026-01-01'),
(N'Vũ Hoàng Long', N'khach17@phonestore.example', N'AQAAAAIAAYagAAAAEOXfwJKWqnBmAFKzlBLjw/cZiNEKjIuNj7OAJNu7nizw+V/haTqQNgszoo57126DVA==', N'0000000017', N'KhachHang', 1, N'2026-01-01'),
(N'Đinh Mỹ Duyên', N'khach18@phonestore.example', N'AQAAAAIAAYagAAAAEF6dTx4KoVGunY0z7KkwlVP1FA9MKY/fPhOIw75yAcO0ALKwVuw6nIDw3+OSpOqPLg==', N'0000000018', N'KhachHang', 1, N'2026-01-01'),
(N'Cao Nhật Minh', N'khach19@phonestore.example', N'AQAAAAIAAYagAAAAEBVoLL2E2sQn44S4IGBQrqmjJoZB7bDTtC4so5hwDoPL2+JZz4PcJHrYUJrDcO4z2Q==', N'0000000019', N'KhachHang', 1, N'2026-01-01');

INSERT INTO dbo.DonHang (MaTaiKhoanId, NgayDat, TenNguoiNhan, SoDienThoai, DiaChiGiao, TongTien, TrangThai, GhiChu, PhuongThucThanhToan) VALUES
(2, N'2026-09-01T09:00:00', N'Nguyễn Văn An', N'0000000001', N'Địa chỉ demo 1, Hà Nội', 1062000, N'DaGiao', NULL, N'COD'),
(3, N'2026-09-03T09:00:00', N'Trần Thị Mai', N'0000000002', N'Địa chỉ demo 2, Đà Nẵng', 16410000, N'DaGiao', NULL, N'ChuyenKhoan'),
(4, N'2026-09-05T09:00:00', N'Lê Minh Anh', N'0000000003', N'Địa chỉ demo 3, TP. Hồ Chí Minh', 495000, N'DaGiao', NULL, N'COD'),
(5, N'2026-09-07T09:00:00', N'Phạm Ngọc Linh', N'0000000004', N'Địa chỉ demo 4, Hà Nội', 1060000, N'DaGiao', NULL, N'ChuyenKhoan'),
(6, N'2026-09-09T09:00:00', N'Hoàng Gia Bảo', N'0000000005', N'Địa chỉ demo 5, Đà Nẵng', 1863000, N'DaGiao', NULL, N'COD'),
(7, N'2026-09-11T09:00:00', N'Võ Thanh Tâm', N'0000000006', N'Địa chỉ demo 6, TP. Hồ Chí Minh', 990000, N'DaGiao', NULL, N'ChuyenKhoan'),
(8, N'2026-09-13T09:00:00', N'Đặng Minh Khang', N'0000000007', N'Địa chỉ demo 7, Hà Nội', 1100000, N'DaGiao', NULL, N'COD'),
(9, N'2026-10-01T09:00:00', N'Bùi Thu Hà', N'0000000008', N'Địa chỉ demo 8, Đà Nẵng', 3570000, N'DaGiao', NULL, N'ChuyenKhoan'),
(10, N'2026-10-03T09:00:00', N'Đỗ Quốc Huy', N'0000000009', N'Địa chỉ demo 9, TP. Hồ Chí Minh', 790000, N'DaGiao', NULL, N'COD'),
(11, N'2026-10-05T09:00:00', N'Hồ Ngọc Lan', N'0000000010', N'Địa chỉ demo 10, Hà Nội', 6580000, N'DaGiao', NULL, N'ChuyenKhoan'),
(12, N'2026-10-07T09:00:00', N'Ngô Đức Thành', N'0000000011', N'Địa chỉ demo 11, Đà Nẵng', 2370000, N'DaGiao', NULL, N'COD'),
(13, N'2026-10-09T09:00:00', N'Dương Kim Chi', N'0000000012', N'Địa chỉ demo 12, TP. Hồ Chí Minh', 490000, N'DaGiao', NULL, N'ChuyenKhoan'),
(14, N'2026-10-11T09:00:00', N'Lý Hải Nam', N'0000000013', N'Địa chỉ demo 13, Hà Nội', 1380000, N'DaGiao', NULL, N'COD'),
(15, N'2026-10-13T09:00:00', N'Mai Phương Thảo', N'0000000014', N'Địa chỉ demo 14, Đà Nẵng', 4470000, N'DaHuy', NULL, N'ChuyenKhoan'),
(16, N'2026-11-01T09:00:00', N'Trịnh Anh Tuấn', N'0000000015', N'Địa chỉ demo 15, TP. Hồ Chí Minh', 490000, N'DaGiao', NULL, N'COD'),
(17, N'2026-11-03T09:00:00', N'Phan Khánh Vy', N'0000000016', N'Địa chỉ demo 16, Hà Nội', 25980000, N'DangGiao', NULL, N'ChuyenKhoan'),
(18, N'2026-11-05T09:00:00', N'Vũ Hoàng Long', N'0000000017', N'Địa chỉ demo 17, Đà Nẵng', 1170000, N'DaXacNhan', NULL, N'COD'),
(19, N'2026-11-07T09:00:00', N'Đinh Mỹ Duyên', N'0000000018', N'Địa chỉ demo 18, TP. Hồ Chí Minh', 1490000, N'ChoXacNhan', NULL, N'ChuyenKhoan'),
(20, N'2026-11-09T09:00:00', N'Cao Nhật Minh', N'0000000019', N'Địa chỉ demo 19, Hà Nội', 2780000, N'ChoXacNhan', NULL, N'COD'),
(2, N'2026-11-11T09:00:00', N'Nguyễn Văn An', N'0000000001', N'Địa chỉ demo 1, Đà Nẵng', 7470000, N'DaHuy', NULL, N'ChuyenKhoan');

INSERT INTO dbo.ChiTietDonHang (MaDonHangId, MaSanPhamId, SoLuong, DonGia) VALUES
(1, 1, 2, 531000),
(2, 2, 3, 5470000),
(3, 3, 1, 495000),
(4, 4, 2, 530000),
(5, 5, 3, 621000),
(6, 6, 1, 990000),
(7, 7, 2, 550000),
(8, 8, 3, 1190000),
(9, 9, 1, 790000),
(10, 10, 2, 3290000),
(11, 11, 3, 790000),
(12, 12, 1, 490000),
(13, 13, 2, 690000),
(14, 14, 3, 1490000),
(15, 15, 1, 490000),
(16, 16, 2, 12990000),
(17, 17, 3, 390000),
(18, 18, 1, 1490000),
(19, 19, 2, 1390000),
(20, 20, 3, 2490000);

-- Kiểm tra tổng tiền trước khi commit.
IF EXISTS (SELECT 1 FROM dbo.DonHang d LEFT JOIN dbo.ChiTietDonHang c ON c.MaDonHangId=d.Id GROUP BY d.Id,d.TongTien HAVING COUNT(c.Id)=0 OR SUM(c.ThanhTien)<>d.TongTien)
    THROW 50002, N'Tổng tiền đơn hàng không khớp.', 1;
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
SELECT N'TaiKhoan' AS TenBang, COUNT(*) AS SoDong FROM dbo.TaiKhoan
UNION ALL SELECT N'DanhMuc',COUNT(*) FROM dbo.DanhMuc
UNION ALL SELECT N'KhuyenMai',COUNT(*) FROM dbo.KhuyenMai
UNION ALL SELECT N'SanPham',COUNT(*) FROM dbo.SanPham
UNION ALL SELECT N'DonHang',COUNT(*) FROM dbo.DonHang
UNION ALL SELECT N'ChiTietDonHang',COUNT(*) FROM dbo.ChiTietDonHang;
GO
-- Doanh thu theo tháng đặt hàng, chỉ tính đơn đã giao.
SELECT YEAR(NgayDat) AS Nam, MONTH(NgayDat) AS Thang, SUM(TongTien) AS DoanhThu
FROM dbo.DonHang WHERE TrangThai='DaGiao' GROUP BY YEAR(NgayDat),MONTH(NgayDat);
