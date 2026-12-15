using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom08LTW.Services.Implementations
{
    public class DatHangService : IDatHangService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _dichVuGioHang;
        private readonly IWebHostEnvironment _moiTruong;
        private readonly IVoucherService _dichVuVoucher;
        private readonly ILogger<DatHangService> _ghiLog;

        private List<TinhThanhViewModel>? _danhSachDiaChi;

        public DatHangService(
            ApplicationDbContext context,
            ICartService dichVuGioHang,
            IWebHostEnvironment moiTruong,
            IVoucherService dichVuVoucher,
            ILogger<DatHangService> ghiLog)
        {
            _context = context;
            _dichVuGioHang = dichVuGioHang;
            _moiTruong = moiTruong;
            _dichVuVoucher = dichVuVoucher;
            _ghiLog = ghiLog;
        }

        // Lấy thông tin đặt hàng
        public DatHangViewModel? LayThongTinDatHang(
            int maTaiKhoan)
        {
            var taiKhoan = _context.TaiKhoan
                .AsNoTracking()
                .FirstOrDefault(tk =>
                    tk.Id == maTaiKhoan &&
                    tk.DangHoatDong);

            if (taiKhoan == null)
            {
                return null;
            }

            var gioHang = _dichVuGioHang.LayGioHang();

            if (!gioHang.CoTheThanhToan)
            {
                return null;
            }

            var moHinh = new DatHangViewModel();

            // Chỉ điền sẵn họ tên
            moHinh.TenNguoiNhan = taiKhoan.HoTen;
            moHinh.SoDienThoai = "";

            // Lấy các sản phẩm được chọn
            foreach (var sanPham in gioHang.SanPhams)
            {
                if (sanPham.DuocChon)
                {
                    moHinh.SanPhams.Add(sanPham);
                }
            }

            // Lấy thông tin voucher
            moHinh.VoucherId = gioHang.VoucherId;
            moHinh.MaVoucher = gioHang.MaVoucher;
            moHinh.TienGiamVoucher =
                gioHang.TienGiamVoucher;

            return moHinh;
        }

        // Đọc danh sách địa chỉ
        public List<TinhThanhViewModel> LayDanhSachDiaChi()
        {
            if (_danhSachDiaChi != null)
            {
                return _danhSachDiaChi;
            }

            string duongDan = Path.Combine(
                _moiTruong.WebRootPath,
                "user",
                "data",
                "dia_chi.json");

            if (!File.Exists(duongDan))
            {
                return new List<TinhThanhViewModel>();
            }

            string noiDung = File.ReadAllText(duongDan);

            _danhSachDiaChi =
                JsonSerializer.Deserialize
                <List<TinhThanhViewModel>>(noiDung);

            if (_danhSachDiaChi == null)
            {
                _danhSachDiaChi =
                    new List<TinhThanhViewModel>();
            }

            return _danhSachDiaChi;
        }

        // Kiểm tra và ghép địa chỉ giao hàng
        public string? LayDiaChiGiao(
            int maTinh,
            int maXa,
            string diaChiCuThe)
        {
            if (string.IsNullOrWhiteSpace(diaChiCuThe))
            {
                return null;
            }

            var danhSach = LayDanhSachDiaChi();

            var tinh = danhSach.FirstOrDefault(
                t => t.MaTinh == maTinh);

            if (tinh == null)
            {
                return null;
            }

            var xa = tinh.PhuongXas.FirstOrDefault(
                x => x.MaXa == maXa);

            if (xa == null)
            {
                return null;
            }

            return diaChiCuThe.Trim() + ", "
                + xa.TenXa + ", "
                + tinh.TenTinh;
        }

        // Tính phí vận chuyển
        public decimal TinhPhiVanChuyen(
            int maTinh,
            decimal tienSauGiam)
        {
            var danhSach = LayDanhSachDiaChi();

            if (!danhSach.Any(t => t.MaTinh == maTinh))
            {
                throw new ArgumentException(
                    "Tỉnh/thành phố không hợp lệ.");
            }

            // Miễn phí vận chuyển từ 1 triệu đồng
            if (tienSauGiam >= 1000000)
            {
                return 0;
            }

            // Thành phố Hồ Chí Minh
            if (maTinh == 79)
            {
                return 15000;
            }

            // Các tỉnh thuộc khu vực miền Nam
            if (maTinh == 75 ||
                maTinh == 80 ||
                maTinh == 82 ||
                maTinh == 86 ||
                maTinh == 91 ||
                maTinh == 92 ||
                maTinh == 96)
            {
                return 25000;
            }

            return 35000;
        }

        // Trả kết quả thất bại
        private KetQuaDatHangViewModel ThatBai(
            string thongBao)
        {
            return new KetQuaDatHangViewModel
            {
                ThanhCong = false,
                ThongBao = thongBao
            };
        }

        // Trả kết quả đặt hàng thành công
        private KetQuaDatHangViewModel ThanhCong(
            DonHang donHang)
        {
            return new KetQuaDatHangViewModel
            {
                ThanhCong = true,
                ThongBao = "Đặt hàng thành công.",
                DonHangId = donHang.Id,
                MaDonHang = donHang.MaDonHang,
                TongTien = donHang.TongTien
            };
        }

        // So sánh giỏ hàng hiện tại với thông tin
        // khách hàng đã xác nhận
        private bool KiemTraThayDoiDonHang(
            DatHangViewModel hienTai,
            DatHangViewModel daXacNhan)
        {
            if (hienTai.SanPhams.Count !=
                daXacNhan.SanPhams.Count)
            {
                return true;
            }

            if (hienTai.VoucherId !=
                daXacNhan.VoucherId)
            {
                return true;
            }

            if (hienTai.TienGiamVoucher !=
                daXacNhan.TienGiamVoucher)
            {
                return true;
            }

            if (hienTai.PhiVanChuyen !=
                daXacNhan.PhiVanChuyen)
            {
                return true;
            }

            if (hienTai.TongThanhToan !=
                daXacNhan.TongThanhToan)
            {
                return true;
            }

            foreach (var sanPham in hienTai.SanPhams)
            {
                var sanPhamCu =
                    daXacNhan.SanPhams.FirstOrDefault(
                        sp => sp.SanPhamId ==
                              sanPham.SanPhamId);

                if (sanPhamCu == null)
                {
                    return true;
                }

                if (sanPham.SoLuong != sanPhamCu.SoLuong ||
                    sanPham.DonGia != sanPhamCu.DonGia)
                {
                    return true;
                }
            }

            return false;
        }

        // Xử lý yêu cầu đặt hàng đã tồn tại
        // Không tạo thêm đơn hàng khi gửi lại yêu cầu
        private KetQuaDatHangViewModel XuLyDonHangCu(
            DonHang donHang)
        {
            if (donHang.TrangThai == "DaHuy")
            {
                return ThatBai("Đơn hàng đã bị hủy.");
            }

            if (donHang.PhuongThucThanhToan != "COD")
            {
                return ThatBai(
                    "Phương thức thanh toán không hợp lệ.");
            }

            return ThanhCong(donHang);
        }

        // Tạo đơn hàng thanh toán khi nhận hàng
        public KetQuaDatHangViewModel TaoDonHangCOD(
            int maTaiKhoan,
            DatHangViewModel thongTin,
            string maYeuCau,
            DatHangViewModel thongTinDaXacNhan)
        {
            // Kiểm tra mã yêu cầu
            if (!Guid.TryParse(maYeuCau, out Guid ma))
            {
                return ThatBai(
                    "Yêu cầu đặt hàng không hợp lệ.");
            }

            maYeuCau = ma.ToString();

            if (maTaiKhoan <= 0)
            {
                return ThatBai(
                    "Vui lòng đăng nhập để đặt hàng.");
            }

            // Chỉ chấp nhận thanh toán khi nhận hàng
            if (thongTin.PhuongThucThanhToan != "COD")
            {
                return ThatBai(
                    "Phương thức thanh toán không hợp lệ.");
            }

            if (thongTinDaXacNhan.PhuongThucThanhToan
                != "COD")
            {
                return ThatBai(
                    "Phương thức thanh toán đã thay đổi.");
            }

            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(
                thongTin.TenNguoiNhan) ||
                thongTin.TenNguoiNhan.Trim().Length > 100)
            {
                return ThatBai(
                    "Họ tên người nhận không hợp lệ.");
            }

            // Kiểm tra số điện thoại
            if (string.IsNullOrWhiteSpace(
                thongTin.SoDienThoai) ||
                !Regex.IsMatch(
                    thongTin.SoDienThoai,
                    @"^0[0-9]{9}$"))
            {
                return ThatBai(
                    "Số điện thoại phải gồm 10 chữ số "
                    + "và bắt đầu bằng số 0.");
            }

            // Kiểm tra địa chỉ cụ thể
            if (string.IsNullOrWhiteSpace(
                thongTin.DiaChiCuThe) ||
                thongTin.DiaChiCuThe.Trim().Length > 150)
            {
                return ThatBai(
                    "Địa chỉ cụ thể không hợp lệ.");
            }

            // Kiểm tra ghi chú
            if (thongTin.GhiChu != null &&
                thongTin.GhiChu.Length > 200)
            {
                return ThatBai(
                    "Ghi chú không được quá 200 ký tự.");
            }

            // Ghép địa chỉ giao hàng
            string? diaChiGiao = LayDiaChiGiao(
                thongTin.MaTinh,
                thongTin.MaXa,
                thongTin.DiaChiCuThe);

            if (diaChiGiao == null ||
                diaChiGiao.Length > 255)
            {
                return ThatBai(
                    "Địa chỉ giao hàng không hợp lệ.");
            }

            DonHang? donHangMoi = null;

            var danhSachDaMua =
                new List<CartItemViewModel>();

            try
            {
                // Bắt đầu transaction SQL
                using var giaoDichSQL =
                    _context.Database.BeginTransaction(
                        IsolationLevel.Serializable);

                // Kiểm tra yêu cầu đã được xử lý chưa
                var donHangCu = _context.DonHang
                    .AsNoTracking()
                    .FirstOrDefault(dh =>
                        dh.MaYeuCau == maYeuCau);

                if (donHangCu != null)
                {
                    if (donHangCu.MaTaiKhoanId != maTaiKhoan ||
                        donHangCu.PhuongThucThanhToan != "COD")
                    {
                        return ThatBai(
                            "Yêu cầu đặt hàng không hợp lệ.");
                    }

                    // Không tạo thêm đơn hàng
                    return XuLyDonHangCu(donHangCu);
                }

                // Kiểm tra lại giỏ hàng từ máy chủ
                var moHinh =
                    LayThongTinDatHang(maTaiKhoan);

                if (moHinh == null ||
                    moHinh.SanPhams.Count == 0)
                {
                    return ThatBai(
                        "Giỏ hàng không còn hợp lệ.");
                }

                // Tính lại phí vận chuyển
                moHinh.PhiVanChuyen =
                    TinhPhiVanChuyen(
                        thongTin.MaTinh,
                        moHinh.TienSauGiam);

                // Kiểm tra thay đổi thông tin đơn hàng
                if (KiemTraThayDoiDonHang(
                    moHinh,
                    thongTinDaXacNhan))
                {
                    return ThatBai(
                        "Thông tin đơn hàng đã thay đổi. "
                        + "Vui lòng kiểm tra và xác nhận lại.");
                }

                // Kiểm tra lại tồn kho
                foreach (var muc in moHinh.SanPhams
                    .OrderBy(sp => sp.SanPhamId))
                {
                    var sanPham = _context.SanPham
                        .Include(sp => sp.DanhMuc)
                        .FirstOrDefault(sp =>
                            sp.Id == muc.SanPhamId);

                    if (sanPham == null ||
                        !sanPham.DangBan ||
                        sanPham.DanhMuc == null ||
                        !sanPham.DanhMuc.DangHoatDong)
                    {
                        return ThatBai(
                            "Sản phẩm " +
                            muc.TenSanPham +
                            " hiện không còn được bán.");
                    }

                    if (muc.SoLuong <= 0 ||
                        sanPham.SoLuongTon < muc.SoLuong)
                    {
                        return ThatBai(
                            "Sản phẩm " +
                            muc.TenSanPham +
                            " không đủ số lượng tồn kho.");
                    }

                    // Trừ tồn kho khi đặt hàng
                    sanPham.SoLuongTon -= muc.SoLuong;
                }

                // Kiểm tra và trừ lượt sử dụng voucher
                if (moHinh.VoucherId.HasValue)
                {
                    var voucher = _context.Voucher
                        .FirstOrDefault(v =>
                            v.Id == moHinh.VoucherId.Value);

                    if (voucher == null)
                    {
                        return ThatBai(
                            "Voucher không còn tồn tại.");
                    }

                    string loiVoucher =
                        _dichVuVoucher.KiemTraVoucher(
                            voucher,
                            moHinh.TamTinh);

                    if (!string.IsNullOrEmpty(loiVoucher))
                    {
                        return ThatBai(loiVoucher);
                    }

                    decimal tienGiam =
                        _dichVuVoucher.TinhTienGiam(
                            voucher,
                            moHinh.TamTinh);

                    if (tienGiam !=
                        moHinh.TienGiamVoucher)
                    {
                        return ThatBai(
                            "Giá trị voucher đã thay đổi. "
                            + "Vui lòng xác nhận lại.");
                    }

                    voucher.SoLuong -= 1;
                }

                // Thời gian theo giờ Việt Nam
                DateTime thoiGian =
                    DateTime.UtcNow.AddHours(7);

                // Tạo đơn hàng
                donHangMoi = new DonHang
                {
                    MaTaiKhoanId = maTaiKhoan,

                    NgayDat = thoiGian,

                    TenNguoiNhan =
                        thongTin.TenNguoiNhan.Trim(),

                    SoDienThoai =
                        thongTin.SoDienThoai,

                    DiaChiGiao = diaChiGiao,

                    GhiChu = thongTin.GhiChu?.Trim(),

                    TongTien =
                        moHinh.TongThanhToan,

                    PhiVanChuyen =
                        moHinh.PhiVanChuyen,

                    MaVoucherId =
                        moHinh.VoucherId,

                    TienGiamVoucher =
                        moHinh.TienGiamVoucher,

                    PhuongThucThanhToan = "COD",

                    TrangThaiThanhToan =
                        "ChuaThanhToan",

                    TrangThai = "ChoXacNhan",

                    MaYeuCau = maYeuCau
                };

                _context.DonHang.Add(donHangMoi);

                // Lưu để lấy Id đơn hàng
                _context.SaveChanges();

                // Tạo chi tiết đơn hàng
                foreach (var sanPham in moHinh.SanPhams)
                {
                    var chiTiet = new ChiTietDonHang
                    {
                        MaDonHangId = donHangMoi.Id,

                        MaSanPhamId =
                            sanPham.SanPhamId,

                        SoLuong = sanPham.SoLuong,

                        DonGia = sanPham.DonGia
                    };

                    _context.ChiTietDonHang.Add(chiTiet);
                }

                _context.SaveChanges();

                danhSachDaMua = moHinh.SanPhams;

                // Tạo thông báo đặt hàng thành công
                var thongBao = new ThongBao
                {
                    MaTaiKhoanId = donHangMoi!.MaTaiKhoanId,

                    MaDonHangId = donHangMoi.Id,

                    TieuDe = "Đặt hàng thành công",

                    NoiDung = "Bạn đã đặt đơn hàng "
                        + donHangMoi.MaDonHang
                        + " thành công. Đơn hàng đang chờ cửa hàng xác nhận.",

                    LoaiThongBao = "DatHangThanhCong",

                    DaDoc = false,

                    NgayTao = DateTime.Now
                };

                _context.ThongBao.Add(thongBao);

                _context.SaveChanges();

                // Xác nhận toàn bộ thay đổi
                giaoDichSQL.Commit();
            }
            catch (Exception loi)
            {
                _context.ChangeTracker.Clear();

                _ghiLog.LogError(
                    loi,
                    "Lỗi khi tạo đơn hàng COD.");

                return ThatBai(
                    "Chưa thể xác nhận kết quả đặt hàng. "
                    + "Vui lòng thử lại cùng yêu cầu.");
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }

            // Chỉ cập nhật giỏ hàng sau khi SQL
            // đã lưu đơn hàng thành công
            try
            {
                foreach (var sanPham in danhSachDaMua)
                {
                    _dichVuGioHang.XoaSanPham(
                        sanPham.SanPhamId);
                }

                _dichVuGioHang.BoVoucher();
            }
            catch (Exception loi)
            {
                // Đơn hàng đã lưu nên không báo thất bại
                _ghiLog.LogWarning(
                    loi,
                    "Đã tạo đơn hàng nhưng chưa "
                    + "cập nhật được giỏ hàng.");
            }

            return ThanhCong(donHangMoi!);
        }

        // Lấy đơn hàng thuộc tài khoản đang đăng nhập
        public DonHang? LayDonHang(
            int donHangId,
            int maTaiKhoan)
        {
            return _context.DonHang
                .AsNoTracking()
                .Include(dh => dh.Voucher)
                .Include(dh => dh.ChiTietDonHangs!)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(dh =>
                    dh.Id == donHangId &&
                    dh.MaTaiKhoanId == maTaiKhoan);
        }
    }
}