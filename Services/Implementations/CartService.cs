using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services.Interfaces;

namespace DoAnNhom08LTW.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _nguCanhHttp;
        private readonly IProductRepository _khoSanPham;
        private readonly IProductService _dichVuSanPham;
        private readonly IVoucherService _dichVuVoucher;

        public CartService(
            IHttpContextAccessor nguCanhHttp,
            IProductRepository khoSanPham,
            IProductService dichVuSanPham,
            IVoucherService dichVuVoucher)
        {
            _nguCanhHttp = nguCanhHttp;
            _khoSanPham = khoSanPham;
            _dichVuSanPham = dichVuSanPham;
            _dichVuVoucher = dichVuVoucher;
        }

        // ===== GIỎ HÀNG THEO TÀI KHOẢN =====

        // Lấy mã tài khoản đang đăng nhập
        private string? LayMaTaiKhoan()
        {
            return _nguCanhHttp.HttpContext!
                .User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Lấy khóa giỏ hàng riêng của từng tài khoản
        private string LayKhoaGioHang()
        {
            return "GioHang_" + LayMaTaiKhoan();
        }

        // Lấy Session hiện tại
        private ISession LaySession()
        {
            return _nguCanhHttp.HttpContext!.Session;
        }

        // Kiểm tra khách hàng đã đăng nhập chưa
        private bool DaDangNhap()
        {
            if (_nguCanhHttp.HttpContext!
                .User.Identity?.IsAuthenticated == true
                && !string.IsNullOrEmpty(LayMaTaiKhoan()))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // ====================================


        // 1. Dữ liệu cần lưu trong Session
        public class DuLieuGioHang
        {
            public int SanPhamId { get; set; }

            public int SoLuong { get; set; }

            public bool DuocChon { get; set; } = true;
        }


        // 2. Đọc giỏ hàng từ Session
        private List<DuLieuGioHang> DocGioHang()
        {
            if (!DaDangNhap())
            {
                return new List<DuLieuGioHang>();
            }

            string? duLieu = LaySession()
                .GetString(LayKhoaGioHang());

            if (string.IsNullOrEmpty(duLieu))
            {
                return new List<DuLieuGioHang>();
            }

            var gioHang = JsonSerializer
                .Deserialize<List<DuLieuGioHang>>(duLieu);

            if (gioHang == null)
            {
                return new List<DuLieuGioHang>();
            }
            else
            {
                return gioHang;
            }
        }


        // 3. Lưu giỏ hàng vào Session
        private void LuuGioHang(
            List<DuLieuGioHang> gioHang)
        {
            if (DaDangNhap())
            {
                string duLieu =
                    JsonSerializer.Serialize(gioHang);

                LaySession().SetString(
                    LayKhoaGioHang(), duLieu);
            }
        }


        // 4. Lấy thông tin giỏ hàng để hiển thị
        public CartViewModel LayGioHang()
        {
            var gioHang = DocGioHang();

            var moHinh = new CartViewModel();

            foreach (var matHang in gioHang)
            {
                // Lấy thông tin mới nhất từ database
                var sanPham = _khoSanPham
                    .LayTheoId(matHang.SanPhamId);

                // Kiểm tra sản phẩm còn được bán không
                if (sanPham == null)
                {
                    moHinh.SanPhams.Add(
                        new CartItemViewModel
                        {
                            SanPhamId = matHang.SanPhamId,
                            TenSanPham =
                                "Sản phẩm không còn được bán",
                            SoLuong = matHang.SoLuong,
                            SoLuongTon = 0,
                            DuocChon = matHang.DuocChon
                        });
                }
                else
                {
                    moHinh.SanPhams.Add(
                        new CartItemViewModel
                        {
                            SanPhamId = sanPham.Id,
                            TenSanPham = sanPham.TenSanPham,
                            HinhAnh = sanPham.HinhAnh,
                            GiaBan = sanPham.GiaBan,

                            // Tính giá sau khuyến mãi
                            DonGia = _dichVuSanPham
                                .TinhGiaSauGiam(sanPham),

                            SoLuong = matHang.SoLuong,
                            SoLuongTon = sanPham.SoLuongTon,
                            DuocChon = matHang.DuocChon
                        });
                }
            }

            // ===== PHẦN THƯ: CẬP NHẬT VOUCHER =====

            CapNhatVoucher(moHinh);

            // ====================================

            return moHinh;
        }


        // 5. Thêm sản phẩm vào giỏ hàng
        public bool ThemSanPham(
            int sanPhamId, int soLuong)
        {
            // Kiểm tra đăng nhập
            if (!DaDangNhap())
            {
                return false;
            }

            var sanPham = _khoSanPham
                .LayTheoId(sanPhamId);

            // Kiểm tra sản phẩm có tồn tại không
            if (sanPham == null)
            {
                return false;
            }

            // Kiểm tra số lượng mua
            if (soLuong <= 0)
            {
                return false;
            }

            var gioHang = DocGioHang();

            // Tìm sản phẩm đã có trong giỏ hàng
            var matHang = gioHang.FirstOrDefault(
                sp => sp.SanPhamId == sanPhamId);

            if (matHang != null)
            {
                // Kiểm tra số lượng sau khi cộng dồn
                if (soLuong >
                    sanPham.SoLuongTon - matHang.SoLuong)
                {
                    return false;
                }

                // Cộng thêm số lượng
                matHang.SoLuong += soLuong;

                matHang.DuocChon = true;
            }
            else
            {
                // Kiểm tra số lượng tồn kho
                if (soLuong > sanPham.SoLuongTon)
                {
                    return false;
                }

                // Thêm sản phẩm mới vào giỏ hàng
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
        public bool CapNhatSoLuong(
            int sanPhamId, int soLuong)
        {
            if (!DaDangNhap())
            {
                return false;
            }

            var sanPham = _khoSanPham
                .LayTheoId(sanPhamId);

            // Kiểm tra sản phẩm
            if (sanPham == null)
            {
                return false;
            }

            // Kiểm tra số lượng
            if (soLuong <= 0)
            {
                return false;
            }

            // Không cho mua vượt quá tồn kho
            if (soLuong > sanPham.SoLuongTon)
            {
                return false;
            }

            var gioHang = DocGioHang();

            var matHang = gioHang.FirstOrDefault(
                sp => sp.SanPhamId == sanPhamId);

            if (matHang == null)
            {
                return false;
            }
            else
            {
                // Thay số lượng cũ bằng số lượng mới
                matHang.SoLuong = soLuong;

                LuuGioHang(gioHang);

                return true;
            }
        }


        // 7. Xóa sản phẩm khỏi giỏ hàng
        public void XoaSanPham(int sanPhamId)
        {
            var gioHang = DocGioHang();

            gioHang.RemoveAll(
                sp => sp.SanPhamId == sanPhamId);

            LuuGioHang(gioHang);
        }


        // 8. Chọn hoặc bỏ chọn một sản phẩm
        public void ChonSanPham(
            int sanPhamId, bool duocChon)
        {
            var gioHang = DocGioHang();

            var matHang = gioHang.FirstOrDefault(
                sp => sp.SanPhamId == sanPhamId);

            if (matHang != null)
            {
                matHang.DuocChon = duocChon;

                LuuGioHang(gioHang);
            }
        }


        // 9. Chọn hoặc bỏ chọn tất cả sản phẩm
        public void ChonTatCa(bool duocChon)
        {
            var gioHang = DocGioHang();

            foreach (var matHang in gioHang)
            {
                matHang.DuocChon = duocChon;
            }

            LuuGioHang(gioHang);
        }


        // 10. Tính tổng số lượng sản phẩm
        public int LayTongSoLuong()
        {
            var gioHang = DocGioHang();

            int tongSoLuong = 0;

            foreach (var matHang in gioHang)
            {
                tongSoLuong += matHang.SoLuong;
            }

            return tongSoLuong;
        }


        // 11. Xóa các sản phẩm đã được chọn
        public void XoaSanPhamDaChon()
        {
            var gioHang = DocGioHang();

            gioHang.RemoveAll(
                sp => sp.DuocChon == true);

            LuuGioHang(gioHang);
        }


        // ===== PHẦN THƯ: XỬ LÝ VOUCHER GIỎ HÀNG =====

        // 12. Lấy khóa voucher riêng của từng tài khoản
        private string LayKhoaVoucher()
        {
            return "Voucher_" + LayMaTaiKhoan();
        }


        // 13. Chọn voucher
        public string ChonVoucher(int voucherId)
        {
            if (!DaDangNhap())
            {
                return "Vui lòng đăng nhập";
            }

            var gioHang = LayGioHang();

            if (!gioHang.CoTheThanhToan)
            {
                return "Vui lòng chọn sản phẩm hợp lệ";
            }

            var voucher = _dichVuVoucher
                .LayTheoId(voucherId);

            if (voucher == null)
            {
                return "Voucher không tồn tại";
            }

            string lyDo = _dichVuVoucher
                .KiemTraVoucher(voucher, gioHang.TongTien);

            if (lyDo != "")
            {
                return lyDo;
            }

            // Lưu voucher đang chọn vào Session
            LaySession().SetInt32(
                LayKhoaVoucher(), voucherId);

            return "";
        }


        // 14. Bỏ voucher đang sử dụng
        public void BoVoucher()
        {
            if (DaDangNhap())
            {
                LaySession().Remove(LayKhoaVoucher());
            }
        }


        // 15. Cập nhật voucher theo sản phẩm đang chọn
        private void CapNhatVoucher(CartViewModel gioHang)
        {
            if (!DaDangNhap())
            {
                return;
            }

            // Lấy danh sách voucher từ database
            gioHang.DanhSachVoucher =
                _dichVuVoucher.LayDanhSach(gioHang.TongTien);

            // Lấy voucher khách hàng đang chọn
            int? voucherId =
                LaySession().GetInt32(LayKhoaVoucher());

            if (voucherId == null)
            {
                return;
            }

            var voucher =
                _dichVuVoucher.LayTheoId(voucherId.Value);

            // Bỏ voucher nếu giỏ hàng không hợp lệ
            if (voucher == null || !gioHang.CoTheThanhToan)
            {
                BoVoucher();
                return;
            }

            // Kiểm tra lại điều kiện sử dụng voucher
            string lyDo = _dichVuVoucher.KiemTraVoucher(
                voucher, gioHang.TongTien);

            if (lyDo != "")
            {
                BoVoucher();
                return;
            }

            // Lưu thông tin voucher vào ViewModel
            gioHang.VoucherId = voucher.Id;
            gioHang.MaVoucher = voucher.MaVoucher;

            // Tính số tiền được giảm
            gioHang.TienGiamVoucher =
                _dichVuVoucher.TinhTienGiam(
                    voucher, gioHang.TongTien);
        }

        // ====================================
    }
}