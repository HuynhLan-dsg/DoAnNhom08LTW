using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Hubs;
using DoAnNhom08LTW.Middleware;
using DoAnNhom08LTW.Repositories.Implementations;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services;
using DoAnNhom08LTW.Services.Implementations;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom08LTW
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            // Đăng ký tài khoản
            builder.Services.AddScoped<
                IAccountRepository,
                AccountRepository>();

            builder.Services.AddScoped<
                IAccountService,
                AccountService>();

            builder.Services.AddScoped<EmailService>();

            // Đăng ký sản phẩm
            builder.Services.AddScoped<
                IProductRepository, ProductRepository>();

            builder.Services.AddScoped<
                IProductService, ProductService>();

            // Đăng ký giỏ hàng
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<
                ICartService, CartService>();

            // Đăng ký voucher
            builder.Services.AddScoped<
                IVoucherRepository, VoucherRepository>();

            builder.Services.AddScoped<
                IVoucherService, VoucherService>();

            // Đăng ký đặt hàng
            builder.Services.AddScoped<
                IDatHangService, DatHangService>();

            // Đăng ký danh mục
            builder.Services.AddScoped<
                ICategoryRepository, CategoryRepository>();

            builder.Services.AddScoped<
                ICategoryService, CategoryService>();

            // Đăng ký quản lý đơn hàng
            builder.Services.AddScoped<
                IOrderRepository, OrderRepository>();

            builder.Services.AddScoped<
                IOrderService, OrderService>();

            // Đăng ký quản lý sản phẩm
            builder.Services.AddScoped<
                IAdminProductRepository, AdminProductRepository>();

            builder.Services.AddScoped<
                IAdminProductService, AdminProductService>();

            // Đăng ký khuyến mãi
            builder.Services.AddScoped<
                IPromotionRepository, PromotionRepository>();

            builder.Services.AddScoped<
                IPromotionService, PromotionService>();

            builder.Services.AddScoped<
                IAdminVoucherRepository, AdminVoucherRepository>();

            builder.Services.AddScoped<
                IAdminVoucherService, AdminVoucherService>();

            builder.Services.AddScoped<
                IDashboardService, DashboardService>();

            // Kết nối cơ sở dữ liệu
            builder.Services.AddDbContext<ApplicationDbContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("conn")));

            // ================= AUTHENTICATION =================

            builder.Services
                .AddAuthentication(options =>
                {
                    // Cookie là phương thức đăng nhập chính
                    options.DefaultScheme =
                        CookieAuthenticationDefaults.AuthenticationScheme;

                    // Người chưa đăng nhập chuyển đến trang Login
                    options.DefaultChallengeScheme =
                        CookieAuthenticationDefaults.AuthenticationScheme;
                })

                // Đăng nhập bằng tài khoản thông thường
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";

                    options.LogoutPath = "/Account/Logout";

                    options.AccessDeniedPath =
                        "/Account/AccessDenied";

                    options.ExpireTimeSpan =
                        TimeSpan.FromHours(2);
                })

                // Đăng nhập bằng Google
                .AddGoogle(options =>
                {
                    options.ClientId =
                        builder.Configuration["Authentication:Google:ClientId"]
                        ?? throw new InvalidOperationException(
                            "Chưa cấu hình Google ClientId");

                    options.ClientSecret =
                        builder.Configuration["Authentication:Google:ClientSecret"]
                        ?? throw new InvalidOperationException(
                            "Chưa cấu hình Google ClientSecret");

                    options.CallbackPath = "/signin-google";

                    // Lưu thông tin Google vào Cookie tạm
                    options.SignInScheme = "GoogleExternal";
                });

            // Cookie tạm cho Google OAuth
            builder.Services
                .AddAuthentication()
                .AddCookie("GoogleExternal", options =>
                {
                    options.Cookie.Name =
                        ".DoAnNhom08LTW.GoogleExternal";

                    options.ExpireTimeSpan =
                        TimeSpan.FromMinutes(5);
                });

            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession();


            //dang ky
            builder.Services.AddSignalR();

            var app = builder.Build();

            app.UseMiddleware<ExceptionMiddleware>();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapHub<PaymentHub>("/paymentHub");

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}