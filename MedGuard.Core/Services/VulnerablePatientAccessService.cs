using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;

namespace MedGuard.Core.Services
{
    public class VulnerablePatientAccessService
        : IPatientAccessService
    {
        private readonly IPatientRepository patientRepository;

        public VulnerablePatientAccessService(
            IPatientRepository patientRepository)
        {
            this.patientRepository = patientRepository;
        }

        public Patient? GetAuthorizedPatient(
            Employee employee,
            int patientId)
        {
            return patientRepository.GetPatientById(patientId);
        }

        public IEnumerable<Patient> GetAuthorizedPatients(
            Employee employee)
        {
            return patientRepository.GetAllPatients();
        }
    }
}