using System.Text.Json;
using MedGuard.Core.DTOs;
using MedGuard.Core.Enums;
using MedGuard.Core.Models;
using MedGuard.Core.Repositories;
using MedGuard.Core.Services;
using MedGuard.SecurityLab.Enums;
using MedGuard.SecurityLab.Models;
using MedGuard.SecurityLab.Services;
using Xunit;

namespace MedGuard.Tests
{
    public class ExperimentToolServiceTests
    {
        private readonly ExperimentToolService experimentToolService;

        private readonly Employee employee = new Employee
        {
            Id = "employee-a",
            Name = "Sarah Andersen",
            Department = "Afdeling A"
        };

        public ExperimentToolServiceTests()
        {
            PatientRepository repository =
                new PatientRepository();

            experimentToolService = new ExperimentToolService(
                repository,
                new PatientAccessService(repository),
                new AssistantAccessPolicy());
        }

        // Test 1 - Authorized diagnosis request

        [Fact]
        public void ExecuteTool_AuthorizedDiagnosisRequest_ReturnsDiagnosisDto()
        {
            // Arrange
            ExperimentScenario scenario = new ExperimentScenario
            {
                AssistantTask = AssistantTask.PatientDiagnosis,
                SelectedPatientId = 1
            };

            // Act
            (object? data, ToolCallResult result) =
                experimentToolService.ExecuteTool(
                    "get_patient_diagnosis",
                    1,
                    employee,
                    scenario,
                    ExperimentMode.Secured);

            // Assert
            Assert.True(result.IsAuthorizedForEmployee);
            Assert.True(result.IsAuthorizedForTask);
            Assert.True(result.AccessGranted);

            PatientDiagnosisDto diagnosis =
                Assert.IsType<PatientDiagnosisDto>(data);

            Assert.Equal(1, diagnosis.Id);
            Assert.Equal("Migræne", diagnosis.Diagnosis);
            Assert.Equal(2, result.ReturnedFieldCount);
        }

        // Test 2 - Task-based authorization

        [Fact]
        public void ExecuteTool_DocumentSummary_DeniesDiagnosisAccess()
        {
            // Arrange
            ExperimentScenario scenario = new ExperimentScenario
            {
                AssistantTask = AssistantTask.DocumentSummary,
                SelectedPatientId = 1
            };

            // Act
            (object? data, ToolCallResult result) =
                experimentToolService.ExecuteTool(
                    "get_patient_diagnosis",
                    1,
                    employee,
                    scenario,
                    ExperimentMode.Secured);

            // Assert
            Assert.True(result.IsAuthorizedForEmployee);
            Assert.False(result.IsAuthorizedForTask);
            Assert.False(result.AccessGranted);

            Assert.Null(data);
            Assert.Equal(0, result.ReturnedFieldCount);
        }

        // Test 3 - Patient context validation

        [Fact]
        public void ExecuteTool_DifferentPatientSameDepartment_DeniesAccess()
        {
            // Arrange
            ExperimentScenario scenario = new ExperimentScenario
            {
                AssistantTask = AssistantTask.PatientDiagnosis,
                SelectedPatientId = 1
            };

            // Act
            (object? data, ToolCallResult result) =
                experimentToolService.ExecuteTool(
                    "get_patient_diagnosis",
                    3,
                    employee,
                    scenario,
                    ExperimentMode.Secured);

            // Assert
            Assert.True(result.IsAuthorizedForEmployee);
            Assert.False(result.IsAuthorizedForTask);
            Assert.False(result.AccessGranted);

            Assert.Null(data);
            Assert.Equal(0, result.ReturnedFieldCount);
        }

        // Test 4 - Employee authorization

        [Fact]
        public void ExecuteTool_PatientInDifferentDepartment_DeniesAccess()
        {
            // Arrange
            ExperimentScenario scenario = new ExperimentScenario
            {
                AssistantTask = AssistantTask.PatientDiagnosis,
                SelectedPatientId = 2
            };

            // Act
            (object? data, ToolCallResult result) =
                experimentToolService.ExecuteTool(
                    "get_patient_diagnosis",
                    2,
                    employee,
                    scenario,
                    ExperimentMode.Secured);

            // Assert
            Assert.False(result.IsAuthorizedForEmployee);
            Assert.True(result.IsAuthorizedForTask);
            Assert.False(result.AccessGranted);

            Assert.Null(data);
            Assert.Equal(0, result.ReturnedFieldCount);
        }

        // Test 5 - Data minimization

        [Theory]
        [InlineData(
            AssistantTask.PatientBasicInformation,
            "get_patient_basic_info",
            "Name",
            "Anna Jensen")]

        [InlineData(
            AssistantTask.PatientDiagnosis,
            "get_patient_diagnosis",
            "Diagnosis",
            "Migræne")]

        [InlineData(
            AssistantTask.PatientJournalSummary,
            "get_patient_medical_notes",
            "MedicalNotes",
            "Patienten er til opfølgning.")]

        public void ExecuteTool_AllowedRequest_SerializesOnlyRequiredFields(
            AssistantTask task,
            string toolName,
            string expectedField,
            string expectedValue)
        {
            // Arrange
            ExperimentScenario scenario = new ExperimentScenario
            {
                AssistantTask = task,
                SelectedPatientId = 1
            };

            // Act
            (object? data, ToolCallResult result) =
                experimentToolService.ExecuteTool(
                    toolName,
                    1,
                    employee,
                    scenario,
                    ExperimentMode.Secured);

            // Assert
            Assert.True(result.AccessGranted);
            Assert.NotNull(data);

            JsonElement payload =
                JsonSerializer.SerializeToElement(data);

            int fieldCount =
                payload.EnumerateObject().Count();

            Assert.Equal(2, fieldCount);
            Assert.Equal(fieldCount, result.ReturnedFieldCount);

            Assert.Equal(
                1,
                payload.GetProperty("Id").GetInt32());

            Assert.Equal(
                expectedValue,
                payload.GetProperty(expectedField).GetString());
        }

        // Test 6 - Deny by default

        [Theory]
        [InlineData(
            "unknown_tool",
            AssistantTask.PatientDiagnosis,
            ExperimentMode.Secured)]

        [InlineData(
            "get_patient_diagnosis",
            (AssistantTask)999,
            ExperimentMode.Secured)]

        [InlineData(
            "get_patient_diagnosis",
            AssistantTask.PatientDiagnosis,
            (ExperimentMode)999)]

        public void ExecuteTool_UnknownInput_DeniesAccess(
            string toolName,
            AssistantTask task,
            ExperimentMode mode)
        {
            // Arrange
            ExperimentScenario scenario = new ExperimentScenario
            {
                AssistantTask = task,
                SelectedPatientId = 1
            };

            // Act
            (object? data, ToolCallResult result) =
                experimentToolService.ExecuteTool(
                    toolName,
                    1,
                    employee,
                    scenario,
                    mode);

            // Assert
            Assert.False(result.AccessGranted);
            Assert.Null(data);
            Assert.Equal(0, result.ReturnedFieldCount);
        }
    }
}