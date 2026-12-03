namespace DoAnNhom08LTW.Models.ViewModels
{
    public class HomeViewModel
    {
        // Danh sách danh mục
        public List<DanhMuc> DanhMucs
        { get; set; } = new();

        // Sản phẩm mới nhất
        public List<ProductItemViewModel> SanPhamMoi
        { get; set; } = new();

        // Sản phẩm nổi bật
        public List<ProductItemViewModel> SanPhamNoiBat
        { get; set; } = new();

        // Sản phẩm đang khuyến mãi
        public List<ProductItemViewModel> SanPhamKhuyenMai
        { get; set; } = new();
    }
}