using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels.Admin;
using DoAnNhom08LTW.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom08LTW.Repositories.Implementations
{
    public class AdminVoucherRepository : IAdminVoucherRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminVoucherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Voucher>> GetAllAsync(string? keyword = null, bool? trangThai = null, string? tinhTrang = null)
        {
            var query = _context.Voucher.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var trimmed = keyword.Trim();
                query = query.Where(v =>
                    v.MaVoucher.Contains(trimmed) ||
                    v.TenVoucher.Contains(trimmed));
            }

            if (trangThai.HasValue)
            {
                query = query.Where(v => v.TrangThai == trangThai.Value);
            }

            if (!string.IsNullOrWhiteSpace(tinhTrang))
            {
                var now = DateTime.Now;
                switch (tinhTrang.Trim())
                {
                    case VoucherHelper.ConHieuLuc:
                        query = query.Where(v => v.TrangThai && v.SoLuong > 0 && v.NgayBatDau <= now && v.NgayKetThuc >= now);
                        break;
                    case VoucherHelper.SapApDung:
                        query = query.Where(v => v.TrangThai && v.NgayBatDau > now);
                        break;
                    case VoucherHelper.HetHan:
                        query = query.Where(v => v.NgayKetThuc < now);
                        break;
                    case VoucherHelper.HetLuot:
                        query = query.Where(v => v.SoLuong <= 0);
                        break;
                    case VoucherHelper.TamTat:
                        query = query.Where(v => !v.TrangThai);
                        break;
                }
            }

            return await query
                .OrderByDescending(v => v.Id)
                .ToListAsync();
        }

        public async Task<Voucher?> GetByIdAsync(int id)
        {
            return await _context.Voucher.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<bool> ExistsByCodeAsync(string maVoucher, int? excludeId = null)
        {
            var normalized = VoucherHelper.NormalizeCode(maVoucher);
            var query = _context.Voucher.Where(v => v.MaVoucher.ToUpper() == normalized);
            if (excludeId.HasValue)
            {
                query = query.Where(v => v.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<Dictionary<int, int>> GetOrderUsageCountsAsync(IEnumerable<int> voucherIds)
        {
            var ids = voucherIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<int, int>();
            }

            var cancelledStatuses = OrderStatusHelper.GetStatusAliases(OrderStatusHelper.DaHuy);
            return await _context.DonHang
                .Where(d => d.MaVoucherId.HasValue
                    && ids.Contains(d.MaVoucherId.Value)
                    && !cancelledStatuses.Contains(d.TrangThai))
                .GroupBy(d => d.MaVoucherId!.Value)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }

        public async Task AddAsync(Voucher voucher)
        {
            await _context.Voucher.AddAsync(voucher);
        }

        public async Task UpdateAsync(Voucher voucher)
        {
            _context.Voucher.Update(voucher);
            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
