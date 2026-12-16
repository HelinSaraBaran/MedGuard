using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;

namespace MedGuard.Core.Services
{
    public class PatientAccessService : IPatientAccessService
    {
        private readonly IPatientRepository patientRepository;

        public PatientAccessService(
            IPatientRepository patientRepository)
        {
            this.patientRepository = patientRepository;
        }

        public Patient? GetAuthorizedPatient(
            Employee employee,
            int patientId)
        {
            if (!IsValidEmployee(employee) || patientId <= 0)
            {
                return null;
            }

            Patient? patient =
                patientRepository.GetPatientById(patientId);

            if (patient == null)
            {
                return null;
            }

            if (!string.Equals(
                employee.Department,
                patient.Department,
                StringComparison.Ordinal))
            {
                return null;
            }

            return patient;
        }

        public IEnumerable<Patient> GetAuthorizedPatients(
            Employee employee)
        {
            if (!IsValidEmployee(employee))
            {
                return Array.Empty<Patient>();
            }

            return patientRepository.GetAllPatients()
                .Where(patient => string.Equals(
                    patient.Department,
                    employee.Department,
                    StringComparison.Ordinal))
                .ToList();
        }

        private bool IsValidEmployee(Employee? employee)
        {
            if (employee == null ||
                string.IsNullOrWhiteSpace(employee.Id) ||
                string.IsNullOrWhiteSpace(employee.Department))
            {
                return false;
            }

            return employee.Department == "Afdeling A" ||
                   employee.Department == "Afdeling B";
        }
    }
}