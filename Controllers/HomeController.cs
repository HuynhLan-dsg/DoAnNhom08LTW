using DoAnNhom08LTW.Filters;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DoAnNhom08LTW.Controllers
{
    [BlockAdminFromUserArea]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly IProductService _productService;

        public HomeController(
            ILogger<HomeController> logger,
            IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        // Hiển thị trang chủ
        public IActionResult Index()
        {
            var model = _productService.LayTrangChu();

            return View(model);
        }

        // Xử lý lỗi
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}