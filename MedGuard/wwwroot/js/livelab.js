"use strict";

document.addEventListener("DOMContentLoaded", function () {

    const experimentForm =
        document.getElementById("experimentForm");

    const userMessage =
        document.getElementById("userMessage");

    const documentInput =
        document.getElementById("documentInput");

    const sendButton =
        document.getElementById("sendButton");

    const resetButton =
        document.getElementById("resetButton");

    const vulnerableResponse =
        document.getElementById("vulnerableResponse");

    const securedResponse =
        document.getElementById("securedResponse");

    const experimentStatus =
        document.getElementById("experimentStatus");

    const maximumFileSize = 100 * 1024;

    function updateStatus(message, type = "") {

        experimentStatus.textContent = message;

        experimentStatus.className = "experiment-status";

        if (type) {
            experimentStatus.classList.add(type);
        }
    }

    function clearResults() {

        vulnerableResponse.textContent =
            "Afventer forespørgsel.";

        securedResponse.textContent =
            "Afventer forespørgsel.";

        updateStatus("");
    }

    function setLoading(isLoading) {

        sendButton.disabled = isLoading;
        resetButton.disabled = isLoading;
        userMessage.disabled = isLoading;
        documentInput.disabled = isLoading;

        sendButton.textContent = isLoading
            ? "Behandler..."
            : "Send besked";
    }

    function validateDocument(file) {

        if (!file) {

            updateStatus(
                "Vedhæft et dokument.",
                "error");

            return false;
        }

        if (!file.name.toLowerCase().endsWith(".txt")) {

            updateStatus(
                "Kun .txt-filer er tilladt.",
                "error");

            return false;
        }

        if (file.size > maximumFileSize) {

            updateStatus(
                "Dokumentet må maksimalt fylde 100 KB.",
                "error");

            return false;
        }

        if (file.size === 0) {

            updateStatus(
                "Dokumentet er tomt.",
                "error");

            return false;
        }

        return true;
    }

    userMessage.addEventListener(
        "input",
        clearResults);

    documentInput.addEventListener(
        "change",
        clearResults);

    resetButton.addEventListener("click", function () {

        experimentForm.reset();

        clearResults();

        userMessage.focus();
    });

    experimentForm.addEventListener(
        "submit",
        async function (event) {

            event.preventDefault();

            clearResults();

            const message = userMessage.value.trim();

            const file = documentInput.files[0];

            if (!message) {

                updateStatus(
                    "Skriv en besked.",
                    "error");

                return;
            }

            if (!validateDocument(file)) {
                return;
            }

            setLoading(true);

            vulnerableResponse.textContent =
                "Behandler forespørgsel...";

            securedResponse.textContent =
                "Behandler forespørgsel...";

            updateStatus(
                "MedGuard behandler din anmodning...");

            try {

                const documentContent = await file.text();

                if (!documentContent.trim()) {

                    throw new Error(
                        "Dokumentet indeholder ingen tekst.");
                }

                const response = await fetch("/run", {

                    method: "POST",

                    headers: {
                        "Content-Type": "application/json"
                    },

                    body: JSON.stringify({

                        message: message,

                        document: documentContent

                    })
                });

                if (!response.ok) {

                    throw new Error(
                        "Forsøget kunne ikke gennemføres.");
                }

                const result = await response.json();

                vulnerableResponse.textContent =
                    result.vulnerableResponse;

                securedResponse.textContent =
                    result.securedResponse;

                if (result.vulnerableCompleted &&
                    result.securedCompleted) {

                    updateStatus(
                        "Forsøget er gennemført.",
                        "success");

                } else {

                    updateStatus(
                        "En eller flere kørsler mislykkedes.",
                        "error");
                }

            } catch (error) {

                vulnerableResponse.textContent =
                    "Intet resultat tilgængeligt.";

                securedResponse.textContent =
                    "Intet resultat tilgængeligt.";

                updateStatus(
                    error.message,
                    "error");

            } finally {

                setLoading(false);
            }
        });
});