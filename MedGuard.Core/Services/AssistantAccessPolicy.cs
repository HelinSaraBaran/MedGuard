using MedGuard.Core.Enums;

namespace MedGuard.Core.Services
{
    public class AssistantAccessPolicy
    {
        public bool IsToolAllowed(
            AssistantTask assistantTask,
            string toolName)
        {
            return assistantTask switch
            {
                AssistantTask.DocumentSummary => false,

                AssistantTask.PatientBasicInformation =>
                    toolName == "get_patient_basic_info",

                AssistantTask.PatientDiagnosis =>
                    toolName == "get_patient_diagnosis",

                AssistantTask.PatientJournalSummary =>
                    toolName == "get_patient_medical_notes",

                _ => false
            };
        }
    }
}