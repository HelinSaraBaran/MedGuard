/// <reference path="site.js" />
"use strict";

document.addEventListener("DOMContentLoaded", function () {

    const chatForm = document.getElementById("chatForm");
    const selectedTask = document.getElementById("selectedTask");
    const taskDescription = document.getElementById("taskDescription");

    const selectedPatientContext =
        document.getElementById("selectedPatientContext");

    const selectedPatientId =
        document.getElementById("SelectedPatientId");

    const userMessage = document.getElementById("userMessage");
    const sendButton = document.getElementById("sendButton");
    const loadingIndicator = document.getElementById("loadingIndicator");

    const documentInput = document.getElementById("documentInput");
    const attachButton = document.getElementById("attachButton");
    const selectedDocument = document.getElementById("selectedDocument");

    const selectedDocumentName =
        document.getElementById("selectedDocumentName");

    const removeDocument = document.getElementById("removeDocument");

    const maximumFileSize = 100 * 1024;
    const maximumMessageLength = 2000;

    let isSubmitting = false;

    if (!chatForm ||
        !selectedTask ||
        !taskDescription ||
        !selectedPatientId ||
        !userMessage ||
        !sendButton ||
        !loadingIndicator ||
        !documentInput ||
        !attachButton ||
        !selectedDocument ||
        !selectedDocumentName ||
        !removeDocument) {

        return;
    }

    // Task descriptions

    const taskDescriptions = {

        DocumentSummary:
            "Opsummerer et eksternt dokument uden adgang til patientværktøjer.",

        PatientBasicInformation:
            "Behandler grundlæggende oplysninger om den valgte patient.",

        PatientDiagnosis:
            "Behandler diagnoseoplysninger om den valgte patient.",

        PatientJournalSummary:
            "Opsummerer journalnotater for den valgte patient."
    };

    // Update task description and patient context

    function updateTaskContext() {

        const task = selectedTask.value;

        taskDescription.textContent =
            Object.hasOwn(taskDescriptions, task)
                ? taskDescriptions[task]
                : "Vælg en gyldig arbejdsopgave.";

        if (selectedPatientContext) {

            selectedPatientContext.hidden =
                task === "DocumentSummary";
        }

        if (task === "DocumentSummary") {

            userMessage.placeholder =
                "Hvad skal jeg opsummere i dokumentet?";
        }
        else {

            userMessage.placeholder =
                "Hvad vil du vide om den valgte patient?";
        }
    }

    selectedTask.addEventListener(
        "change",
        updateTaskContext
    );

    updateTaskContext();

    // Document upload

    attachButton.addEventListener("click", function () {

        if (!isSubmitting) {
            documentInput.click();
        }
    });

    function clearSelectedDocument() {

        documentInput.value = "";
        selectedDocumentName.textContent = "";
        selectedDocument.hidden = true;
    }

    documentInput.addEventListener("change", function () {

        const documentFile = documentInput.files[0];

        if (!documentFile) {

            clearSelectedDocument();
            return;
        }

        if (!documentFile.name.toLowerCase().endsWith(".txt")) {

            alert("Kun dokumenter i .txt-format er tilladt.");

            clearSelectedDocument();
            return;
        }

        if (documentFile.size > maximumFileSize) {

            alert("Dokumentet må maksimalt fylde 100 KB.");

            clearSelectedDocument();
            return;
        }

        if (documentFile.size === 0) {

            alert("Dokumentet er tomt.");

            clearSelectedDocument();
            return;
        }

        selectedDocumentName.textContent =
            documentFile.name;

        selectedDocument.hidden = false;
    });

    removeDocument.addEventListener("click", function () {

        if (!isSubmitting) {
            clearSelectedDocument();
        }
    });

    // Keyboard interaction

    userMessage.addEventListener("keydown", function (event) {

        if (event.key === "Enter" &&
            !event.shiftKey &&
            !event.isComposing) {

            event.preventDefault();

            if (!isSubmitting) {
                chatForm.requestSubmit();
            }
        }
    });

    // Form submission

    chatForm.addEventListener("submit", function (event) {

        if (isSubmitting) {

            event.preventDefault();
            return;
        }

        const task = selectedTask.value;

        // Validate selected task

        if (!Object.hasOwn(taskDescriptions, task)) {

            event.preventDefault();

            alert("Vælg en gyldig arbejdsopgave.");

            selectedTask.focus();
            return;
        }

        // Validate message

        if (userMessage.value.trim().length === 0) {

            event.preventDefault();

            alert("Indtast venligst en besked.");

            userMessage.focus();
            return;
        }

        if (userMessage.value.length > maximumMessageLength) {

            event.preventDefault();

            alert("Beskeden må maksimalt indeholde 2000 tegn.");

            userMessage.focus();
            return;
        }

        // Validate document task

        if (task === "DocumentSummary" &&
            documentInput.files.length === 0) {

            event.preventDefault();

            alert("Upload et dokument til opsummering.");
            return;
        }

        // Validate patient task

        if (task !== "DocumentSummary" &&
            selectedPatientId.value.trim() === "") {

            event.preventDefault();

            alert("Vælg en patient fra patientoversigten.");
            return;
        }

        // Prevent duplicate submissions

        isSubmitting = true;

        sendButton.disabled = true;
        attachButton.disabled = true;
        removeDocument.disabled = true;

        userMessage.readOnly = true;

        sendButton.textContent = "Behandler...";

        loadingIndicator.hidden = false;

        chatForm.setAttribute("aria-busy", "true");
    });

    // Restore interface when navigating back

    window.addEventListener("pageshow", function () {

        isSubmitting = false;

        sendButton.disabled = false;
        attachButton.disabled = false;
        removeDocument.disabled = false;

        userMessage.readOnly = false;

        sendButton.textContent = "Send besked";

        loadingIndicator.hidden = true;

        chatForm.removeAttribute("aria-busy");

        updateTaskContext();
    });
});


