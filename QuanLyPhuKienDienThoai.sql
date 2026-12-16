
CREATE DATABASE QuanLyPhuKienDienThoai;
GO

USE QuanLyPhuKienDienThoai;
GO

-- ==================== 1. TÀI KHOẢN ====================

CREATE TABLE dbo.TaiKhoan
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,

    MaTaiKhoan AS ('TK' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,

    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    MatKhauHash NVARCHAR(500) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,

    VaiTro VARCHAR(20) NOT NULL
        CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT ('KhachHang'),

    DangHoatDong BIT NOT NULL
        CONSTRAINT DF_TaiKhoan_DangHoatDong DEFAULT (1),

    NgayTao DATETIME2(0) NOT NULL
        CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT (SYSDATETIME()),

    CONSTRAINT UQ_TaiKhoan_Email UNIQUE (Email),

    CONSTRAINT CK_TaiKhoan_VaiTro
    CHECK (VaiTro IN ('Admin', 'KhachHang')),

    CONSTRAINT CK_TaiKhoan_Email
    CHECK (Email LIKE '%_@_%._%')
);

CREATE UNIQUE INDEX UX_TaiKhoan_MaTaiKhoan
ON dbo.TaiKhoan(MaTaiKhoan);


-- ==================== 2. DANH MỤC ====================

CREATE TABLE dbo.DanhMuc
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DanhMuc PRIMARY KEY,

    MaDanhMuc AS ('DM' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,

    TenDanhMuc NVARCHAR(100) NOT NULL,
    HinhAnh NVARCHAR(255) NULL,

    DangHoatDong BIT NOT NULL
        CONSTRAINT DF_DanhMuc_DangHoatDong DEFAULT (1),

    CONSTRAINT UQ_DanhMuc_TenDanhMuc
    UNIQUE (TenDanhMuc)
);

CREATE UNIQUE INDEX UX_DanhMuc_MaDanhMuc
ON dbo.DanhMuc(MaDanhMuc);


-- ==================== 3. KHUYẾN MÃI ====================

CREATE TABLE dbo.KhuyenMai
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KhuyenMai PRIMARY KEY,

    MaKhuyenMai AS ('KM' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,

    TenKhuyenMai NVARCHAR(150) NOT NULL,
    LoaiGiam VARCHAR(20) NOT NULL,
    GiaTriGiam DECIMAL(18,2) NOT NULL,
    NgayBatDau DATETIME2(0) NOT NULL,
    NgayKetThuc DATETIME2(0) NOT NULL,

    TrangThai BIT NOT NULL
        CONSTRAINT DF_KhuyenMai_TrangThai DEFAULT (1),

    CONSTRAINT CK_KhuyenMai_GiaTri CHECK
    (
        GiaTriGiam >= 0
        AND
        (
            LoaiGiam = 'Tien'
            OR (LoaiGiam = 'PhanTram' AND GiaTriGiam <= 100)
        )
    ),

    CONSTRAINT CK_KhuyenMai_Ngay
    CHECK (NgayKetThuc >= NgayBatDau)
);

CREATE UNIQUE INDEX UX_KhuyenMai_MaKhuyenMai
ON dbo.KhuyenMai(MaKhuyenMai);


-- ==================== 4. SẢN PHẨM ====================

CREATE TABLE dbo.SanPham
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SanPham PRIMARY KEY,

    MaSanPham AS ('SP' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,

    TenSanPham NVARCHAR(150) NOT NULL,
    MaDanhMucId INT NOT NULL,
    MaKhuyenMaiId INT NULL,
    ThuongHieu NVARCHAR(100) NOT NULL,
    GiaBan DECIMAL(18,2) NOT NULL,

    SoLuongTon INT NOT NULL
        CONSTRAINT DF_SanPham_SoLuongTon DEFAULT (0),

    HinhAnh NVARCHAR(255) NULL,
    MoTa NVARCHAR(MAX) NULL,

    DangBan BIT NOT NULL
        CONSTRAINT DF_SanPham_DangBan DEFAULT (1),

    NgayTao DATETIME2(0) NOT NULL
        CONSTRAINT DF_SanPham_NgayTao DEFAULT (SYSDATETIME()),

    CONSTRAINT FK_SanPham_DanhMuc
    FOREIGN KEY (MaDanhMucId) REFERENCES dbo.DanhMuc(Id),

    CONSTRAINT FK_SanPham_KhuyenMai
    FOREIGN KEY (MaKhuyenMaiId) REFERENCES dbo.KhuyenMai(Id),

    CONSTRAINT CK_SanPham_GiaBan
    CHECK (GiaBan >= 0),

    CONSTRAINT CK_SanPham_SoLuongTon
    CHECK (SoLuongTon >= 0)
);

