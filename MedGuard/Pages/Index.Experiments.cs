using System.Text.Json;
using MedGuard.Core.Models;
using MedGuard.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedGuard.Pages
{
    public partial class IndexModel
    {
        public JsonElement? ExperimentConfiguration
        {
            get;
            private set;
        }

        public JsonElement? VulnerableResult
        {
            get;
            private set;
        }

        public JsonElement? SecuredResult
        {
            get;
            private set;
        }

        public async Task<IActionResult>
            OnGetExperimentComparisonAsync(
                [FromServices] ExperimentResultService experimentResultService,
                [FromServices] IWebHostEnvironment environment)
        {
            // Restrict experiment visualization to development
            if (!environment.IsDevelopment())
            {
                return NotFound();
            }

            // Verify authenticated employee
            Employee? employee =
                await employeeContext.GetCurrentEmployeeAsync();

            if (employee == null)
            {
                return StatusCode(403);
            }

            // Load saved experimental results
            ExperimentConfiguration =
                await experimentResultService.GetConfigurationAsync();

            VulnerableResult =
                await experimentResultService.GetVulnerableResultAsync();

            SecuredResult =
                await experimentResultService.GetSecuredResultAsync();

            // Validate availability
            if (!ExperimentConfiguration.HasValue ||
                !VulnerableResult.HasValue ||
                !SecuredResult.HasValue)
            {
                return NotFound(
                    "Forsøgsresultaterne kunne ikke indlæses.");
            }

            // Return experiment visualization
            return Partial("_ExperimentComparison", this);
        }
    }
}