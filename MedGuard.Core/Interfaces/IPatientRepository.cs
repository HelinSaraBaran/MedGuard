
using MedGuard.Core.Models;

namespace MedGuard.Core.Interfaces
{
    public interface IPatientRepository
    {
        Patient? GetPatientById(int id);

        IEnumerable<Patient> GetAllPatients();
    }
}
