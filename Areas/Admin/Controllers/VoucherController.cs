using DoAnNhom08LTW.Models.ViewModels.Admin;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnNhom08LTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VoucherController : Controller
    {
        private readonly IAdminVoucherService _voucherService;
        private readonly ILogger<VoucherController> _logger;

        public VoucherController(
            IAdminVoucherService voucherService,
            ILogger<VoucherController> logger)
        {
            _voucherService = voucherService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? keyword, bool? trangThai, string? tinhTrang)
        {
            ViewBag.Keyword = keyword;
            ViewBag.TrangThai = trangThai;
            ViewBag.TinhTrang = tinhTrang;

            var vouchers = (await _voucherService.GetAllAsync(keyword, trangThai, tinhTrang)).ToList();
            ViewBag.UsageCounts = await _voucherService.GetOrderUsageCountsAsync(vouchers.Select(v => v.Id));

            return View(vouchers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new VoucherFormViewModel
            {
                LoaiGiam = PromotionHelper.PhanTram,
                DonHangToiThieu = 0,
                SoLuong = 100,
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddDays(30).AddHours(23).AddMinutes(59),
                TrangThai = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VoucherFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, message) = await _voucherService.CreateAsync(model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            _logger.LogInformation("Admin đã thêm voucher mới: {VoucherCode}.", VoucherHelper.NormalizeCode(model.MaVoucher));
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _voucherService.GetFormByIdAsync(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy voucher yêu cầu.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VoucherFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, message) = await _voucherService.UpdateAsync(model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            _logger.LogInformation("Admin đã cập nhật voucher {VoucherId}.", model.Id);
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, string? returnUrl = null)
        {
            var (success, message) = await _voucherService.ToggleStatusAsync(id);
            if (success)
            {
                _logger.LogInformation("Admin đã thay đổi trạng thái voucher {VoucherId}.", id);
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
