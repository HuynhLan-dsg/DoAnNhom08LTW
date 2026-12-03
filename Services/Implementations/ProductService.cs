using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services.Interfaces;

namespace DoAnNhom08LTW.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        // 1. Tính giá sau khuyến mãi
        public decimal TinhGiaSauGiam(SanPham sp)
        {
            decimal giaBan = sp.GiaBan;
            var km = sp.KhuyenMai;
            DateTime homNay = DateTime.Today;

            // Không có khuyến mãi
            if (km == null)
            {
                return giaBan;
            }

            // Khuyến mãi không hoạt động hoặc hết hạn
            if (!km.TrangThai
                || homNay < km.NgayBatDau.Date
                || homNay > km.NgayKetThuc.Date
                || km.GiaTriGiam <= 0)
            {
                return giaBan;
            }

            decimal giaSauGiam = giaBan;

            // Giảm theo phần trăm
            if (km.LoaiGiam == "PhanTram")
            {
                giaSauGiam = giaBan -
                    giaBan * km.GiaTriGiam / 100;
            }
            // Giảm theo số tiền
            else if (km.LoaiGiam == "Tien")
            {
                giaSauGiam = giaBan - km.GiaTriGiam;
            }

            // Không cho giá bán nhỏ hơn 0
            return Math.Round(
                Math.Max(0, giaSauGiam), 2);
        }

        // 2. Tạo dữ liệu hiển thị sản phẩm
        public ProductItemViewModel TaoProductItem(SanPham sp)
        {
            return new ProductItemViewModel
            {
                SanPham = sp,
                GiaSauGiam = TinhGiaSauGiam(sp)
            };
        }

        // 3. Danh sách, tìm kiếm, lọc, sắp xếp, phân trang
        public ProductListViewModel LayDanhSach(
            string? tuKhoa,
            int? danhMucId,
            string? thuongHieu,
            decimal? giaTu,
            decimal? giaDen,
            string sapXep,
            int trang)
        {
            // Số sản phẩm trên một trang
            int kichThuocTrang = 12;

            // Chuẩn hóa dữ liệu đầu vào
            tuKhoa = tuKhoa?.Trim();
            thuongHieu = thuongHieu?.Trim();

            if (danhMucId <= 0)
            {
                danhMucId = null;
            }

            if (giaTu < 0)
            {
                giaTu = 0;
            }

            if (giaDen < 0)
            {
                giaDen = 0;
            }

            // Nếu nhập ngược khoảng giá thì đổi lại
            if (giaTu.HasValue && giaDen.HasValue
                && giaTu.Value > giaDen.Value)
            {
                (giaTu, giaDen) = (giaDen, giaTu);
            }

            // Lấy danh sách từ Repository
            var danhSach = _repository.LayDanhSach()
                .Select(sp => TaoProductItem(sp))
                .ToList();

            // 3.1. Tìm kiếm theo tên sản phẩm
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach
                    .Where(item => item.SanPham.TenSanPham
                        .Contains(tuKhoa,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // 3.2. Lọc theo danh mục
            if (danhMucId.HasValue)
            {
                danhSach = danhSach
                    .Where(item => item.SanPham.MaDanhMucId
                        == danhMucId.Value)
                    .ToList();
            }

            // 3.3. Lọc theo thương hiệu
            if (!string.IsNullOrWhiteSpace(thuongHieu))
            {
                danhSach = danhSach
                    .Where(item => string.Equals(
                        item.SanPham.ThuongHieu,
                        thuongHieu,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // 3.4. Lọc theo giá thấp nhất
            if (giaTu.HasValue)
            {
                danhSach = danhSach
                    .Where(item => item.GiaSauGiam
                        >= giaTu.Value)
                    .ToList();
            }

            // 3.5. Lọc theo giá cao nhất
            if (giaDen.HasValue)
            {
                danhSach = danhSach
                    .Where(item => item.GiaSauGiam
                        <= giaDen.Value)
                    .ToList();
            }

            // 3.6. Sắp xếp sản phẩm
            switch (sapXep)
            {
                case "gia-tang":
                    danhSach = danhSach
                        .OrderBy(item => item.GiaSauGiam)
                        .ThenBy(item => item.SanPham.Id)
                        .ToList();
                    break;

                case "gia-giam":
                    danhSach = danhSach
                        .OrderByDescending(item => item.GiaSauGiam)
                        .ThenBy(item => item.SanPham.Id)
                        .ToList();
                    break;

                case "ten-az":
                    danhSach = danhSach
                        .OrderBy(item => item.SanPham.TenSanPham)
                        .ThenBy(item => item.SanPham.Id)
                        .ToList();
                    break;

                case "ten-za":
                    danhSach = danhSach
                        .OrderByDescending(
                            item => item.SanPham.TenSanPham)
                        .ThenBy(item => item.SanPham.Id)
                        .ToList();
                    break;

                default:
                    sapXep = "moi";

                    danhSach = danhSach
                        .OrderByDescending(
                            item => item.SanPham.NgayTao)
                        .ThenByDescending(
                            item => item.SanPham.Id)
                        .ToList();
                    break;
            }

            // 3.7. Tính tổng số sản phẩm và số trang
            int tongSanPham = danhSach.Count;

            int tongTrang = (int)Math.Ceiling(
                (double)tongSanPham / kichThuocTrang);

            // Kiểm tra số trang hợp lệ
            if (trang < 1)
            {
                trang = 1;
            }

            if (tongTrang > 0 && trang > tongTrang)
            {
                trang = tongTrang;
            }

            if (tongTrang == 0)
            {
                trang = 1;
            }

            // Chỉ lấy sản phẩm thuộc trang hiện tại
            danhSach = danhSach
                .Skip((trang - 1) * kichThuocTrang)
                .Take(kichThuocTrang)
                .ToList();

            // 3.8. Trả toàn bộ dữ liệu về ViewModel
            return new ProductListViewModel
            {
                SanPhams = danhSach,
                DanhMucs = _repository.LayDanhMuc(),
                ThuongHieus = _repository.LayThuongHieu(),

                TuKhoa = tuKhoa,
                DanhMucId = danhMucId,
                ThuongHieu = thuongHieu,
                GiaTu = giaTu,
                GiaDen = giaDen,
                SapXep = sapXep,

                TrangHienTai = trang,
                TongTrang = tongTrang,
                TongSanPham = tongSanPham
            };
        }

        // 4. Xem chi tiết sản phẩm
        public ProductDetailViewModel? LayChiTiet(int id)
        {
            var sp = _repository.LayTheoId(id);

            // Không tìm thấy sản phẩm
            if (sp == null)
            {
                return null;
            }

            // Lấy sản phẩm liên quan
            var lienQuan = _repository
                .LaySanPhamLienQuan(sp.Id, sp.MaDanhMucId)
                .Select(item => TaoProductItem(item))
                .ToList();

            return new ProductDetailViewModel
            {
                SanPham = TaoProductItem(sp),
                SanPhamLienQuan = lienQuan
            };
        }

        // 5. Lấy dữ liệu hiển thị trang chủ
        public HomeViewModel LayTrangChu()
        {
            // Lấy danh sách sản phẩm đang bán
            var danhSach = _repository.LayDanhSach()
                .Select(sp => TaoProductItem(sp))
                .ToList();

            // Lấy 8 sản phẩm mới nhất
            var sanPhamMoi = danhSach
                .OrderByDescending(item => item.SanPham.NgayTao)
                .ThenByDescending(item => item.SanPham.Id)
                .Take(8)
                .ToList();

            // Lấy 8 sản phẩm nổi bật còn hàng
            var sanPhamNoiBat = danhSach
                .Where(item => item.ConHang)
                .OrderByDescending(item => item.CoKhuyenMai)
                .ThenByDescending(item => item.SanPham.SoLuongTon)
                .ThenByDescending(item => item.SanPham.NgayTao)
                .ThenByDescending(item => item.SanPham.Id)
                .Take(8)
                .ToList();

            // Lấy 8 sản phẩm đang khuyến mãi và còn hàng
            var sanPhamKhuyenMai = danhSach
                .Where(item => item.CoKhuyenMai && item.ConHang)
                .OrderByDescending(item =>
                    (item.SanPham.GiaBan - item.GiaSauGiam)
                    / item.SanPham.GiaBan)
                .ThenByDescending(item => item.SanPham.Id)
                .Take(8)
                .ToList();

            // Trả toàn bộ dữ liệu trang chủ
            return new HomeViewModel
            {
                DanhMucs = _repository.LayDanhMuc(),
                SanPhamMoi = sanPhamMoi,
                SanPhamNoiBat = sanPhamNoiBat,
                SanPhamKhuyenMai = sanPhamKhuyenMai
            };
        }
    }
}