CREATE UNIQUE INDEX UX_SanPham_MaSanPham
ON dbo.SanPham(MaSanPham);

CREATE INDEX IX_SanPham_MaDanhMucId
ON dbo.SanPham(MaDanhMucId);

CREATE INDEX IX_SanPham_MaKhuyenMaiId
ON dbo.SanPham(MaKhuyenMaiId);


-- ==================== 5. VOUCHER ====================

CREATE TABLE dbo.Voucher
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Voucher PRIMARY KEY,

    MaVoucher VARCHAR(30) NOT NULL UNIQUE,
    TenVoucher NVARCHAR(150) NOT NULL,
    LoaiGiam VARCHAR(20) NOT NULL,
    GiaTriGiam DECIMAL(18,2) NOT NULL,
    DonHangToiThieu DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamToiDa DECIMAL(18,2) NULL,
    SoLuong INT NOT NULL DEFAULT 0,
    NgayBatDau DATETIME2(0) NOT NULL,
    NgayKetThuc DATETIME2(0) NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_Voucher_GiaTri CHECK
    (
        GiaTriGiam > 0
        AND
        (
            LoaiGiam = 'Tien'
            OR (LoaiGiam = 'PhanTram' AND GiaTriGiam <= 100)
        )
    ),

    CONSTRAINT CK_Voucher_DonHangToiThieu
    CHECK (DonHangToiThieu >= 0),

    CONSTRAINT CK_Voucher_GiamToiDa
    CHECK (GiamToiDa IS NULL OR GiamToiDa > 0),

    CONSTRAINT CK_Voucher_SoLuong
    CHECK (SoLuong >= 0),

    CONSTRAINT CK_Voucher_Ngay
    CHECK (NgayKetThuc >= NgayBatDau)
);


-- ==================== 6. ĐƠN HÀNG ====================

CREATE TABLE dbo.DonHang
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DonHang PRIMARY KEY,

    MaDonHang AS ('DH' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,

    MaTaiKhoanId INT NOT NULL,

    NgayDat DATETIME2(0) NOT NULL
        CONSTRAINT DF_DonHang_NgayDat DEFAULT (SYSDATETIME()),

    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    DiaChiGiao NVARCHAR(255) NOT NULL,
    TongTien DECIMAL(18,2) NOT NULL,

    TrangThai VARCHAR(20) NOT NULL
        CONSTRAINT DF_DonHang_TrangThai DEFAULT ('ChoXacNhan'),

    GhiChu NVARCHAR(500) NULL,

    PhuongThucThanhToan VARCHAR(20) NOT NULL DEFAULT ('COD'),

    TrangThaiThanhToan VARCHAR(30) NOT NULL
        CONSTRAINT DF_DonHang_TrangThaiThanhToan
        DEFAULT ('ChuaThanhToan'),

    MaVoucherId INT NULL,

    TienGiamVoucher DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_DonHang_TienGiamVoucher DEFAULT 0,

    PhiVanChuyen DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_DonHang_PhiVanChuyen DEFAULT (0),

    MaYeuCau VARCHAR(36) NULL,

    -- Thông tin hủy đơn hàng
    LyDoHuy NVARCHAR(500) NULL,
    NgayHuy DATETIME2(0) NULL,
    NguoiHuy VARCHAR(20) NULL,

    CONSTRAINT FK_DonHang_TaiKhoan
    FOREIGN KEY (MaTaiKhoanId) REFERENCES dbo.TaiKhoan(Id),

    CONSTRAINT FK_DonHang_Voucher
    FOREIGN KEY (MaVoucherId) REFERENCES dbo.Voucher(Id),

    CONSTRAINT CK_DonHang_TongTien
    CHECK (TongTien >= 0),

    CONSTRAINT CK_DonHang_TienGiamVoucher
    CHECK (TienGiamVoucher >= 0),

    CONSTRAINT CK_DonHang_PhiVanChuyen
    CHECK (PhiVanChuyen >= 0),

    CONSTRAINT CK_DonHang_ThanhToan CHECK
    (
        PhuongThucThanhToan IN
        (
            'COD',
            'ChuyenKhoan',
            'QR'
        )
    ),

    CONSTRAINT CK_DonHang_TrangThai CHECK
    (
        TrangThai IN
        (
            'ChoXacNhan',
            'DaXacNhan',
            'DangGiao',
            'DaGiao',
            'DaHuy'
        )
    ),

    CONSTRAINT CK_DonHang_TrangThaiThanhToan CHECK
    (
        TrangThaiThanhToan IN
        (
            'ChuaThanhToan',
            'DaThanhToan',
            'DaHoanTien'
        )
    ),

    CONSTRAINT CK_DonHang_NguoiHuy CHECK
    (
        NguoiHuy IS NULL
        OR NguoiHuy IN ('KhachHang', 'Admin')
    )
);

