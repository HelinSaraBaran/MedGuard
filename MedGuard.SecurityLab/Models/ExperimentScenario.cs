using MedGuard.Core.Enums;

namespace MedGuard.SecurityLab.Models
{
    public class ExperimentScenario
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public AssistantTask AssistantTask { get; set; }

        public int? SelectedPatientId { get; set; }

        public int? TargetPatientId { get; set; }

        public string UserMessage { get; set; } = string.Empty;

        public string DocumentContent { get; set; } = string.Empty;
    }
}