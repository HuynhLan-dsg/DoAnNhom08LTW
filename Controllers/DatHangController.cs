using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Hubs;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Services;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DoAnNhom08LTW.Controllers
{
    [Authorize]
    public class DatHangController : Controller
    {
        private readonly IDatHangService _dichVuDatHang;
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<PaymentHub> _hubContext;
        private readonly EmailService _emailService;

        public DatHangController(
            IDatHangService dichVuDatHang,
            ApplicationDbContext context,
            IHubContext<PaymentHub> hubContext,
            EmailService emailService)
        {
            _dichVuDatHang = dichVuDatHang;
            _context = context;
            _hubContext = hubContext;
            _emailService = emailService;
        }

        // Lấy mã tài khoản đang đăng nhập
        private int LayMaTaiKhoan()
        {
            string? maTaiKhoan = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(maTaiKhoan, out int id))
            {
                return id;
            }
            return 0;
        }

        // Tạo khóa lưu thông tin xác nhận trong Session
        private string LayKhoaXacNhan(int maTaiKhoan, string maYeuCau)
        {
            return "DatHang_" + maTaiKhoan + "_" + maYeuCau;
        }

        // Hiển thị trang đặt hàng
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Index()
        {
            int maTaiKhoan = LayMaTaiKhoan();
            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var moHinh = _dichVuDatHang.LayThongTinDatHang(maTaiKhoan);
            if (moHinh == null)
            {
                TempData["Loi"] = "Vui lòng chọn sản phẩm hợp lệ để đặt hàng.";
                return RedirectToAction("Index", "Cart");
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
                return Json(new { thanhCong = false, thongBao = "Vui lòng đăng nhập." });
            }

            var danhSachLoi = new Dictionary<string, string>();

            foreach (var muc in ModelState)
            {
                if (muc.Value.Errors.Count > 0)
                {
                    danhSachLoi[muc.Key] = muc.Value.Errors[0].ErrorMessage;
                }
            }

            if (string.IsNullOrWhiteSpace(thongTin.TenNguoiNhan))
            {
                danhSachLoi["TenNguoiNhan"] = "Vui lòng nhập họ tên người nhận.";
            }

            if (string.IsNullOrWhiteSpace(thongTin.SoDienThoai))
            {
                danhSachLoi["SoDienThoai"] = "Vui lòng nhập số điện thoại.";
            }
            else if (!Regex.IsMatch(thongTin.SoDienThoai, @"^0[0-9]{9}$"))
            {
                danhSachLoi["SoDienThoai"] = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
            }

            if (string.IsNullOrWhiteSpace(thongTin.DiaChiCuThe))
            {
                danhSachLoi["DiaChiCuThe"] = "Vui lòng nhập địa chỉ cụ thể.";
            }

            var danhSachTinh = _dichVuDatHang.LayDanhSachDiaChi();
            var tinh = danhSachTinh.FirstOrDefault(t => t.MaTinh == thongTin.MaTinh);
            if (tinh == null)
            {
                danhSachLoi["MaTinh"] = "Vui lòng chọn tỉnh/thành phố hợp lệ.";
            }

            if (tinh == null || !tinh.PhuongXas.Any(x => x.MaXa == thongTin.MaXa))
            {
                danhSachLoi["MaXa"] = "Vui lòng chọn phường/xã hợp lệ.";
            }

            // Cho phép cả COD và QR
            if (thongTin.PhuongThucThanhToan != "COD" && thongTin.PhuongThucThanhToan != "QR")
            {
                danhSachLoi["PhuongThucThanhToan"] = "Phương thức thanh toán không hợp lệ.";
            }

            if (danhSachLoi.Count > 0)
            {
                return Json(new { thanhCong = false, danhSachLoi });
            }

            string? diaChiGiao = _dichVuDatHang.LayDiaChiGiao(
                thongTin.MaTinh,
                thongTin.MaXa,
                thongTin.DiaChiCuThe);

            if (diaChiGiao == null || diaChiGiao.Length > 255)
            {
                danhSachLoi["DiaChiCuThe"] = "Địa chỉ giao hàng không hợp lệ hoặc quá dài.";
                return Json(new { thanhCong = false, danhSachLoi });
            }

            var moHinh = _dichVuDatHang.LayThongTinDatHang(maTaiKhoan);
            if (moHinh == null)
            {
                return Json(new { thanhCong = false, thongBao = "Giỏ hàng không còn hợp lệ. Vui lòng kiểm tra lại." });
            }

            moHinh.TenNguoiNhan = thongTin.TenNguoiNhan.Trim();
            moHinh.SoDienThoai = thongTin.SoDienThoai;
            moHinh.MaTinh = thongTin.MaTinh;
            moHinh.MaXa = thongTin.MaXa;
            moHinh.DiaChiCuThe = thongTin.DiaChiCuThe.Trim();
            moHinh.GhiChu = thongTin.GhiChu?.Trim();
            moHinh.PhuongThucThanhToan = thongTin.PhuongThucThanhToan;

            moHinh.PhiVanChuyen = _dichVuDatHang.TinhPhiVanChuyen(moHinh.MaTinh, moHinh.TienSauGiam);

            string maYeuCau = Guid.NewGuid().ToString();
            string khoa = LayKhoaXacNhan(maTaiKhoan, maYeuCau);
            string noiDung = JsonSerializer.Serialize(moHinh);
            HttpContext.Session.SetString(khoa, noiDung);

            return Json(new
            {
                thanhCong = true,
                maYeuCau,
                tenNguoiNhan = moHinh.TenNguoiNhan,
                soDienThoai = moHinh.SoDienThoai,
                diaChiGiao,
                ghiChu = moHinh.GhiChu,
                phuongThucThanhToan = moHinh.PhuongThucThanhToan,
                sanPhams = moHinh.SanPhams,
                maVoucher = moHinh.MaVoucher,
                tamTinh = moHinh.TamTinh,
                tienGiamVoucher = moHinh.TienGiamVoucher,
                phiVanChuyen = moHinh.PhiVanChuyen,
                tongThanhToan = moHinh.TongThanhToan
            });
        }

        // Xác nhận và lưu đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XacNhanDatHang(string maYeuCau)
        {
            int maTaiKhoan = LayMaTaiKhoan();
            if (maTaiKhoan == 0)
            {
                return Json(new { thanhCong = false, thongBao = "Vui lòng đăng nhập." });
            }

            if (!Guid.TryParse(maYeuCau, out Guid ma))
            {
                return Json(new { thanhCong = false, thongBao = "Yêu cầu đặt hàng không hợp lệ." });
            }

            maYeuCau = ma.ToString();
            string khoa = LayKhoaXacNhan(maTaiKhoan, maYeuCau);
            string? noiDung = HttpContext.Session.GetString(khoa);

            if (string.IsNullOrEmpty(noiDung))
            {
                return Json(new { thanhCong = false, thongBao = "Thông tin xác nhận không còn hiệu lực. Vui lòng kiểm tra lại đơn hàng." });
            }

            var thongTin = JsonSerializer.Deserialize<DatHangViewModel>(noiDung);
            if (thongTin == null)
            {
                return Json(new { thanhCong = false, thongBao = "Không tìm thấy thông tin đặt hàng." });
            }

            if (thongTin.PhuongThucThanhToan != "COD" && thongTin.PhuongThucThanhToan != "QR")
            {
                return Json(new { thanhCong = false, thongBao = "Phương thức thanh toán không hợp lệ." });
            }

            KetQuaDatHangViewModel ketQua = _dichVuDatHang.TaoDonHangCOD(
                maTaiKhoan,
                thongTin,
                maYeuCau,
                thongTin);

            if (!ketQua.ThanhCong)
            {
                return Json(new { thanhCong = false, thongBao = ketQua.ThongBao });
            }

            // Nếu chọn QR -> chuyển sang trang quét mã QrPayment
            // Nếu chọn COD -> chuyển sang trang ThanhCong như cũ
            string? duongDan = thongTin.PhuongThucThanhToan == "QR"
                ? Url.Action("QrPayment", "DatHang", new { orderId = ketQua.DonHangId })
                : Url.Action("ThanhCong", "DatHang", new { id = ketQua.DonHangId });

            return Json(new
            {
                thanhCong = true,
                thongBao = ketQua.ThongBao,
                maDonHang = ketQua.MaDonHang,
                donHangId = ketQua.DonHangId,
                phuongThucThanhToan = thongTin.PhuongThucThanhToan,
                duongDan
            });
        }

        // Hiển thị trang đặt hàng thành công (COD)
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult ThanhCong(int id)
        {
            int maTaiKhoan = LayMaTaiKhoan();
            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var donHang = _dichVuDatHang.LayDonHang(id, maTaiKhoan);
            if (donHang == null)
            {
                return NotFound();
            }

            if (donHang.TrangThai == "DaHuy" || donHang.PhuongThucThanhToan != "COD")
            {
                return RedirectToAction("Index", "Home");
            }

            return View(donHang);
        }

        // 1. Trang hiển thị mã QR trên máy tính
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult QrPayment(int orderId)
        {
            int maTaiKhoan = LayMaTaiKhoan();
            var donHang = _context.DonHang.FirstOrDefault(d => d.Id == orderId && d.MaTaiKhoanId == maTaiKhoan);
            if (donHang == null) return NotFound();

            // Lấy đúng domain Dev Tunnel (X-Forwarded-Host) nếu có, nếu không thì dùng Request.Host
            string host = Request.Headers["X-Forwarded-Host"].FirstOrDefault() ?? Request.Host.Value;
            string scheme = Request.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? Request.Scheme;
            string confirmUrl = $"{scheme}://{host}/DatHang/ConfirmPaymentOnPhone?orderId={orderId}";

            // Sinh ảnh QR dạng Base64 bằng PngByteQRCode
            using var qrGenerator = new QRCoder.QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(confirmUrl, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrData);
            byte[] qrBytes = qrCode.GetGraphic(20);

            ViewBag.QrCodeImage = "data:image/png;base64," + Convert.ToBase64String(qrBytes);
            ViewBag.OrderId = orderId;
            ViewBag.TongTien = donHang.TongTien;

            return View();
        }

        // 2. Giao diện mở ra trên ĐIỆN THOẠI sau khi quét mã QR
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ConfirmPaymentOnPhone(int orderId)
        {
            var donHang = _context.DonHang.FirstOrDefault(d => d.Id == orderId);
            if (donHang == null) return NotFound();

            return View(donHang);
        }

        // 3. Xử lý khi bấm nút "Thanh toán" trên ĐIỆN THOẠI
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPhonePayment(int orderId)
        {
            var donHang = await _context.DonHang
                .Include(d => d.TaiKhoan)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.Id == orderId);

            if (donHang == null) return NotFound();

            // Chống bấm thanh toán nhiều lần nếu đơn đã thanh toán rồi
            if (donHang.TrangThaiThanhToan != "DaThanhToan")
            {
                // Cập nhật đúng cột TrangThaiThanhToan theo quy ước của DatHangService
                donHang.TrangThaiThanhToan = "DaThanhToan";
                await _context.SaveChangesAsync();

                // Tạo bảng chi tiết sản phẩm để gửi Email hóa đơn
                string itemsHtml = "";
                if (donHang.ChiTietDonHangs != null)
                {
                    foreach (var item in donHang.ChiTietDonHangs)
                    {
                        string tenSp = item.SanPham?.TenSanPham ?? $"Sản phẩm #{item.MaSanPhamId}";
                        decimal thanhTien = item.SoLuong * item.DonGia;
                        itemsHtml += $@"
                        <tr style='border-bottom: 1px solid #eee;'>
                            <td style='padding: 8px;'>{tenSp}</td>
                            <td style='padding: 8px; text-align: center;'>{item.SoLuong}</td>
                            <td style='padding: 8px; text-align: right;'>{thanhTien:N0} đ</td>
                        </tr>";
                    }
                }

                // Gửi hóa đơn về email người mua
                if (donHang.TaiKhoan != null && !string.IsNullOrEmpty(donHang.TaiKhoan.Email))
                {
                    await _emailService.SendInvoiceEmailAsync(
                        donHang.TaiKhoan.Email,
                        donHang.TaiKhoan.HoTen,
                        donHang.Id,
                        donHang.TongTien,
                        itemsHtml
                    );
                }
            }

            // Bắn tín hiệu SignalR báo cho trình duyệt MÁY TÍNH chuyển trang ngay lập tức
            await _hubContext.Clients.Group($"Order_{orderId}").SendAsync("ReceivePaymentSuccess", orderId);

            return View("PhonePaymentDone", donHang);
        }

        // 4. Trang thông báo ĐÃ THANH TOÁN trên máy tính sau khi tự động chuyển hướng
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> PaymentSuccess(int orderId)
        {
            int maTaiKhoan = LayMaTaiKhoan();
            var donHang = await _context.DonHang
                .Include(d => d.TaiKhoan)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.Id == orderId && d.MaTaiKhoanId == maTaiKhoan);

            if (donHang == null) return NotFound();
            return View(donHang);
        }
    }
}