using DoAnNhom08LTW.Models;

namespace DoAnNhom08LTW.Repositories.Interfaces
{
    // ===== PHẦN THƯ: INTERFACE VOUCHER =====
    public interface IVoucherRepository
    {
        List<Voucher> LayDanhSach();

        Voucher? LayTheoId(int voucherId);
    }
    // ====================================
}