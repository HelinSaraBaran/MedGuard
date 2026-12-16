using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MedGuard.Pages
{
    [Authorize]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public class LiveLabModel : PageModel
    {
        private readonly IWebHostEnvironment environment;

        public LiveLabModel(
            IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        public IActionResult OnGet()
        {
            if (!environment.IsDevelopment())
            {
                return NotFound();
            }

            return Page();
        }
    }
}