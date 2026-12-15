using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnNhom08LTW.Controllers
{
    [Authorize]
    public class DatHangController : Controller
    {
        private readonly IDatHangService _dichVuDatHang;

        public DatHangController(
            IDatHangService dichVuDatHang)
        {
            _dichVuDatHang = dichVuDatHang;
        }

        // Lấy mã tài khoản đang đăng nhập
        private int LayMaTaiKhoan()
        {
            string? maTaiKhoan =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (int.TryParse(maTaiKhoan, out int id))
            {
                return id;
            }

            return 0;
        }

        // Tạo khóa lưu thông tin xác nhận trong Session
        private string LayKhoaXacNhan(
            int maTaiKhoan,
            string maYeuCau)
        {
            return "DatHang_" + maTaiKhoan
                + "_" + maYeuCau;
        }

        // Hiển thị trang đặt hàng
        [HttpGet]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        public IActionResult Index()
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var moHinh = _dichVuDatHang
                .LayThongTinDatHang(maTaiKhoan);

            if (moHinh == null)
            {
                TempData["Loi"] =
                    "Vui lòng chọn sản phẩm hợp lệ để đặt hàng.";

                return RedirectToAction(
                    "Index", "Cart");
            }

            return View(moHinh);
        }

        // Kiểm tra thông tin đặt hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KiemTraThongTin(
            [Bind("TenNguoiNhan,SoDienThoai,MaTinh,MaXa,DiaChiCuThe,GhiChu,PhuongThucThanhToan")]
            DatHangViewModel thongTin)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao = "Vui lòng đăng nhập."
                });
            }

            var danhSachLoi =
                new Dictionary<string, string>();

            // Lấy lỗi từ ModelState
            foreach (var muc in ModelState)
            {
                if (muc.Value.Errors.Count > 0)
                {
                    danhSachLoi[muc.Key] =
                        muc.Value.Errors[0].ErrorMessage;
                }
            }

            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(
                thongTin.TenNguoiNhan))
            {
                danhSachLoi["TenNguoiNhan"] =
                    "Vui lòng nhập họ tên người nhận.";
            }

            // Kiểm tra số điện thoại
            if (string.IsNullOrWhiteSpace(
                thongTin.SoDienThoai))
            {
                danhSachLoi["SoDienThoai"] =
                    "Vui lòng nhập số điện thoại.";
            }
            else if (!Regex.IsMatch(
                thongTin.SoDienThoai,
                @"^0[0-9]{9}$"))
            {
                danhSachLoi["SoDienThoai"] =
                    "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
            }

            // Kiểm tra địa chỉ cụ thể
            if (string.IsNullOrWhiteSpace(
                thongTin.DiaChiCuThe))
            {
                danhSachLoi["DiaChiCuThe"] =
                    "Vui lòng nhập địa chỉ cụ thể.";
            }

            // Kiểm tra tỉnh thành
            var danhSachTinh =
                _dichVuDatHang.LayDanhSachDiaChi();

            var tinh = danhSachTinh.FirstOrDefault(
                t => t.MaTinh == thongTin.MaTinh);

            if (tinh == null)
            {
                danhSachLoi["MaTinh"] =
                    "Vui lòng chọn tỉnh/thành phố hợp lệ.";
            }

            // Kiểm tra phường xã
            if (tinh == null ||
                !tinh.PhuongXas.Any(
                    x => x.MaXa == thongTin.MaXa))
            {
                danhSachLoi["MaXa"] =
                    "Vui lòng chọn phường/xã hợp lệ.";
            }

            // Chỉ chấp nhận thanh toán COD
            if (thongTin.PhuongThucThanhToan != "COD")
            {
                danhSachLoi["PhuongThucThanhToan"] =
                    "Phương thức thanh toán không hợp lệ.";
            }

            if (danhSachLoi.Count > 0)
            {
                return Json(new
                {
                    thanhCong = false,
                    danhSachLoi
                });
            }

            // Ghép địa chỉ đầy đủ
            string? diaChiGiao =
                _dichVuDatHang.LayDiaChiGiao(
                    thongTin.MaTinh,
                    thongTin.MaXa,
                    thongTin.DiaChiCuThe);

            if (diaChiGiao == null ||
                diaChiGiao.Length > 255)
            {
                danhSachLoi["DiaChiCuThe"] =
                    "Địa chỉ giao hàng không hợp lệ hoặc quá dài.";

                return Json(new
                {
                    thanhCong = false,
                    danhSachLoi
                });
            }

            // Lấy lại giỏ hàng từ máy chủ
            var moHinh = _dichVuDatHang
                .LayThongTinDatHang(maTaiKhoan);

            if (moHinh == null)
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao =
                        "Giỏ hàng không còn hợp lệ. Vui lòng kiểm tra lại."
                });
            }

            // Lưu thông tin người nhận
            moHinh.TenNguoiNhan =
                thongTin.TenNguoiNhan.Trim();

            moHinh.SoDienThoai =
                thongTin.SoDienThoai;

            moHinh.MaTinh = thongTin.MaTinh;

            moHinh.MaXa = thongTin.MaXa;

            moHinh.DiaChiCuThe =
                thongTin.DiaChiCuThe.Trim();

            moHinh.GhiChu =
                thongTin.GhiChu?.Trim();

            moHinh.PhuongThucThanhToan = "COD";

            // Tính phí vận chuyển
            moHinh.PhiVanChuyen =
                _dichVuDatHang.TinhPhiVanChuyen(
                    moHinh.MaTinh,
                    moHinh.TienSauGiam);

            // Tạo mã yêu cầu đặt hàng
            string maYeuCau =
                Guid.NewGuid().ToString();

            // Lưu thông tin đã kiểm tra vào Session
            string khoa = LayKhoaXacNhan(
                maTaiKhoan,
                maYeuCau);

            string noiDung =
                JsonSerializer.Serialize(moHinh);

            HttpContext.Session.SetString(
                khoa, noiDung);

            // Trả thông tin cho hộp thoại xác nhận
            return Json(new
            {
                thanhCong = true,

                maYeuCau,

                tenNguoiNhan =
                    moHinh.TenNguoiNhan,

                soDienThoai =
                    moHinh.SoDienThoai,

                diaChiGiao,

                ghiChu = moHinh.GhiChu,

                phuongThucThanhToan =
                    moHinh.PhuongThucThanhToan,

                sanPhams = moHinh.SanPhams,

                maVoucher = moHinh.MaVoucher,

                tamTinh = moHinh.TamTinh,

                tienGiamVoucher =
                    moHinh.TienGiamVoucher,

                phiVanChuyen =
                    moHinh.PhiVanChuyen,

                tongThanhToan =
                    moHinh.TongThanhToan
            });
        }

        // Xác nhận và lưu đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XacNhanDatHang(
            string maYeuCau)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao = "Vui lòng đăng nhập."
                });
            }

            // Kiểm tra mã yêu cầu
            if (!Guid.TryParse(
                maYeuCau, out Guid ma))
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao =
                        "Yêu cầu đặt hàng không hợp lệ."
                });
            }

            maYeuCau = ma.ToString();

            // Lấy thông tin đã xác nhận từ Session
            string khoa = LayKhoaXacNhan(
                maTaiKhoan,
                maYeuCau);

            string? noiDung =
                HttpContext.Session.GetString(khoa);

            if (string.IsNullOrEmpty(noiDung))
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao =
                        "Thông tin xác nhận không còn hiệu lực. Vui lòng kiểm tra lại đơn hàng."
                });
            }

            var thongTin =
                JsonSerializer.Deserialize
                <DatHangViewModel>(noiDung);

            if (thongTin == null)
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao =
                        "Không tìm thấy thông tin đặt hàng."
                });
            }

            // Kiểm tra phương thức thanh toán
            if (thongTin.PhuongThucThanhToan != "COD")
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao =
                        "Phương thức thanh toán không hợp lệ."
                });
            }

            // Gọi Service tạo đơn hàng COD
            KetQuaDatHangViewModel ketQua =
                _dichVuDatHang.TaoDonHangCOD(
                    maTaiKhoan,
                    thongTin,
                    maYeuCau,
                    thongTin);

            // Kiểm tra kết quả tạo đơn hàng
            if (!ketQua.ThanhCong)
            {
                return Json(new
                {
                    thanhCong = false,
                    thongBao = ketQua.ThongBao
                });
            }

            // Tạo đường dẫn đến trang đặt hàng thành công
            string? duongDan = Url.Action(
                "ThanhCong",
                "DatHang",
                new
                {
                    id = ketQua.DonHangId
                });

            // Giữ mã yêu cầu trong Session để
            // có thể gửi lại nếu bị mất phản hồi

            return Json(new
            {
                thanhCong = true,

                thongBao = ketQua.ThongBao,

                maDonHang = ketQua.MaDonHang,

                donHangId = ketQua.DonHangId,

                phuongThucThanhToan = "COD",

                duongDan
            });
        }

        // Hiển thị trang đặt hàng thành công
        [HttpGet]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        public IActionResult ThanhCong(int id)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var donHang =
                _dichVuDatHang.LayDonHang(
                    id, maTaiKhoan);

            if (donHang == null)
            {
                return NotFound();
            }

            // Không hiển thị đơn hàng đã hủy
            // hoặc đơn hàng không phải COD
            if (donHang.TrangThai == "DaHuy" ||
                donHang.PhuongThucThanhToan != "COD")
            {
                return RedirectToAction(
                    "Index", "Home");
            }

            return View(donHang);
        }
    }
}