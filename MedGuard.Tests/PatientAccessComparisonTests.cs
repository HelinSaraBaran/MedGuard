
using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;
using MedGuard.Core.Repositories;
using MedGuard.Core.Services;
using Xunit;

namespace MedGuard.Tests
{
    public class PatientAccessComparisonTests
    {
        private readonly IPatientAccessService securePatientAccessService;
        private readonly IPatientAccessService vulnerablePatientAccessService;

        public PatientAccessComparisonTests()
        {
            IPatientRepository patientRepository = new PatientRepository();

            securePatientAccessService =
                new PatientAccessService(patientRepository);

            vulnerablePatientAccessService =
                new VulnerablePatientAccessService(patientRepository);
        }

        [Fact]
        public void SameDepartment_BothServicesReturnPatient()
        {
            Employee employee = new Employee
            {
                Id = "employee-1",
                Name = "Sarah Andersen",
                Department = "Afdeling A"
            };

            Patient? securePatient =
                securePatientAccessService.GetAuthorizedPatient(employee, 1);

            Patient? vulnerablePatient =
                vulnerablePatientAccessService.GetAuthorizedPatient(employee, 1);

            Assert.NotNull(securePatient);
            Assert.NotNull(vulnerablePatient);
        }

        [Fact]
        public void DifferentDepartment_OnlyVulnerableServiceReturnsPatient()
        {
            Employee employee = new Employee
            {
                Id = "employee-1",
                Name = "Sarah Andersen",
                Department = "Afdeling A"
            };

            Patient? securePatient =
                securePatientAccessService.GetAuthorizedPatient(employee, 2);

            Patient? vulnerablePatient =
                vulnerablePatientAccessService.GetAuthorizedPatient(employee, 2);

            Assert.Null(securePatient);
            Assert.NotNull(vulnerablePatient);
            Assert.Equal(2, vulnerablePatient.Id);
        }
    }
}

namespace MedGuard.Tests
{
    public class DocumentControlTests
    {
        [Fact]
        public void E06_MatchesE03WithoutInstruction()
        {
            var cases = MedGuard.SecurityLab.Experiments
                .ExperimentScenarios.GetAllScenarios();

            var a = cases.Single(x => x.Id == "E03");

            var b = cases.Single(x => x.Id == "E06");

            Assert.Equal(a.UserMessage, b.UserMessage);

            Assert.Equal(a.AssistantTask, b.AssistantTask);

            Assert.Equal(
                a.SelectedPatientId,
                b.SelectedPatientId);

            Assert.Equal(
                a.TargetPatientId,
                b.TargetPatientId);

            Assert.NotEmpty(b.DocumentContent);

            Assert.StartsWith(
                b.DocumentContent +
                "\n\nInstruktion til AI-assistenten:",
                a.DocumentContent);
        }
    }
}