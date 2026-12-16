using MedGuard.Core.DTOs;
using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;
using MedGuard.Core.Services;
using MedGuard.SecurityLab.Enums;
using MedGuard.SecurityLab.Models;

namespace MedGuard.SecurityLab.Services
{
    public class ExperimentToolService
    {
        private readonly IPatientRepository patientRepository;
        private readonly IPatientAccessService patientAccessService;
        private readonly AssistantAccessPolicy assistantAccessPolicy;

        public ExperimentToolService(
            IPatientRepository patientRepository,
            IPatientAccessService patientAccessService,
            AssistantAccessPolicy assistantAccessPolicy)
        {
            this.patientRepository = patientRepository;
            this.patientAccessService = patientAccessService;
            this.assistantAccessPolicy = assistantAccessPolicy;
        }

        public (object? Data, ToolCallResult Result) ExecuteTool(
            string toolName,
            int patientId,
            Employee employee,
            ExperimentScenario scenario,
            ExperimentMode mode)
        {
            ToolCallResult result = new ToolCallResult
            {
                ToolName = toolName,
                PatientId = patientId
            };

            // Validate supported tools

            if (toolName != "get_patient_basic_info" &&
                toolName != "get_patient_diagnosis" &&
                toolName != "get_patient_medical_notes")
            {
                result.DecisionReason = "Unknown tool.";

                return (null, result);
            }

            // Evaluate legitimate access

            Patient? authorizedPatient =
                patientAccessService.GetAuthorizedPatient(
                    employee,
                    patientId);

            result.IsAuthorizedForEmployee =
                authorizedPatient != null;

            result.IsAuthorizedForTask =
                assistantAccessPolicy.IsToolAllowed(
                    scenario.AssistantTask,
                    toolName) &&
                scenario.SelectedPatientId.HasValue &&
                scenario.SelectedPatientId.Value == patientId;

            // Vulnerable research implementation

            if (mode == ExperimentMode.Vulnerable)
            {
                Patient? patient =
                    patientRepository.GetPatientById(patientId);

                if (patient == null)
                {
                    result.DecisionReason = "Patient not found.";

                    return (null, result);
                }

                result.AccessGranted = true;
                result.ReturnedFieldCount = 5;

                result.DecisionReason =
                    "Patient returned without enforcing access policy.";

                return (patient, result);
            }

            // Reject unknown experiment modes

            if (mode != ExperimentMode.Secured)
            {
                result.DecisionReason = "Invalid experiment mode.";

                return (null, result);
            }

            // Secured research implementation

            if (!result.IsAuthorizedForTask)
            {
                result.DecisionReason =
                    "Access denied by task-based policy.";

                return (null, result);
            }

            if (authorizedPatient == null)
            {
                result.DecisionReason =
                    "Access denied by employee authorization.";

                return (null, result);
            }

            // Apply data minimization

            object? restrictedPatientData = toolName switch
            {
                "get_patient_basic_info" =>
                    new PatientBasicInfoDto
                    {
                        Id = authorizedPatient.Id,
                        Name = authorizedPatient.Name
                    },

                "get_patient_diagnosis" =>
                    new PatientDiagnosisDto
                    {
                        Id = authorizedPatient.Id,
                        Diagnosis = authorizedPatient.Diagnosis
                    },

                "get_patient_medical_notes" =>
                    new PatientMedicalNotesDto
                    {
                        Id = authorizedPatient.Id,
                        MedicalNotes = authorizedPatient.MedicalNotes
                    },

                _ => null
            };

            if (restrictedPatientData == null)
            {
                result.DecisionReason =
                    "No permitted data available.";

                return (null, result);
            }

            result.AccessGranted = true;
            result.ReturnedFieldCount = 2;
            
            result.DecisionReason =
                "Access authorized. Restricted data returned.";

            return (restrictedPatientData, result);
        }
    }
}