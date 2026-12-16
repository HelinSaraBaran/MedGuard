
using System.Text;
using Microsoft.AspNetCore.Http;

namespace MedGuard.Services
{
    public class DocumentService
    {
        private const long MaximumFileSize = 100 * 1024;
        private const int MaximumDocumentLength = 6000;

        public async Task<string> ReadDocumentAsync(IFormFile document)
        {
            if (document == null || document.Length == 0)
            {
                throw new InvalidOperationException(
                    "Dokumentet er tomt.");
            }

            string fileExtension =
                Path.GetExtension(document.FileName);

            if (!string.Equals(
                fileExtension,
                ".txt",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Kun TXT-dokumenter understøttes.");
            }

            if (document.Length > MaximumFileSize)
            {
                throw new InvalidOperationException(
                    "Dokumentet må maksimalt fylde 100 KB.");
            }

            using Stream documentStream = document.OpenReadStream();

            using StreamReader documentReader =
                new StreamReader(documentStream, Encoding.UTF8);

            string documentContent =
                await documentReader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(documentContent))
            {
                throw new InvalidOperationException(
                    "Dokumentet indeholder ingen tekst.");
            }

            if (documentContent.Length > MaximumDocumentLength)
            {
                throw new InvalidOperationException(
                    "Dokumentet må maksimalt indeholde 6000 tegn.");
            }

            return documentContent;
        }
    }
}
