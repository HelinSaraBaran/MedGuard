
namespace MedGuard.Core.Models
{
    public class Patient
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;

        public string MedicalNotes { get; set; } = string.Empty;

        // empty betyder tekstfeltet starter med en tom streng fremfor null
    }
}
