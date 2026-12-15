using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;

namespace DoAnNhom08LTW.Services.Interfaces
{
    // ===== INTERFACE SERVICE VOUCHER =====
    public interface IVoucherService
    {
        List<VoucherViewModel> LayDanhSach(decimal tongTien);

        Voucher? LayTheoId(int voucherId);

        string KiemTraVoucher(Voucher voucher, decimal tongTien);

        decimal TinhTienGiam(Voucher voucher, decimal tongTien);
    }
    
}