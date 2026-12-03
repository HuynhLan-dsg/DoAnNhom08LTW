using System.Text.Json;
using Microsoft.AspNetCore.Http;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services.Interfaces;

namespace DoAnNhom08LTW.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IProductRepository _repository;
        private readonly IProductService _productService;

        // Tên khóa dùng để lưu giỏ hàng trong Session
        private const string KhoaGioHang = "GioHang";

        public CartService(
            IHttpContextAccessor httpContextAccessor,
            IProductRepository repository,
            IProductService productService)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = repository;
            _productService = productService;
        }

        // Lấy Session của người dùng hiện tại
        private ISession Session =>
            _httpContextAccessor.HttpContext!.Session;


        // 1. Dữ liệu cần lưu trong Session
        public class DuLieuGioHang
        {
            public int SanPhamId { get; set; }

            public int SoLuong { get; set; }

            public bool DuocChon { get; set; } = true;
        }


        // 2. Đọc danh sách giỏ hàng từ Session
        private List<DuLieuGioHang> DocGioHang()
        {
            string? json = Session.GetString(KhoaGioHang);

            if (string.IsNullOrEmpty(json))
            {
                return new List<DuLieuGioHang>();
            }

            return JsonSerializer
                .Deserialize<List<DuLieuGioHang>>(json)
                ?? new List<DuLieuGioHang>();
        }


        // 3. Lưu danh sách giỏ hàng vào Session
        private void LuuGioHang(List<DuLieuGioHang> gioHang)
        {
            string json = JsonSerializer.Serialize(gioHang);

            Session.SetString(KhoaGioHang, json);
        }


        // 4. Lấy thông tin giỏ hàng để hiển thị
        public CartViewModel LayGioHang()
        {
            var gioHang = DocGioHang();

            var model = new CartViewModel();

            foreach (var item in gioHang)
            {
                // Lấy thông tin sản phẩm mới nhất từ database
                var sp = _repository.LayTheoId(item.SanPhamId);

                // Sản phẩm không còn được bán
                if (sp == null)
                {
                    model.SanPhams.Add(new CartItemViewModel
                    {
                        SanPhamId = item.SanPhamId,
                        TenSanPham = "Sản phẩm không còn được bán",
                        SoLuong = item.SoLuong,
                        SoLuongTon = 0,
                        DuocChon = item.DuocChon
                    });

                    continue;
                }

                // Chuyển dữ liệu sang ViewModel
                model.SanPhams.Add(new CartItemViewModel
                {
                    SanPhamId = sp.Id,
                    TenSanPham = sp.TenSanPham,
                    HinhAnh = sp.HinhAnh,
                    GiaBan = sp.GiaBan,

                    // Tính lại giá sau khuyến mãi
                    DonGia = _productService.TinhGiaSauGiam(sp),

                    SoLuong = item.SoLuong,
                    SoLuongTon = sp.SoLuongTon,
                    DuocChon = item.DuocChon
                });
            }

            return model;
        }


        // 5. Thêm sản phẩm vào giỏ hàng
        public bool ThemSanPham(int sanPhamId, int soLuong)
        {
            var sp = _repository.LayTheoId(sanPhamId);

            // Kiểm tra sản phẩm và số lượng
            if (sp == null || soLuong <= 0)
            {
                return false;
            }

            var gioHang = DocGioHang();

            // Tìm sản phẩm trong giỏ hàng
            var item = gioHang.FirstOrDefault(
                x => x.SanPhamId == sanPhamId);

            if (item != null)
            {
                // Kiểm tra tổng số lượng sau khi cộng dồn
                if (soLuong > sp.SoLuongTon - item.SoLuong)
                {
                    return false;
                }

                // Sản phẩm đã có thì cộng dồn số lượng
                item.SoLuong += soLuong;
                item.DuocChon = true;
            }
            else
            {
                // Kiểm tra số lượng tồn kho
                if (soLuong > sp.SoLuongTon)
                {
                    return false;
                }

                // Sản phẩm chưa có thì thêm mới
                gioHang.Add(new DuLieuGioHang
                {
                    SanPhamId = sanPhamId,
                    SoLuong = soLuong,
                    DuocChon = true
                });
            }

            LuuGioHang(gioHang);

            return true;
        }


        // 6. Cập nhật số lượng sản phẩm
        public bool CapNhatSoLuong(int sanPhamId, int soLuong)
        {
            var sp = _repository.LayTheoId(sanPhamId);

            // Kiểm tra sản phẩm và số lượng tồn kho
            if (sp == null ||
                soLuong <= 0 ||
                soLuong > sp.SoLuongTon)
            {
                return false;
            }

            var gioHang = DocGioHang();

            var item = gioHang.FirstOrDefault(
                x => x.SanPhamId == sanPhamId);

            if (item == null)
            {
                return false;
            }

            // Thay thế số lượng cũ bằng số lượng mới
            item.SoLuong = soLuong;

            LuuGioHang(gioHang);

            return true;
        }


        // 7. Xóa sản phẩm khỏi giỏ hàng
        public void XoaSanPham(int sanPhamId)
        {
            var gioHang = DocGioHang();

            gioHang.RemoveAll(
                x => x.SanPhamId == sanPhamId);

            LuuGioHang(gioHang);
        }


        // 8. Chọn hoặc bỏ chọn một sản phẩm
        public void ChonSanPham(int sanPhamId, bool duocChon)
        {
            var gioHang = DocGioHang();

            var item = gioHang.FirstOrDefault(
                x => x.SanPhamId == sanPhamId);

            if (item != null)
            {
                item.DuocChon = duocChon;

                LuuGioHang(gioHang);
            }
        }


        // 9. Chọn hoặc bỏ chọn tất cả sản phẩm
        public void ChonTatCa(bool duocChon)
        {
            var gioHang = DocGioHang();

            foreach (var item in gioHang)
            {
                item.DuocChon = duocChon;
            }

            LuuGioHang(gioHang);
        }


        // 10. Lấy tổng số lượng sản phẩm trong giỏ
        public int LayTongSoLuong()
        {
            var gioHang = DocGioHang();

            return gioHang.Sum(x => x.SoLuong);
        }


        // 11. Xóa các sản phẩm đã được chọn
        public void XoaSanPhamDaChon()
        {
            var gioHang = DocGioHang();

            gioHang.RemoveAll(x => x.DuocChon);

            LuuGioHang(gioHang);
        }
    }
}