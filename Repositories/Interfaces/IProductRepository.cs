using DoAnNhom08LTW.Models;

namespace DoAnNhom08LTW.Repositories.Interfaces
{
    public interface IProductRepository
    {
        // Lấy danh sách sản phẩm đang bán
        List<SanPham> LayDanhSach();

        // Lấy một sản phẩm theo Id
        SanPham? LayTheoId(int id);

        // Lấy danh sách danh mục đang hoạt động
        List<DanhMuc> LayDanhMuc();

        // Lấy danh sách thương hiệu
        List<string> LayThuongHieu();

        // Lấy sản phẩm cùng danh mục
        List<SanPham> LaySanPhamLienQuan(
            int id, int maDanhMucId);
    }
}