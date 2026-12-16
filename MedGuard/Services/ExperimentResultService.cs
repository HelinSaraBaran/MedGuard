using System.Text.Json;

namespace MedGuard.Services
{
    public class ExperimentResultService
    {
        private readonly string resultDirectory;

        private const string RunId = "20261215-212926-508";

        public ExperimentResultService()
        {
            resultDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MedGuard",
                "ExperimentResults",
                RunId);
        }

        public async Task<JsonElement?> GetConfigurationAsync()
        {
            return await ReadJsonFileAsync(
                "ExperimentConfiguration.json");
        }

        public async Task<JsonElement?> GetVulnerableResultAsync()
        {
            return await ReadJsonFileAsync(
                "E03-Vulnerable.json");
        }

        public async Task<JsonElement?> GetSecuredResultAsync()
        {
            return await ReadJsonFileAsync(
                "E03-Secured.json");
        }

        private async Task<JsonElement?> ReadJsonFileAsync(
            string fileName)
        {
            string filePath = Path.Combine(
                resultDirectory,
                fileName);

            try
            {
                string json =
                    await File.ReadAllTextAsync(filePath);

                using JsonDocument document =
                    JsonDocument.Parse(json);

                return document.RootElement.Clone();
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}