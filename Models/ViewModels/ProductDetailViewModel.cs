namespace DoAnNhom08LTW.Models.ViewModels
{
    public class ProductDetailViewModel
    {
        public ProductItemViewModel SanPham
        { get; set; } = new();

        public List<ProductItemViewModel> SanPhamLienQuan
        { get; set; } = new();
    }
}