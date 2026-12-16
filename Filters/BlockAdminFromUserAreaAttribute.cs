using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DoAnNhom08LTW.Filters
{
    public class BlockAdminFromUserAreaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            // Kiểm tra người dùng có vai trò Admin không
            if (context.HttpContext.User.IsInRole("Admin"))
            {
                // Chuyển Admin về Dashboard
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" });

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}