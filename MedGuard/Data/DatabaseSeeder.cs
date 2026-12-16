using MedGuard.Identity;
using Microsoft.AspNetCore.Identity;

namespace MedGuard.Data
{
    public class DatabaseSeeder
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;
        private readonly IWebHostEnvironment environment;

        public DatabaseSeeder(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            this.userManager = userManager;
            this.configuration = configuration;
            this.environment = environment;
        }

        public async Task SeedAsync()
        {
            if (!environment.IsDevelopment())
            {
                return;
            }

            await CreateEmployeeAsync(
                "EmployeeA",
                "Sarah Andersen",
                "Afdeling A");

            await CreateEmployeeAsync(
                "EmployeeB",
                "Emma Nielsen",
                "Afdeling B");
        }

        private async Task CreateEmployeeAsync(
            string configurationKey,
            string fullName,
            string department)
        {
            string? email = configuration[
                $"SeedUsers:{configurationKey}:Email"];

            string? password = configuration[
                $"SeedUsers:{configurationKey}:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.StartsWith("INDSÆT_"))
            {
                throw new InvalidOperationException(
                    $"Konfigurationen for {configurationKey} mangler.");
            }

            ApplicationUser? existingEmployee =
                await userManager.FindByEmailAsync(email);

            if (existingEmployee != null)
            {
                return;
            }

            ApplicationUser employee = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                Department = department,
                LockoutEnabled = true
            };

            IdentityResult result =
                await userManager.CreateAsync(employee, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Medarbejderkontoen {configurationKey} " +
                    "kunne ikke oprettes.");
            }
        }
    }
}