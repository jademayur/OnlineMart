using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineMart.Filter
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");
            var userType = context.HttpContext.Session.GetString("UserType");

            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();

            // Allow Login + Register
            if (controller == "Account" &&
                (action == "Login" || action == "Register"))
            {
                return;
            }

            // Block if not logged in
            if (userId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // ⭐ ROLE-BASED ACCESS CONTROL ⭐

            // 1) CUSTOMER RESTRICTIONS
            if (userType == "Customer")
            {
                // Change controller/action as per your requirement
                bool isAllowed =
                     // Allow Product/List
                         (controller == "Product" && action == "List") || 

                         (controller == "Cart") ||

                         (controller == "User" && action == "Orders") ||

                    // Allow Logout
                         (controller == "Account" && action == "Logout");

                if (!isAllowed)
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    return;
                }
            }

            // 2) VENDOR RESTRICTIONS (optional)
            if (userType == "Vendor")
            {
                // Vendor should not access UserList
                if (controller == "User")
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    return;
                }
            }

            // 3) ADMIN has full access — No blocking
        }

    }
}
