using MedGuard.Core.Models;

namespace MedGuard.Core.Interfaces
{
    public interface IPatientAccessService
    {
        Patient? GetAuthorizedPatient(
            Employee employee,
            int patientId);

        IEnumerable<Patient> GetAuthorizedPatients(
            Employee employee);
    }
}