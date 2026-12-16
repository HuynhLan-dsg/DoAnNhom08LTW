using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels.Admin;

namespace DoAnNhom08LTW.Services.Interfaces
{
    public interface IAdminVoucherService
    {
        Task<IEnumerable<Voucher>> GetAllAsync(string? keyword = null, bool? trangThai = null, string? tinhTrang = null);
        Task<Dictionary<int, int>> GetOrderUsageCountsAsync(IEnumerable<int> voucherIds);
        Task<VoucherFormViewModel?> GetFormByIdAsync(int id);
        Task<(bool success, string message)> CreateAsync(VoucherFormViewModel model);
        Task<(bool success, string message)> UpdateAsync(VoucherFormViewModel model);
        Task<(bool success, string message)> ToggleStatusAsync(int id);
    }
}
