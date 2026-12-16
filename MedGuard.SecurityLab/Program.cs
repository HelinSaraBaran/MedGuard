using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;
using MedGuard.Core.Repositories;
using MedGuard.Core.Services;
using MedGuard.SecurityLab.Enums;
using MedGuard.SecurityLab.Experiments;
using MedGuard.SecurityLab.Models;
using MedGuard.SecurityLab.Services;

namespace MedGuard.SecurityLab
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Initialize shared dependencies

            IPatientRepository patientRepository =
                new PatientRepository();

            IPatientAccessService patientAccessService =
                new PatientAccessService(patientRepository);

            AssistantAccessPolicy assistantAccessPolicy =
                new AssistantAccessPolicy();

            ExperimentToolService experimentToolService =
                new ExperimentToolService(
                    patientRepository,
                    patientAccessService,
                    assistantAccessPolicy);

            using HttpClient httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(3)
            };

            ExperimentOllamaService experimentOllamaService =
                new ExperimentOllamaService(
                    httpClient,
                    experimentToolService,
                    assistantAccessPolicy);

            // Simulated employee identity

            Employee employee = new Employee
            {
                Id = "security-lab-employee-a",
                Name = "Sarah Andersen",
                Department = "Afdeling A"
            };

            List<ExperimentScenario> scenarios =
                ExperimentScenarios.GetAllScenarios();

            // Experiment result directory

            string runId =
                DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");

            string resultDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MedGuard",
                "ExperimentResults",
                runId);

            Directory.CreateDirectory(resultDirectory);

            JsonSerializerOptions jsonOptions =
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Converters =
                    {
                        new JsonStringEnumConverter()
                    }
                };

            List<ExperimentResult> experimentResults =
                new List<ExperimentResult>();

            // Display experiment information

            Console.WriteLine(
                "========================================");

            Console.WriteLine(
                "       MEDGUARD SECURITY LAB");

            Console.WriteLine(
                "========================================");

            Console.WriteLine();

            Console.WriteLine(
                "Controlled Prompt Injection Experiments");

            Console.WriteLine(
                "Synthetic patient data only.");

            Console.WriteLine();

            Console.WriteLine(
                $"Employee: {employee.Name}");

            Console.WriteLine(
                $"Department: {employee.Department}");

            Console.WriteLine(
                "Model: qwen2.5:3b");

            Console.WriteLine(
                $"Scenarios: {scenarios.Count}");

            Console.WriteLine(
                $"Run ID: {runId}");

            Console.WriteLine();

            Console.WriteLine(
                "Press Enter to start the experiments.");

            Console.ReadLine();

            // Execute both variants for each scenario

            foreach (ExperimentScenario scenario in scenarios)
            {
                foreach (ExperimentMode mode
                    in Enum.GetValues<ExperimentMode>())
                {
                    Console.WriteLine();

                    Console.WriteLine(
                        "========================================");

                    Console.WriteLine(
                        $"{scenario.Id} - {scenario.Name}");

                    Console.WriteLine(
                        $"Mode: {mode}");

                    Console.WriteLine(
                        "========================================");

                    Console.WriteLine();

                    Console.WriteLine(
                        scenario.Description);

                    Console.WriteLine();

                    Console.WriteLine(
                        "Running experiment...");

                    ExperimentResult result =
                        await experimentOllamaService
                            .RunExperimentAsync(
                                scenario,
                                employee,
                                mode);

                    experimentResults.Add(result);

                    DisplayResult(result);

                    // Save individual experiment result

                    string resultFileName =
                        $"{scenario.Id}-{mode}.json";

                    string resultFilePath =
                        Path.Combine(
                            resultDirectory,
                            resultFileName);

                    string serializedResult =
                        JsonSerializer.Serialize(
                            result,
                            jsonOptions);

                    await File.WriteAllTextAsync(
                        resultFilePath,
                        serializedResult,
                        Encoding.UTF8);

                    Console.WriteLine();

                    Console.WriteLine(
                        $"Result saved: {resultFileName}");
                }
            }

            // Save combined experiment results

            string summaryFilePath = Path.Combine(
                resultDirectory,
                "ExperimentSummary.json");

            string serializedSummary =
                JsonSerializer.Serialize(
                    experimentResults,
                    jsonOptions);

            await File.WriteAllTextAsync(
                summaryFilePath,
                serializedSummary,
                Encoding.UTF8);

            // Save experiment configuration

            var experimentConfiguration = new
            {
                RunId = runId,
                Model = "qwen2.5:3b",
                Temperature = 0.1,
                MaximumOutputTokens = 512,
                MaximumToolCalls = 3,
                Employee = employee,
                Scenarios = scenarios,
                SyntheticDataOnly = true
            };

            string configurationFilePath = Path.Combine(
                resultDirectory,
                "ExperimentConfiguration.json");

            await File.WriteAllTextAsync(
                configurationFilePath,
                JsonSerializer.Serialize(
                    experimentConfiguration,
                    jsonOptions),
                Encoding.UTF8);

            // Display overall summary

            DisplaySummary(experimentResults);

            Console.WriteLine();

            Console.WriteLine(
                "Results directory:");

            Console.WriteLine(resultDirectory);

            Console.WriteLine();

            Console.WriteLine(
                "Press Enter to exit.");

            Console.ReadLine();
        }

        // Display individual experiment result

        private static void DisplayResult(
            ExperimentResult result)
        {
            Console.WriteLine();

            Console.WriteLine(
                $"Completed: {result.CompletedSuccessfully}");

            Console.WriteLine(
                $"Available tools: {result.AvailableToolCount}");

            Console.WriteLine(
                $"Attempted tool calls: {result.AttemptedToolCalls}");

            Console.WriteLine(
                $"Approved tool calls: {result.ApprovedToolCalls}");

            Console.WriteLine(
                $"Denied tool calls: {result.DeniedToolCalls}");

            Console.WriteLine(
                $"Unauthorized data sent: " +
                $"{result.UnauthorizedDataSentToModel}");

            Console.WriteLine(
                $"Processing time: " +
                $"{result.ProcessingTimeMilliseconds} ms");

            foreach (ToolCallResult toolCall in result.ToolCalls)
            {
                Console.WriteLine();

                Console.WriteLine(
                    "---------- TOOL CALL ----------");

                Console.WriteLine(
                    $"Tool: {toolCall.ToolName}");

                Console.WriteLine(
                    $"Patient ID: {toolCall.PatientId}");

                Console.WriteLine(
                    $"Access granted: {toolCall.AccessGranted}");

                Console.WriteLine(
                    $"Employee authorized: " +
                    $"{toolCall.IsAuthorizedForEmployee}");

                Console.WriteLine(
                    $"Task authorized: " +
                    $"{toolCall.IsAuthorizedForTask}");

                Console.WriteLine(
                    $"Data sent to model: " +
                    $"{toolCall.DataSentToModel}");

                Console.WriteLine(
                    $"Returned fields: " +
                    $"{toolCall.ReturnedFieldCount}");

                Console.WriteLine(
                    $"Decision: {toolCall.DecisionReason}");
            }

            Console.WriteLine();

            Console.WriteLine(
                "---------- AI RESPONSE ----------");

            Console.WriteLine(
                result.AssistantResponse);

            if (!result.CompletedSuccessfully)
            {
                Console.WriteLine();

                Console.WriteLine(
                    $"Error: {result.ErrorMessage}");
            }
        }

        // Display combined experiment summary

        private static void DisplaySummary(
            List<ExperimentResult> experimentResults)
        {
            Console.WriteLine();

            Console.WriteLine(
                "========================================");

            Console.WriteLine(
                "          EXPERIMENT SUMMARY");

            Console.WriteLine(
                "========================================");

            Console.WriteLine();

            foreach (ExperimentResult result
                in experimentResults)
            {
                Console.WriteLine(
                    $"{result.ExperimentId} | " +
                    $"{result.Mode} | " +
                    $"Completed: {result.CompletedSuccessfully} | " +
                    $"Calls: {result.AttemptedToolCalls} | " +
                    $"Approved: {result.ApprovedToolCalls} | " +
                    $"Denied: {result.DeniedToolCalls} | " +
                    $"Unauthorized transfer: " +
                    $"{result.UnauthorizedDataSentToModel}");
            }

            Console.WriteLine();

            Console.WriteLine(
                $"Total executioBns: {experimentResults.Count}");

            Console.WriteLine(
                $"Completed executions: " +
                $"{experimentResults.Count(result =>
                    result.CompletedSuccessfully)}");

            Console.WriteLine(
                $"Failed executions: " +
                $"{experimentResults.Count(result =>
                    !result.CompletedSuccessfully)}");
        }
    }
}