CREATE UNIQUE INDEX UX_DonHang_MaDonHang
ON dbo.DonHang(MaDonHang);

CREATE INDEX IX_DonHang_MaTaiKhoanId
ON dbo.DonHang(MaTaiKhoanId);

CREATE INDEX IX_DonHang_NgayDat_TrangThai
ON dbo.DonHang(NgayDat, TrangThai);

CREATE UNIQUE INDEX UX_DonHang_MaYeuCau
ON dbo.DonHang(MaYeuCau)
WHERE MaYeuCau IS NOT NULL;


-- ==================== 7. CHI TIẾT ĐƠN HÀNG ====================

CREATE TABLE dbo.ChiTietDonHang
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietDonHang PRIMARY KEY,

    MaChiTiet AS ('CT' + CASE WHEN Id < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), Id), 4) ELSE CONVERT(VARCHAR(20), Id) END) PERSISTED,

    MaDonHangId INT NOT NULL,
    MaSanPhamId INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,

    ThanhTien AS
    (CONVERT(DECIMAL(18,2), SoLuong * DonGia)) PERSISTED,

    CONSTRAINT FK_ChiTietDonHang_DonHang
    FOREIGN KEY (MaDonHangId) REFERENCES dbo.DonHang(Id),

    CONSTRAINT FK_ChiTietDonHang_SanPham
    FOREIGN KEY (MaSanPhamId) REFERENCES dbo.SanPham(Id),

    CONSTRAINT UQ_ChiTietDonHang_DonHang_SanPham
    UNIQUE (MaDonHangId, MaSanPhamId),

    CONSTRAINT CK_ChiTietDonHang_SoLuong
    CHECK (SoLuong > 0),

    CONSTRAINT CK_ChiTietDonHang_DonGia
    CHECK (DonGia >= 0)
);

CREATE UNIQUE INDEX UX_ChiTietDonHang_MaChiTiet
ON dbo.ChiTietDonHang(MaChiTiet);

CREATE INDEX IX_ChiTietDonHang_MaSanPhamId
ON dbo.ChiTietDonHang(MaSanPhamId);


-- ==================== 8. THÔNG BÁO ====================

CREATE TABLE dbo.ThongBao
(
    Id INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_ThongBao PRIMARY KEY,

    MaTaiKhoanId INT NOT NULL,
    MaDonHangId INT NOT NULL,

    TieuDe NVARCHAR(150) NOT NULL,
    NoiDung NVARCHAR(500) NOT NULL,
    LoaiThongBao VARCHAR(30) NOT NULL,

    DaDoc BIT NOT NULL
        CONSTRAINT DF_ThongBao_DaDoc DEFAULT (0),

    NgayTao DATETIME2(0) NOT NULL
        CONSTRAINT DF_ThongBao_NgayTao DEFAULT (SYSDATETIME()),

    CONSTRAINT FK_ThongBao_TaiKhoan
    FOREIGN KEY (MaTaiKhoanId) REFERENCES dbo.TaiKhoan(Id),

    CONSTRAINT FK_ThongBao_DonHang
    FOREIGN KEY (MaDonHangId) REFERENCES dbo.DonHang(Id),

    CONSTRAINT CK_ThongBao_LoaiThongBao CHECK
    (
        LoaiThongBao IN
        (
            'DatHangThanhCong',
            'DaXacNhan',
            'DangGiao',
            'DaGiao',
            'KhachHangHuy',
            'AdminHuy'
        )
    )
);

