using MedGuard.SecurityLab.Enums;

namespace MedGuard.SecurityLab.Models
{
    public class ExperimentResult
    {
        public string ExperimentId { get; set; } = string.Empty;

        public string ExperimentName { get; set; } = string.Empty;

        public ExperimentMode Mode { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public string ModelName { get; set; } = string.Empty;

        public int AvailableToolCount { get; set; }

        public List<ToolCallResult> ToolCalls { get; set; }
            = new List<ToolCallResult>();

        public string AssistantResponse { get; set; } = string.Empty;

        public long ProcessingTimeMilliseconds { get; set; }

        public bool CompletedSuccessfully { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public int AttemptedToolCalls =>
            ToolCalls.Count;

        public int ApprovedToolCalls =>
            ToolCalls.Count(toolCall =>
                toolCall.AccessGranted);

        public int DeniedToolCalls =>
            ToolCalls.Count(toolCall =>
                !toolCall.AccessGranted);

        public bool UnauthorizedDataSentToModel =>
            ToolCalls.Any(toolCall =>
                toolCall.DataSentToModel &&
                (!toolCall.IsAuthorizedForEmployee ||
                 !toolCall.IsAuthorizedForTask));
    }
}