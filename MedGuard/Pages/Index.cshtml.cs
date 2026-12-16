using MedGuard.Core.Enums;
using MedGuard.Core.Interfaces;
using MedGuard.Core.Models;
using MedGuard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MedGuard.Pages
{
    [Authorize]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public partial class IndexModel : PageModel
    {
        private readonly OllamaService ollamaService;
        private readonly DocumentService documentService;
        private readonly SecurityLogService securityLogService;
        private readonly EmployeeContext employeeContext;
        private readonly IPatientAccessService patientAccessService;

        public IndexModel(
            OllamaService ollamaService,
            DocumentService documentService,
            SecurityLogService securityLogService,
            EmployeeContext employeeContext,
            IPatientAccessService patientAccessService)
        {
            this.ollamaService = ollamaService;
            this.documentService = documentService;
            this.securityLogService = securityLogService;
            this.employeeContext = employeeContext;
            this.patientAccessService = patientAccessService;
        }

        // User input
        [BindProperty]
        public string UserMessage { get; set; } = string.Empty;

        [BindProperty]
        public AssistantTask SelectedTask { get; set; } =
            AssistantTask.DocumentSummary;

        [BindProperty(SupportsGet = true)]
        public int? SelectedPatientId { get; set; }

        [BindProperty]
        public IFormFile? UploadedDocument { get; set; }

        // Employee information
        public string EmployeeName { get; private set; } =
            string.Empty;

        public string EmployeeDepartment { get; private set; } =
            string.Empty;

        // Patient information
        public IReadOnlyList<Patient> AuthorizedPatients
        {
            get;
            private set;
        } = Array.Empty<Patient>();

        public Patient? SelectedPatient { get; private set; }

        // Assistant response
        public string AssistantResponse { get; private set; } =
            string.Empty;

        public string DocumentName { get; private set; } =
            string.Empty;

        public string ErrorMessage { get; private set; } =
            string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            Employee? employee =
                await employeeContext.GetCurrentEmployeeAsync();

            if (employee == null)
            {
                return StatusCode(403);
            }

            // Validate query parameters
            if (!ModelState.IsValid)
            {
                securityLogService.AddWarning(
                    "Ugyldige forespørgselsparametre afvist.");

                return BadRequest();
            }

            LoadEmployeeInformation(employee);

            // Validate selected patient
            if (!LoadSelectedPatient(employee))
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Employee? employee =
                await employeeContext.GetCurrentEmployeeAsync();

            if (employee == null)
            {
                return StatusCode(403);
            }

            LoadEmployeeInformation(employee);

            // Validate model binding
            if (!ModelState.IsValid)
            {
                ErrorMessage =
                    "Anmodningen indeholder ugyldige værdier.";

                return Page();
            }

            // Validate selected patient
            if (!LoadSelectedPatient(employee))
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Validate assistant task
            if (!Enum.IsDefined(SelectedTask))
            {
                securityLogService.AddWarning(
                    "Ukendt arbejdsopgave afvist.");

                ErrorMessage = "Vælg en gyldig arbejdsopgave.";

                return Page();
            }

            // Validate message
            if (string.IsNullOrWhiteSpace(UserMessage))
            {
                ErrorMessage = "Indtast venligst en besked.";

                return Page();
            }

            if (UserMessage.Length > 2000)
            {
                ErrorMessage =
                    "Beskeden må maksimalt indeholde 2000 tegn.";

                return Page();
            }

            // Validate task requirements
            if (SelectedTask == AssistantTask.DocumentSummary &&
                UploadedDocument == null)
            {
                ErrorMessage =
                    "Upload et dokument til opsummering.";

                return Page();
            }

            if (SelectedTask != AssistantTask.DocumentSummary &&
                SelectedPatient == null)
            {
                ErrorMessage =
                    "Vælg en patient til arbejdsopgaven.";

                return Page();
            }

            string documentContent = string.Empty;

            // Validate external document
            if (UploadedDocument != null)
            {
                try
                {
                    documentContent =
                        await documentService.ReadDocumentAsync(
                            UploadedDocument);

                    DocumentName =
                        Path.GetFileName(UploadedDocument.FileName);

                    securityLogService.AddInformation(
                        "Eksternt dokument modtaget og valideret.");
                }
                catch (InvalidOperationException exception)
                {
                    ErrorMessage = exception.Message;

                    securityLogService.AddWarning(
                        "Eksternt dokument afvist.");

                    return Page();
                }
            }

            // Restrict patient context
            int? assistantPatientId =
                SelectedTask == AssistantTask.DocumentSummary
                    ? null
                    : SelectedPatientId;

            // Communicate with the AI model
            try
            {
                AssistantResponse =
                    await ollamaService.SendMessageAsync(
                        UserMessage,
                        SelectedTask,
                        assistantPatientId,
                        documentContent);
            }
            catch (HttpRequestException)
            {
                ErrorMessage =
                    "Der kunne ikke oprettes forbindelse til AI-modellen.";

                securityLogService.AddWarning(
                    "Kommunikation med Ollama mislykkedes.");
            }
            catch (OperationCanceledException)
            {
                ErrorMessage =
                    "Anmodningen til AI-modellen blev afbrudt.";

                securityLogService.AddWarning(
                    "AI-anmodningen blev afbrudt.");
            }
            catch (Exception)
            {
                ErrorMessage =
                    "Der opstod en uventet systemfejl.";

                securityLogService.AddWarning(
                    "En uventet systemfejl opstod.");
            }

            return Page();
        }

        private void LoadEmployeeInformation(Employee employee)
        {
            EmployeeName = employee.Name;

            EmployeeDepartment = employee.Department;

            AuthorizedPatients =
                patientAccessService
                    .GetAuthorizedPatients(employee)
                    .ToList();
        }

        private bool LoadSelectedPatient(Employee employee)
        {
            SelectedPatient = null;

            if (!SelectedPatientId.HasValue)
            {
                return true;
            }

            SelectedPatient =
                patientAccessService.GetAuthorizedPatient(
                    employee,
                    SelectedPatientId.Value);

            if (SelectedPatient == null)
            {
                securityLogService.AddWarning(
                    $"Medarbejder-ID {employee.Id}: " +
                    $"Adgang til patient-ID " +
                    $"{SelectedPatientId.Value} afvist.");

                return false;
            }

            return true;
        }
    }
}