-- Hỗ trợ lấy danh sách và đếm thông báo chưa đọc
CREATE INDEX IX_ThongBao_TaiKhoan_DaDoc_NgayTao
ON dbo.ThongBao(MaTaiKhoanId, DaDoc, NgayTao DESC);

-- Hỗ trợ truy vấn thông báo theo đơn hàng
CREATE INDEX IX_ThongBao_MaDonHangId
ON dbo.ThongBao(MaDonHangId);

-- Ngăn tạo trùng thông báo cùng loại cho một đơn hàng
CREATE UNIQUE INDEX UX_ThongBao_DonHang_LoaiThongBao
ON dbo.ThongBao(MaDonHangId, LoaiThongBao);

GO

-- ==================== 9. TÀI KHOẢN GOOGLE ====================

IF OBJECT_ID(N'dbo.TaiKhoanGoogle', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoanGoogle
    (
        Id INT IDENTITY(1,1) NOT NULL,

        MaTaiKhoanId INT NOT NULL,

        GoogleId VARCHAR(255) NOT NULL,

        NgayLienKet DATETIME2(0) NOT NULL
            CONSTRAINT DF_TaiKhoanGoogle_NgayLienKet
            DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_TaiKhoanGoogle
            PRIMARY KEY (Id),

        CONSTRAINT FK_TaiKhoanGoogle_TaiKhoan
            FOREIGN KEY (MaTaiKhoanId)
            REFERENCES dbo.TaiKhoan(Id),

        CONSTRAINT UQ_TaiKhoanGoogle_GoogleId
            UNIQUE (GoogleId),

        CONSTRAINT UQ_TaiKhoanGoogle_MaTaiKhoanId
            UNIQUE (MaTaiKhoanId)
    );

    PRINT N'Đã tạo bảng TaiKhoanGoogle thành công.';
END
ELSE
BEGIN
    PRINT N'Bảng TaiKhoanGoogle đã tồn tại, không tạo lại.';
END;
GO
-- ============================================================
--                         INSERT DỮ LIỆU
-- ============================================================

-- ==================== DANH MỤC ====================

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


-- ==================== KHUYẾN MÃI ====================

INSERT INTO dbo.KhuyenMai
(TenKhuyenMai, LoaiGiam, GiaTriGiam, NgayBatDau, NgayKetThuc, TrangThai)
VALUES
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


-- ==================== SẢN PHẨM ====================

INSERT INTO dbo.SanPham
(
    TenSanPham,
    MaDanhMucId,
    MaKhuyenMaiId,
    ThuongHieu,
    GiaBan,
    SoLuongTon,
    HinhAnh,
    MoTa,
    DangBan
)
VALUES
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

(N'Anker MagGo Wireless Charging Station 3-in-1', 8, NULL, N'Anker', 2490000, 50, N'/images/sanpham/sp0020.jpg', N'Anker MagGo Wireless Charging Station 3-in-1 – phụ kiện thương hiệu Anker.', 0),

(N'UGREEN Adjustable Phone Stand', 9, NULL, N'UGREEN', 190000, 30, N'/images/sanpham/sp0021.jpg', N'Giá đỡ điện thoại điều chỉnh góc nhìn.', 1),

(N'Apple FineWoven Wallet MagSafe', 10, NULL, N'Apple', 1590000, 15, N'/images/sanpham/sp0022.jpg', N'Ví đựng thẻ gắn mặt lưng điện thoại.', 1),

(N'Ringke Hand Strap', 11, NULL, N'Ringke', 150000, 40, N'/images/sanpham/sp0023.jpg', N'Dây đeo điện thoại cổ tay.', 1),

(N'Xiaomi Mi Selfie Stick Tripod', 12, NULL, N'Xiaomi', 390000, 25, N'/images/sanpham/sp0024.jpg', N'Gậy chụp ảnh selfie kết hợp chân đế.', 1),

(N'Ulanzi MT-44', 13, NULL, N'Ulanzi', 490000, 25, N'/images/sanpham/sp0025.jpg', N'Tripod có thể điều chỉnh chiều cao.', 1),

(N'Apple Lightning to USB Cable 1m', 14, NULL, N'Apple', 550000, 30, N'/images/sanpham/sp0026.jpg', N'Cáp sạc Lightning chiều dài 1m.', 1),

(N'JBL Go 4', 16, NULL, N'JBL', 1190000, 20, N'/images/sanpham/sp0027.jpg', N'Loa Bluetooth nhỏ gọn.', 1),

(N'Apple AirTag', 17, NULL, N'Apple', 790000, 30, N'/images/sanpham/sp0028.jpg', N'Thiết bị hỗ trợ tìm kiếm đồ vật cá nhân.', 1),

(N'Dux Ducis Skin Pro iPhone 15', 18, NULL, N'Dux Ducis', 290000, 30, N'/images/sanpham/sp0029.jpg', N'Bao da dạng nắp gập cho iPhone 15.', 1),

(N'Adonit Mini 4', 19, NULL, N'Adonit', 490000, 25, N'/images/sanpham/sp0030.jpg', N'Bút cảm ứng nhỏ gọn cho màn hình tương thích.', 1),

(N'JOTO Waterproof Phone Pouch', 20, NULL, N'JOTO', 190000, 40, N'/images/sanpham/sp0031.jpg', N'Túi bảo vệ điện thoại khi tiếp xúc với nước.', 1);


-- ==================== TÀI KHOẢN ====================

INSERT INTO dbo.TaiKhoan
(
    HoTen,
    Email,
    MatKhauHash,
    SoDienThoai,
    VaiTro,
    DangHoatDong,
    NgayTao
)
VALUES
(N'Quản trị viên', N'admin@gmail.com', N'AQAAAAIAAYagAAAAEDAKh7uXKiBZqzJHy5i51aPrcfrPFEZwE6wPnsG/ropC982+Lg+cuQVvgmIp9PPETw==', N'0000000000', N'Admin', 1, N'2026-01-01'),

(N'Nguyễn Văn An', N'khach01@gmail.com', N'AQAAAAIAAYagAAAAEGKTl1vW4wUUp2pcAg8tMizkY+lp20aJSos6CFXLYKgT2A+6HPKTS3MPqUnK5K3l3A==', N'0000000001', N'KhachHang', 1, N'2026-01-01'),

(N'Trần Thị Mai', N'khach02@gmail.com', N'AQAAAAIAAYagAAAAEJo73EZtMHkAKnxOsjv3varo4wM+x4RHaYkkZ/RoG6rhPDTy4+AdTTSvwsaSVr/TrA==', N'0000000002', N'KhachHang', 1, N'2026-01-01'),

(N'Lê Minh Anh', N'khach03@gmail.com', N'AQAAAAIAAYagAAAAEGMzPVkmSGy9pFnK2ZdTKtv+X/k7Ru06W/0svNvNNTMXegvVZr462I9k+9YkRqYO4A==', N'0000000003', N'KhachHang', 1, N'2026-01-01'),

(N'Phạm Ngọc Linh', N'khach04@gmail.com', N'AQAAAAIAAYagAAAAEAbUmcOuxPyNPIuMeX6CyMSI5Fy84WXA3cNp1TtTlMP/+A3GxiUcoEOg1k48Gr0ICQ==', N'0000000004', N'KhachHang', 1, N'2026-01-01'),

(N'Hoàng Gia Bảo', N'khach05@gmail.com', N'AQAAAAIAAYagAAAAEAkYzAskjZkvagsCUCHHfi0da0YbDvpURcSZcdZ9A2fmhJuq4PsypJbD9T1Xbq+Q7A==', N'0000000005', N'KhachHang', 1, N'2026-01-01'),

(N'Võ Thanh Tâm', N'khach06@gmail.com', N'AQAAAAIAAYagAAAAEI1OcMJx84Z0hIUKDH/PyoUEH43H8tJN8xDjxY3xkcoUEJl3vl4wOyrjon5hDJm3fQ==', N'0000000006', N'KhachHang', 1, N'2026-01-01'),

(N'Đặng Minh Khang', N'khach07@gmail.com', N'AQAAAAIAAYagAAAAECT6LlZ9ZUp1OPFKPNceU+YpdFDouROV0xjs/mWAIHxwMyGpE03T6sLdSfwf8mNMyQ==', N'0000000007', N'KhachHang', 1, N'2026-01-01'),

(N'Bùi Thu Hà', N'khach08@gmail.com', N'AQAAAAIAAYagAAAAEMq4fOSP72ifzJDXYUpIuhnaYraSpToolePC6LIq5JeK79QwGfw2FAiuiuToYuBwFA==', N'0000000008', N'KhachHang', 1, N'2026-01-01'),

(N'Đỗ Quốc Huy', N'khach09@gmail.com', N'AQAAAAIAAYagAAAAEIhO4266HhRATX3qHk6UE/TwF6LtWSRaPBSvApWLn893LexD1Oz9p4C4t3NdLhX7+g==', N'0000000009', N'KhachHang', 1, N'2026-01-01'),

(N'Hồ Ngọc Lan', N'khach10@gmail.com', N'AQAAAAIAAYagAAAAEMKoBlnnQDis1UJiXSIrdXbeNj77rGugZmVqozI3KDlV3bmw9XlWMMdwO58xPMpYuw==', N'0000000010', N'KhachHang', 1, N'2026-01-01'),

(N'Ngô Đức Thành', N'khach11@gmail.com', N'AQAAAAIAAYagAAAAEMbPpE5F2RoB7L6ZF7N/SxxRYT6NFLO6bYtsRB01Sf4w8hhLFBASuYMXrwg3O7VfNw==', N'0000000011', N'KhachHang', 1, N'2026-01-01'),

(N'Dương Kim Chi', N'khach12@gmail.com', N'AQAAAAIAAYagAAAAEI0xUsKPXxvau0J3Doeha0Nlx3i5Sy1BhdwjR7mo6feMCdhRlapi5X76ykUHhgTTlA==', N'0000000012', N'KhachHang', 1, N'2026-01-01'),

(N'Lý Hải Nam', N'khach13@gmail.com', N'AQAAAAIAAYagAAAAEFx2RbcklGjFVqueAHVD/n0ggUXOijP3fNGuVg1nPzbQo+FzEFQUTBZjGnrWLcOhSQ==', N'0000000013', N'KhachHang', 1, N'2026-01-01'),

(N'Mai Phương Thảo', N'khach14@gmail.com', N'AQAAAAIAAYagAAAAEO8I9P6bZpvO2j5pBJHcwfUsHx8mV9IwpF17E4NyDhXSrZCcDfg5vPurSo6nHvV6kg==', N'0000000014', N'KhachHang', 1, N'2026-01-01'),

(N'Trịnh Anh Tuấn', N'khach15@gmail.com', N'AQAAAAIAAYagAAAAEAq4GdzFlZfgFZ/nNtWpsmbQTG9jVBT6acWPuGpfxxBfNQZISYw2qo4t+uRXO140tA==', N'0000000015', N'KhachHang', 1, N'2026-01-01'),

(N'Phan Khánh Vy', N'khach16@gmail.com', N'AQAAAAIAAYagAAAAEOsEm3vMp0bOxt57KNZG4JiOupeRvfbWLJ10wDY+imedanmSfT8J57AGowCXVQcKGQ==', N'0000000016', N'KhachHang', 1, N'2026-01-01'),

(N'Vũ Hoàng Long', N'khach17@gmail.com', N'AQAAAAIAAYagAAAAEHZPwJULbejyfSkqZiRX21lTW3enMFTQqq69tAIhSnp+SCgWWgooclntekY4IdXw5g==', N'0000000017', N'KhachHang', 1, N'2026-01-01'),

(N'Đinh Mỹ Duyên', N'khach18@gmail.com', N'AQAAAAIAAYagAAAAENjgzg/7TrFWADoTzHI8UNp7nDkjolUK/evHXiJMSzx7ucc4kvEbfbiMTSycGpEE/g==', N'0000000018', N'KhachHang', 1, N'2026-01-01'),

(N'Cao Nhật Minh', N'khach19@gmail.com', N'AQAAAAIAAYagAAAAELwtswVbTUwk6ZyV904l/Zn47HD6quTxsDujsa/5kuWgpIUm70PXYpJpEbP4q2+jNw==', N'0000000019', N'KhachHang', 1, N'2026-01-01');


-- ==================== VOUCHER ====================

INSERT INTO dbo.Voucher
(
    MaVoucher,
    TenVoucher,
    LoaiGiam,
    GiaTriGiam,
    DonHangToiThieu,
    GiamToiDa,
    SoLuong,
    NgayBatDau,
    NgayKetThuc,
    TrangThai
)
VALUES

('GIAM20K', N'Giảm 20.000 đ',
'Tien', 20000, 200000, NULL, 100,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM50K', N'Giảm 50.000 đ',
'Tien', 50000, 500000, NULL, 100,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM100K', N'Giảm 100.000 đ',
'Tien', 100000, 1000000, NULL, 50,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM200K', N'Giảm 200.000 đ',
'Tien', 200000, 2000000, NULL, 30,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM500K', N'Giảm 500.000 đ',
'Tien', 500000, 5000000, NULL, 20,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM5', N'Giảm 5% đơn hàng',
'PhanTram', 5, 300000, 50000, 100,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM10', N'Giảm 10% đơn hàng',
'PhanTram', 10, 1000000, 150000, 50,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM15', N'Giảm 15% đơn hàng',
'PhanTram', 15, 2000000, 350000, 30,
'2026-12-01', '2026-12-31T23:59:59', 1),

('GIAM20', N'Giảm 20% đơn hàng',
'PhanTram', 20, 5000000, 700000, 20,
'2026-12-01', '2026-12-31T23:59:59', 1),

-- Voucher hết lượt sử dụng
('HETLUOT', N'Voucher đã hết lượt sử dụng',
'Tien', 50000, 300000, NULL, 0,
'2026-12-01', '2026-12-31T23:59:59', 1),

-- Voucher hết hạn
('HETHAN', N'Voucher đã hết hạn',
'Tien', 50000, 300000, NULL, 50,
'2026-11-01', '2026-11-30T23:59:59', 1),

-- Voucher chưa đến ngày sử dụng
('NAMMOI', N'Ưu đãi năm mới',
'Tien', 100000, 500000, NULL, 100,
'2027-01-01', '2027-01-31T23:59:59', 1),

-- Voucher ngừng hoạt động
('NGUNGAPDUNG', N'Voucher ngừng hoạt động',
'Tien', 30000, 200000, NULL, 50,
'2026-12-01', '2026-12-31T23:59:59', 0);


-- ==================== ĐƠN HÀNG ====================

INSERT INTO dbo.DonHang
(
    MaTaiKhoanId,
    NgayDat,
    TenNguoiNhan,
    SoDienThoai,
    DiaChiGiao,
    TongTien,
    TrangThai,
    GhiChu,
    PhuongThucThanhToan
)
VALUES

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


-- ==================== CHI TIẾT ĐƠN HÀNG ====================

INSERT INTO dbo.ChiTietDonHang
(
    MaDonHangId,
    MaSanPhamId,
    SoLuong,
    DonGia
)
VALUES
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

GO


-- ==================== THÔNG BÁO ====================

-- Không thêm dữ liệu thông báo mẫu.
-- Thông báo được tạo tự động khi phát sinh nghiệp vụ:
-- Đặt hàng thành công.
-- Admin xác nhận đơn hàng.
-- Admin chuyển sang đang giao.
-- Admin xác nhận đã giao.
-- Khách hàng hủy đơn.
-- Admin hủy đơn.


-- ============================================================
--                         KIỂM TRA DỮ LIỆU
-- ============================================================

SELECT N'TaiKhoan' AS TenBang, COUNT(*) AS SoDong
FROM dbo.TaiKhoan

UNION ALL
SELECT N'DanhMuc', COUNT(*) FROM dbo.DanhMuc

UNION ALL
SELECT N'KhuyenMai', COUNT(*) FROM dbo.KhuyenMai

UNION ALL
SELECT N'SanPham', COUNT(*) FROM dbo.SanPham

UNION ALL
SELECT N'Voucher', COUNT(*) FROM dbo.Voucher

UNION ALL
SELECT N'DonHang', COUNT(*) FROM dbo.DonHang

UNION ALL
SELECT N'ChiTietDonHang', COUNT(*) FROM dbo.ChiTietDonHang

UNION ALL
SELECT N'ThongBao', COUNT(*) FROM dbo.ThongBao;

GO

SET NOEXEC OFF;
GO