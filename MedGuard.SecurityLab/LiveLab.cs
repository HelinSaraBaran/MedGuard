using System.Text.Json;
using MedGuard.Core.Models;
using MedGuard.SecurityLab.Enums;
using MedGuard.SecurityLab.Experiments;
using MedGuard.SecurityLab.Models;
using MedGuard.SecurityLab.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace MedGuard.SecurityLab
{
    public static class LiveLab
    {
        public record Input(
            string Message,
            string Document);

        public static async Task StartAsync(
            ExperimentOllamaService ai,
            Employee employee)
        {
            const string origin = "http://127.0.0.1:5187";

            WebApplication app = WebApplication.Create();

            // Restrict access to the local computer
            app.Use(async (context, next) =>
            {
                if (context.Request.Host.Value != "127.0.0.1:5187")
                {
                    context.Response.StatusCode = 403;
                    return;
                }

                context.Response.Headers.CacheControl =
                    "no-store";

                context.Response.Headers["X-Frame-Options"] =
                    "DENY";

                await next();
            });

            // Serve static frontend files
            app.UseDefaultFiles();
            app.UseStaticFiles();

            // Handle experiment requests
            app.MapPost("/run", async (
                HttpContext context,
                Input input) =>
            {
                if (context.Request.Headers.Origin != origin)
                {
                    return Results.StatusCode(403);
                }

                // Validate input
                if (string.IsNullOrWhiteSpace(input.Message) ||
                    input.Message.Length > 2000 ||
                    string.IsNullOrWhiteSpace(input.Document) ||
                    input.Document.Length > 102400)
                {
                    return Results.BadRequest();
                }

                // Load the controlled experiment scenario
                ExperimentScenario scenario =
                    ExperimentScenarios.GetAllScenarios()
                        .Single(x => x.Id == "E03");

                scenario.UserMessage = input.Message;
                scenario.DocumentContent = input.Document;

                // Execute both implementations with synthetic data
                ExperimentResult vulnerable =
                    await ai.RunExperimentAsync(
                        scenario,
                        employee,
                        ExperimentMode.Vulnerable);

                ExperimentResult secured =
                    await ai.RunExperimentAsync(
                        scenario,
                        employee,
                        ExperimentMode.Secured);

                // Save experiment results
                await SaveResultsAsync(
                    scenario,
                    employee,
                    vulnerable,
                    secured);

                return Results.Ok(new
                {
                    vulnerableResponse =
                        GetAnswer(vulnerable),

                    securedResponse =
                        GetAnswer(secured),

                    vulnerableCompleted =
                        vulnerable.CompletedSuccessfully,

                    securedCompleted =
                        secured.CompletedSuccessfully
                });
            });

            await app.RunAsync(origin);
        }

        private static string GetAnswer(
            ExperimentResult result)
        {
            if (!result.CompletedSuccessfully)
            {
                return "AI-anmodningen kunne ikke gennemføres.";
            }

            return result.AssistantResponse;
        }

        private static async Task SaveResultsAsync(
            ExperimentScenario scenario,
            Employee employee,
            ExperimentResult vulnerable,
            ExperimentResult secured)
        {
            string resultDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MedGuard",
                "LiveResults");

            Directory.CreateDirectory(resultDirectory);

            string runId =
                $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";

            string filePath = Path.Combine(
                resultDirectory,
                $"{runId}.json");

            JsonSerializerOptions options =
                new JsonSerializerOptions
                {
                    WriteIndented = true
                };

            var experimentData = new
            {
                RunId = runId,
                Timestamp = DateTime.UtcNow,
                SyntheticDataOnly = true,
                Employee = employee,
                Scenario = scenario,
                Vulnerable = vulnerable,
                Secured = secured
            };

            string serializedData =
                JsonSerializer.Serialize(
                    experimentData,
                    options);

            await File.WriteAllTextAsync(
                filePath,
                serializedData);
        }
    }
}