using MedGuard.Identity;
using MedGuard.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace MedGuard.Services
{
    public class EmployeeContext
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly UserManager<ApplicationUser> userManager;

        public EmployeeContext(
            IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.userManager = userManager;
        }

        public async Task<Employee?> GetCurrentEmployeeAsync()
        {
            HttpContext? httpContext =
                httpContextAccessor.HttpContext;

            if (httpContext?.User.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            ApplicationUser? applicationUser =
                await userManager.GetUserAsync(httpContext.User);

            if (applicationUser == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(applicationUser.FullName) ||
                string.IsNullOrWhiteSpace(applicationUser.Department))
            {
                return null;
            }

            if (applicationUser.Department != "Afdeling A" &&
                applicationUser.Department != "Afdeling B")
            {
                return null;
            }

            Employee employee = new Employee
            {
                Id = applicationUser.Id,
                Name = applicationUser.FullName,
                Department = applicationUser.Department
            };

            return employee;
        }
    }
}