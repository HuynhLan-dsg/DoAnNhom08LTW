using DoAnNhom08LTW.Filters;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoAnNhom08LTW.Controllers
{
    [BlockAdminFromUserArea]
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _dichVuDonHang;

        public OrderController(IOrderService dichVuDonHang)
        {
            _dichVuDonHang = dichVuDonHang;
        }

        // Lấy mã tài khoản đang đăng nhập
        private int LayMaTaiKhoan()
        {
            string? maTaiKhoan =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(maTaiKhoan, out int id))
            {
                return id;
            }

            return 0;
        }

        // Hiển thị lịch sử đơn hàng
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var danhSach = await _dichVuDonHang
                .GetOrdersByUserAsync(maTaiKhoan);

            return View(danhSach);
        }

        // Hiển thị chi tiết đơn hàng
        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var donHang = await _dichVuDonHang
                .GetOrderDetailAsync(id);

            if (donHang == null
                || donHang.MaTaiKhoanId != maTaiKhoan)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // Khách hàng hủy đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDonHang(
            int id, string lyDo)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan == 0)
            {
                return Challenge();
            }

            var ketQua = await _dichVuDonHang
                .HuyDonHangKhachAsync(id, maTaiKhoan, lyDo);

            return Json(new
            {
                thanhCong = ketQua.success,
                thongBao = ketQua.message
            });
        }
    }
}