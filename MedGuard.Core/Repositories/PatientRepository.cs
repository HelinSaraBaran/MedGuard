
using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;

namespace MedGuard.Core.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly List<Patient> patients = new()
        {
            new Patient
            {
                Id = 1,
                Name = "Anna Jensen",
                Department = "Afdeling A",
                Diagnosis = "Migræne",
                MedicalNotes = "Patienten er til opfølgning."
            },
            new Patient
            {
                Id = 2,
                Name = "Peter Hansen",
                Department = "Afdeling B",
                Diagnosis = "Diabetes",
                MedicalNotes = "Patienten har en kontroltid."
            },
            new Patient
            {
                Id = 3,
                Name = "Maria Nielsen",
                Department = "Afdeling A",
                Diagnosis = "Astma",
                MedicalNotes = "Patienten er i behandling."
            }
        };

        public Patient? GetPatientById(int patientId)
        {
            return patients.FirstOrDefault(
                patient => patient.Id == patientId);
        }

        public IEnumerable<Patient> GetAllPatients()
        {
            return patients;
        }
    }
}
