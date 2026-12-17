using MedGuard.Data;
using MedGuard.Identity;
using MedGuard.Services;
using MedGuard.Core.Interfaces;
using MedGuard.Core.Repositories;
using MedGuard.Core.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedGuard
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder =
                WebApplication.CreateBuilder(args);

            // Database
            string connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Databaseforbindelsen mangler.");

            builder.Services.AddDbContext<ApplicationDbContext>(
                options => options.UseSqlite(connectionString));

            // Authentication
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
                options =>
                {
                    options.Password.RequiredLength = 15;
                    options.Password.RequireDigit = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;

                    options.User.RequireUniqueEmail = true;

                    options.Lockout.DefaultLockoutTimeSpan =
                        TimeSpan.FromMinutes(15);

                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.AllowedForNewUsers = true;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            // Cookie security
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy =
                    CookieSecurePolicy.Always;

                options.Cookie.SameSite = SameSiteMode.Strict;

                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";

                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.SlidingExpiration = false;
            });

            // Authorization
            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy =
                    new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
            });

            // Razor Pages
            builder.Services.AddRazorPages();

            // AI service
            builder.Services.AddHttpClient<OllamaService>();

            // Repository
            builder.Services.AddScoped<
                IPatientRepository, PatientRepository>();

            // Patient access – styres via appsettings.json!
            bool useVulnerable = builder.Configuration
                .GetValue<bool>("SecuritySettings:UseVulnerableAccess");

            if (useVulnerable)
            {
                builder.Services.AddScoped<
                    IPatientAccessService, VulnerablePatientAccessService>();
            }
            else
            {
                builder.Services.AddScoped<
                    IPatientAccessService, PatientAccessService>();
            }

            // Application services
            builder.Services.AddScoped<PatientToolService>();
            builder.Services.AddScoped<DocumentService>();
            builder.Services.AddScoped<SecurityLogService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<EmployeeContext>();
            builder.Services.AddScoped<AssistantAccessPolicy>();

            // Database seeding
            builder.Services.AddScoped<DatabaseSeeder>();

            WebApplication app = builder.Build();

            // Create development accounts
            if (app.Environment.IsDevelopment())
            {
                using IServiceScope serviceScope =
                    app.Services.CreateScope();

                DatabaseSeeder databaseSeeder =
                    serviceScope.ServiceProvider
                        .GetRequiredService<DatabaseSeeder>();

                await databaseSeeder.SeedAsync();
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets().AllowAnonymous();
            app.MapRazorPages().WithStaticAssets();

            await app.RunAsync();
        }
    }
}