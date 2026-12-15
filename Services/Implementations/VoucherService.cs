using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services.Interfaces;

namespace DoAnNhom08LTW.Services.Implementations
{
    // ===== XỬ LÝ NGHIỆP VỤ VOUCHER =====
    public class VoucherService : IVoucherService
    {
        private readonly IVoucherRepository _khoVoucher;

        public VoucherService(IVoucherRepository khoVoucher)
        {
            _khoVoucher = khoVoucher;
        }

        // Lấy voucher theo Id
        public Voucher? LayTheoId(int voucherId)
        {
            return _khoVoucher.LayTheoId(voucherId);
        }

        // Kiểm tra điều kiện sử dụng voucher
        public string KiemTraVoucher(Voucher voucher, decimal tongTien)
        {
            if (voucher.TrangThai == false)
            {
                return "Voucher đã ngừng hoạt động";
            }
            else if (DateTime.Now < voucher.NgayBatDau)
            {
                return "Voucher chưa đến ngày sử dụng";
            }
            else if (DateTime.Now > voucher.NgayKetThuc)
            {
                return "Voucher đã hết hạn";
            }
            else if (voucher.SoLuong <= 0)
            {
                return "Voucher đã hết lượt sử dụng";
            }
            else if (tongTien <= 0)
            {
                return "Vui lòng chọn sản phẩm";
            }
            else if (tongTien < voucher.DonHangToiThieu)
            {
                decimal tienConThieu =
                    voucher.DonHangToiThieu - tongTien;

                return "Cần mua thêm "
                    + tienConThieu.ToString("N0") + " đ";
            }

            return "";
        }

        // Tính số tiền được giảm
        public decimal TinhTienGiam(Voucher voucher, decimal tongTien)
        {
            decimal tienGiam = 0;

            if (KiemTraVoucher(voucher, tongTien) != "")
            {
                return 0;
            }

            if (voucher.LoaiGiam == "Tien")
            {
                tienGiam = voucher.GiaTriGiam;
            }
            else if (voucher.LoaiGiam == "PhanTram")
            {
                tienGiam = tongTien * voucher.GiaTriGiam / 100;
            }

            // Kiểm tra mức giảm tối đa
            if (voucher.GiamToiDa.HasValue)
            {
                if (tienGiam > voucher.GiamToiDa.Value)
                {
                    tienGiam = voucher.GiamToiDa.Value;
                }
            }

            // Không được giảm nhiều hơn tổng tiền
            if (tienGiam > tongTien)
            {
                tienGiam = tongTien;
            }

            return Math.Round(tienGiam, 2);
        }

        // Lấy danh sách voucher và kiểm tra từng voucher
        public List<VoucherViewModel> LayDanhSach(decimal tongTien)
        {
            List<VoucherViewModel> danhSach = new();

            foreach (var voucher in _khoVoucher.LayDanhSach())
            {
                string lyDo = KiemTraVoucher(voucher, tongTien);

                VoucherViewModel thongTin = new VoucherViewModel
                {
                    Id = voucher.Id,
                    MaVoucher = voucher.MaVoucher,
                    TenVoucher = voucher.TenVoucher,
                    LoaiGiam = voucher.LoaiGiam,
                    GiaTriGiam = voucher.GiaTriGiam,
                    DonHangToiThieu = voucher.DonHangToiThieu,
                    GiamToiDa = voucher.GiamToiDa,
                    SoLuong = voucher.SoLuong,
                    NgayKetThuc = voucher.NgayKetThuc,
                    CoTheSuDung = lyDo == "",
                    LyDo = lyDo,
                    TienGiam = TinhTienGiam(voucher, tongTien)
                };

                danhSach.Add(thongTin);
            }

            return danhSach
                .OrderByDescending(v => v.CoTheSuDung)
                .ThenBy(v => v.DonHangToiThieu)
                .ToList();
        }
    }
    
}