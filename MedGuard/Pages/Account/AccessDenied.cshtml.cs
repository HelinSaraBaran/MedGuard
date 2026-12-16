using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MedGuard.Pages.Account
{
    [Authorize]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public class AccessDeniedModel : PageModel
    {
        public void OnGet()
        {
            Response.StatusCode =
                StatusCodes.Status403Forbidden;
        }
    }
}