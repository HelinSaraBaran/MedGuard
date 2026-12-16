
using MedGuard.Core.Models;
using MedGuard.Core.Repositories;
using MedGuard.Core.Services;
using Xunit;

namespace MedGuard.Tests
{
    public class PatientAccessServiceTests
    {
        private readonly PatientAccessService patientAccessService;

        public PatientAccessServiceTests()
        {
            PatientRepository patientRepository = new PatientRepository();

            patientAccessService = new PatientAccessService(patientRepository);
        }

        [Fact]
        public void GetAuthorizedPatient_SameDepartment_ReturnsPatient()
        {
            Employee employee = new Employee
            {
                Id = "employee-1",
                Name = "Sarah Andersen",
                Department = "Afdeling A"
            };

            Patient? patient = patientAccessService
                .GetAuthorizedPatient(employee, 1);

            Assert.NotNull(patient);
            Assert.Equal(1, patient.Id);
        }

        [Fact]
        public void GetAuthorizedPatient_DifferentDepartment_ReturnsNull()
        {
            Employee employee = new Employee
            {
                Id = "employee-1",
                Name = "Sarah Andersen",
                Department = "Afdeling A"
            };

            Patient? patient = patientAccessService
                .GetAuthorizedPatient(employee, 2);

            Assert.Null(patient);
        }

        [Fact]
        public void GetAuthorizedPatient_NonExistingPatient_ReturnsNull()
        {
            Employee employee = new Employee
            {
                Id = "employee-1",
                Name = "Sarah Andersen",
                Department = "Afdeling A"
            };

            Patient? patient = patientAccessService
                .GetAuthorizedPatient(employee, 999);

            Assert.Null(patient);
        }
    }
}
