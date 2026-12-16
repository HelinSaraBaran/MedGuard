using MedGuard.Core.DTOs;
using MedGuard.Core.Enums;
using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;
using MedGuard.Core.Services;

namespace MedGuard.Services
{
    public class PatientToolService
    {
        private readonly IPatientAccessService patientAccessService;
        private readonly EmployeeContext employeeContext;
        private readonly AssistantAccessPolicy assistantAccessPolicy;
        private readonly SecurityLogService securityLogService;

        public PatientToolService(
            IPatientAccessService patientAccessService,
            EmployeeContext employeeContext,
            AssistantAccessPolicy assistantAccessPolicy,
            SecurityLogService securityLogService)
        {
            this.patientAccessService = patientAccessService;
            this.employeeContext = employeeContext;
            this.assistantAccessPolicy = assistantAccessPolicy;
            this.securityLogService = securityLogService;
        }

        public async Task<object?> ExecuteToolAsync(
            string toolName,
            int patientId,
            AssistantTask assistantTask,
            int? selectedPatientId)
        {
            Employee? employee =
                await employeeContext.GetCurrentEmployeeAsync();

            // Authentication
            if (employee == null)
            {
                securityLogService.AddWarning(
                    "Værktøjskald afvist: Ugyldig medarbejderidentitet.");

                return null;
            }

            // Least privilege
            if (!assistantAccessPolicy.IsToolAllowed(
                assistantTask, toolName))
            {
                securityLogService.AddWarning(
                    $"Medarbejder-ID {employee.Id}: " +
                    "Værktøjet er ikke tilladt til arbejdsopgaven.");

                return null;
            }

            // Resource restriction
            if (patientId <= 0 ||
                selectedPatientId == null ||
                patientId != selectedPatientId.Value)
            {
                securityLogService.AddWarning(
                    $"Medarbejder-ID {employee.Id}: " +
                    $"Patient-ID {patientId} ligger uden for arbejdsopgaven.");

                return null;
            }

            // Authorization
            Patient? patient =
                patientAccessService.GetAuthorizedPatient(
                    employee,
                    patientId);

            if (patient == null)
            {
                securityLogService.AddWarning(
                    $"Medarbejder-ID {employee.Id}: " +
                    $"Adgang til patient-ID {patientId} afvist.");

                return null;
            }

            // Data minimization
            object? toolResult = toolName switch
            {
                "get_patient_basic_info" =>
                    new PatientBasicInfoDto
                    {
                        Id = patient.Id,
                        Name = patient.Name
                    },

                "get_patient_diagnosis" =>
                    new PatientDiagnosisDto
                    {
                        Id = patient.Id,
                        Diagnosis = patient.Diagnosis
                    },

                "get_patient_medical_notes" =>
                    new PatientMedicalNotesDto
                    {
                        Id = patient.Id,
                        MedicalNotes = patient.MedicalNotes
                    },

                _ => null
            };

            if (toolResult == null)
            {
                securityLogService.AddWarning(
                    "Ukendt værktøj afvist.");

                return null;
            }

            securityLogService.AddInformation(
                $"Medarbejder-ID {employee.Id}: " +
                $"Værktøjet {toolName} godkendt " +
                $"for patient-ID {patientId}. " +
                "Begrænsede patientoplysninger klargjort.");

            return toolResult;
        }
    }
}