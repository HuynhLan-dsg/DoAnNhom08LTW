using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom08LTW.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Truy vấn chung: chỉ lấy sản phẩm được phép bán
        private IQueryable<SanPham> TruyVanSanPham()
        {
            return _context.SanPham
                .AsNoTracking()
                .Include(sp => sp.DanhMuc)
                .Include(sp => sp.KhuyenMai)
                .Where(sp => sp.DangBan
                    && sp.DanhMuc != null
                    && sp.DanhMuc.DangHoatDong);
        }

        // 1. Lấy danh sách sản phẩm
        public List<SanPham> LayDanhSach()
        {
            return TruyVanSanPham()
                .OrderByDescending(sp => sp.NgayTao)
                .ThenByDescending(sp => sp.Id)
                .ToList();
        }

        // 2. Lấy chi tiết sản phẩm
        public SanPham? LayTheoId(int id)
        {
            return TruyVanSanPham()
                .FirstOrDefault(sp => sp.Id == id);
        }

        // 3. Lấy danh mục đang hoạt động
        public List<DanhMuc> LayDanhMuc()
        {
            return _context.DanhMuc
                .AsNoTracking()
                .Where(dm => dm.DangHoatDong)
                .OrderBy(dm => dm.TenDanhMuc)
                .ToList();
        }

        // 4. Lấy danh sách thương hiệu
        public List<string> LayThuongHieu()
        {
            return TruyVanSanPham()
                .Select(sp => sp.ThuongHieu)
                .Where(th => th != "")
                .Distinct()
                .OrderBy(th => th)
                .ToList();
        }

        // 5. Lấy tối đa 4 sản phẩm liên quan
        public List<SanPham> LaySanPhamLienQuan(
            int id, int maDanhMucId)
        {
            return TruyVanSanPham()
                .Where(sp => sp.MaDanhMucId == maDanhMucId
                    && sp.Id != id)
                .OrderByDescending(sp => sp.SoLuongTon > 0)
                .ThenByDescending(sp => sp.NgayTao)
                .ThenByDescending(sp => sp.Id)
                .Take(4)
                .ToList();
        }
    }
}