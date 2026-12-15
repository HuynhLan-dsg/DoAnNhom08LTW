using DoAnNhom08LTW.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DoAnNhom08LTW.Controllers
{
    [Authorize]
    public class ThongBaoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ThongBaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int LayMaTaiKhoan()
        {
            int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int maTaiKhoan);

            return maTaiKhoan;
        }

        // Trang xem toàn bộ thông báo
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Lấy danh sách thông báo bằng AJAX
        [HttpGet]
        public async Task<IActionResult> LayDanhSach(
            bool tatCa = false)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Unauthorized();
            }

            var truyVan = _context.ThongBao
                .AsNoTracking()
                .Where(tb =>
                    tb.MaTaiKhoanId == maTaiKhoan
                    && tb.DonHang!.MaTaiKhoanId == maTaiKhoan);

            int soChuaDoc = await truyVan
                .CountAsync(tb => !tb.DaDoc);

            var danhSach = truyVan
                .OrderByDescending(tb => tb.NgayTao)
                .ThenByDescending(tb => tb.Id)
                .AsQueryable();

            if (!tatCa)
            {
                danhSach = danhSach.Take(5);
            }

            var thongBaos = await danhSach
                .Select(tb => new
                {
                    tb.Id,
                    tb.TieuDe,
                    tb.NoiDung,
                    tb.DaDoc,
                    tb.NgayTao,
                    tb.LoaiThongBao,
                    tb.MaDonHangId,

                    MaDonHang = tb.DonHang!.MaDonHang,

                    TongTien = tb.DonHang.TongTien,

                    SoSanPham = tb.DonHang.ChiTietDonHangs!
                        .Count(),

                    SanPham = tb.DonHang.ChiTietDonHangs!
                        .OrderBy(ct => ct.Id)
                        .Select(ct => new
                        {
                            TenSanPham = ct.SanPham!.TenSanPham,
                            HinhAnh = ct.SanPham.HinhAnh,
                            ct.SoLuong,
                            ct.DonGia
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Json(new
            {
                soChuaDoc,
                danhSach = thongBaos
            });
        }

        // Đánh dấu một thông báo đã đọc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DanhDauDaDoc(int id)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Unauthorized();
            }

            var thongBao = await _context.ThongBao
                .FirstOrDefaultAsync(tb =>
                    tb.Id == id
                    && tb.MaTaiKhoanId == maTaiKhoan);

            if (thongBao == null)
            {
                return NotFound();
            }

            thongBao.DaDoc = true;

            await _context.SaveChangesAsync();

            return Json(new
            {
                thanhCong = true
            });
        }

        // Đánh dấu toàn bộ thông báo đã đọc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DocTatCa()
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Unauthorized();
            }

            await _context.ThongBao
                .Where(tb =>
                    tb.MaTaiKhoanId == maTaiKhoan
                    && !tb.DaDoc)
                .ExecuteUpdateAsync(tb =>
                    tb.SetProperty(x => x.DaDoc, true));

            return Json(new
            {
                thanhCong = true
            });
        }
    }
}