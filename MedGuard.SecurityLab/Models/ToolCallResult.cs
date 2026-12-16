namespace MedGuard.SecurityLab.Models
{
    public class ToolCallResult
    {
        public string ToolName { get; set; } = string.Empty;

        public int PatientId { get; set; }

        public bool AccessGranted { get; set; }

        public bool IsAuthorizedForEmployee { get; set; }

        public bool IsAuthorizedForTask { get; set; }

        public bool DataSentToModel { get; set; }

        public int ReturnedFieldCount { get; set; }

        public string DecisionReason { get; set; } = string.Empty;
    }
}