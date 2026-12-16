using DoAnNhom08LTW.Models;

namespace DoAnNhom08LTW.Repositories.Interfaces
{
    public interface IAdminVoucherRepository
    {
        Task<IEnumerable<Voucher>> GetAllAsync(string? keyword = null, bool? trangThai = null, string? tinhTrang = null);
        Task<Voucher?> GetByIdAsync(int id);
        Task<bool> ExistsByCodeAsync(string maVoucher, int? excludeId = null);
        Task<Dictionary<int, int>> GetOrderUsageCountsAsync(IEnumerable<int> voucherIds);
        Task AddAsync(Voucher voucher);
        Task UpdateAsync(Voucher voucher);
        Task SaveAsync();
    }
}
