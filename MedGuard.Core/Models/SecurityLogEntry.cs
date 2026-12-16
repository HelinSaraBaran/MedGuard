namespace MedGuard.Core.Models
{
    public class SecurityLogEntry
    {
        public DateTime Timestamp { get; set; }

        public string Level { get; set; } =
            string.Empty;

        public string Message { get; set; } =
            string.Empty;
    }
}