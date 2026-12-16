using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;

namespace DoAnNhom08LTW.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        Task<TaiKhoan> GetByEmailAsync(string email);
        Task AddAsync(TaiKhoan taiKhoan);
        Task SaveAsync();
        Task<TaiKhoan?> GetByIdAsync(int id);
        Task UpdateAsync(TaiKhoan taiKhoan);
        Task<IEnumerable<TaiKhoan>> GetAllAsync();
        // ================= GOOGLE LOGIN =================

        // Tìm liên kết bằng Google ID
        Task<TaiKhoanGoogle?> GetGoogleAccountAsync(
            string googleId);

        // Kiểm tra tài khoản đã liên kết Google chưa
        Task<TaiKhoanGoogle?> GetGoogleByAccountIdAsync(
            int accountId);

        // Thêm liên kết Google
        Task AddGoogleAccountAsync(
            TaiKhoanGoogle googleAccount);
    }
}
