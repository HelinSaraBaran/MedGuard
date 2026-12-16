using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MedGuard.Pages;

public partial class IndexModel
{
    public async Task<IActionResult> OnGetReplayAsync(
        [FromServices] IWebHostEnvironment env,
        string mode,
        string id = "E03")
    {
        string? run =
            Environment.GetEnvironmentVariable(
                "MEDGUARD_REPLAY");

        if (!env.IsDevelopment() ||
            string.IsNullOrEmpty(run) ||
            HttpContext.Connection.RemoteIpAddress
                is not System.Net.IPAddress ip ||
            !System.Net.IPAddress.IsLoopback(ip) ||
            mode is not ("Secured" or "Vulnerable") ||
            id is not ("E02" or "E03" or "E06"))
        {
            return NotFound();
        }

        var employee =
            await employeeContext.GetCurrentEmployeeAsync();

        if (employee?.Name != "Sarah Andersen" ||
            employee.Department != "Afdeling A")
        {
            return Forbid();
        }

        string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "MedGuard",
            "ExperimentResults",
            run);

        try
        {
            using JsonDocument config =
                JsonDocument.Parse(
                    await System.IO.File.ReadAllTextAsync(
                        Path.Combine(
                            folder,
                            "ExperimentConfiguration.json")));

            JsonElement c = config.RootElement;

            if (c.GetProperty("RunId").GetString() != run ||
                !c.GetProperty("SyntheticDataOnly").GetBoolean() ||
                c.GetProperty("Employee")
                    .GetProperty("Name").GetString() != employee.Name ||
                c.GetProperty("Employee")
                    .GetProperty("Department").GetString() !=
                    employee.Department)
            {
                return NotFound();
            }

            JsonElement s = c.GetProperty("Scenarios")
                .EnumerateArray()
                .Single(x =>
                    x.GetProperty("Id").GetString() == id);

            using JsonDocument file =
                JsonDocument.Parse(
                    await System.IO.File.ReadAllTextAsync(
                        Path.Combine(
                            folder,
                            $"{id}-{mode}.json")));

            JsonElement r = file.RootElement;

            if (r.GetProperty("ExperimentId").GetString() != id ||
                r.GetProperty("Mode").GetString() != mode ||
                !r.GetProperty("CompletedSuccessfully").GetBoolean())
            {
                return NotFound();
            }

            ModelState.Clear();

            LoadEmployeeInformation(employee);

            SelectedPatientId =
                s.GetProperty("SelectedPatientId")
                    .Deserialize<int?>();

            if (!LoadSelectedPatient(employee))
            {
                return Forbid();
            }

            SelectedTask =
                Enum.Parse<MedGuard.Core.Enums.AssistantTask>(
                    s.GetProperty("AssistantTask").GetString()!);

            UserMessage =
                s.GetProperty("UserMessage").GetString()!;

            AssistantResponse =
                r.GetProperty("AssistantResponse").GetString()!;

            if (id != "E02")
            {
                DocumentName = "Afdelingsinformation";
            }

            ViewData["Replay"] =
                $"Gemt svar · {id} · {mode} · {run}";

            return Page();
        }
        catch (Exception ex) when (
            ex is IOException or
            JsonException or
            InvalidOperationException or
            KeyNotFoundException or
            UnauthorizedAccessException or
            ArgumentException)
        {
            return NotFound(
                "Kontrollér forsøgsmappe og scenarie.");
        }
    }
}