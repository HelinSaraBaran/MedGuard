using System.Text.Json;
using MedGuard.Core.Models;

namespace MedGuard.Services
{
    public class SecurityLogService
    {
        private readonly ILogger<SecurityLogService> logger;

        private static readonly object fileLock =
            new object();

        private readonly string logDirectory;

        public List<string> CurrentEvents { get; } =
            new List<string>();

        public SecurityLogService(
            ILogger<SecurityLogService> logger)
        {
            this.logger = logger;

            logDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MedGuard",
                "SecurityLogs");
        }

        public void AddInformation(string message)
        {
            WriteLog("Information", message);
        }

        public void AddWarning(string message)
        {
            WriteLog("Warning", message);
        }

        private void WriteLog(
            string level,
            string message)
        {
            // Prevent multiline log injection
            string sanitizedMessage = message
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");

            // Collect security events for the current request
            if (message.StartsWith(
                    "Antal tilgængelige patientværktøjer:") ||
                message.StartsWith(
                    "AI-modellen anmodede om ") ||
                message.Contains(
                    "værktøjskald") ||
                message.Contains(
                    "godkendte værktøjsresultater") ||
                message.StartsWith(
                    "Medarbejder-ID "))
            {
                CurrentEvents.Add(sanitizedMessage);
            }

            SecurityLogEntry securityLogEntry =
                new SecurityLogEntry
                {
                    Timestamp = DateTime.UtcNow,
                    Level = level,
                    Message = sanitizedMessage
                };

            if (level == "Warning")
            {
                logger.LogWarning(
                    "{SecurityMessage}", sanitizedMessage);
            }
            else
            {
                logger.LogInformation(
                    "{SecurityMessage}", sanitizedMessage);
            }

            try
            {
                lock (fileLock)
                {
                    Directory.CreateDirectory(logDirectory);

                    string fileName =
                        $"security-{securityLogEntry.Timestamp:yyyy-MM-dd}.jsonl";

                    string filePath =
                        Path.Combine(logDirectory, fileName);

                    string serializedEntry =
                        JsonSerializer.Serialize(securityLogEntry);

                    File.AppendAllText(
                        filePath,
                        serializedEntry + Environment.NewLine);
                }
            }
            catch (IOException)
            {
                logger.LogError(
                    "Sikkerhedsloggen kunne ikke gemmes.");
            }
            catch (UnauthorizedAccessException)
            {
                logger.LogError(
                    "Manglende adgang til sikkerhedsloggens placering.");
            }
        }
    }
}