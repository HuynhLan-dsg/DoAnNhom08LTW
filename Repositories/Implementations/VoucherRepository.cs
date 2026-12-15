using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom08LTW.Repositories.Implementations
{
    // ===== PHẦN THƯ: REPOSITORY VOUCHER =====
    public class VoucherRepository : IVoucherRepository
    {
        private readonly ApplicationDbContext _context;

        public VoucherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách voucher từ database
        public List<Voucher> LayDanhSach()
        {
            return _context.Voucher
                .AsNoTracking()
                .Where(v => v.TrangThai == true)
                .OrderBy(v => v.DonHangToiThieu)
                .ToList();
        }

        // Tìm voucher theo Id
        public Voucher? LayTheoId(int voucherId)
        {
            return _context.Voucher
                .AsNoTracking()
                .FirstOrDefault(v => v.Id == voucherId);
        }
    }
    // ====================================
}