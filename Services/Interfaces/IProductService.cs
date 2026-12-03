using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;

namespace DoAnNhom08LTW.Services.Interfaces
{
    public interface IProductService
    {
        // Tính giá sau khuyến mãi
        decimal TinhGiaSauGiam(SanPham sp); //Tính giá bán thực tế của sản phẩm
        //Hàm TinhGiaSauGiam() sau này có thể tái sử dụng cho trang chủ, giỏ hàng và thanh toán, không cần viết lại công thức tính giá.

        // Chuyển sản phẩm thành dữ liệu hiển thị
        ProductItemViewModel TaoProductItem(SanPham sp); //Chuẩn bị dữ liệu sản phẩm để hiển thị

        // Lấy danh sách, tìm kiếm, lọc, sắp xếp, phân trang
        ProductListViewModel LayDanhSach( //Xử lý toàn bộ trang danh sách sản phẩm
            string? tuKhoa,
            int? danhMucId,
            string? thuongHieu,
            decimal? giaTu,
            decimal? giaDen,
            string sapXep,
            int trang);

        // Lấy chi tiết và sản phẩm liên quan
        ProductDetailViewModel? LayChiTiet(int id); //Lấy chi tiết và sản phẩm liên quan

        // Lấy dữ liệu trang chủ
        HomeViewModel LayTrangChu();
    }
}