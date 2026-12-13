using System;
using System.Collections.Generic;
using System.Text;

using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;


namespace AgentAAS.Documents
{
    public class DocumentProcessor
    {
        public async Task<string> ExtractTextAsync(
            string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Document not found.", filePath);
            string extension = Path.GetExtension(filePath)
                .ToLowerInvariant();
            switch (extension)
            {
                case ".pdf":
                    return ExtractPdf(filePath);
                case ".txt":
                    return await File.ReadAllTextAsync(filePath);
                default:
                    throw new NotSupportedException(
                        $"Unsupported file type: {extension}");
            }
        }

        private string ExtractPdf(string filePath)
        {
            using var document = PdfDocument.Open(filePath);

            StringBuilder text = new();

            foreach (var page in document.GetPages())
            {
                text.AppendLine(
                    ContentOrderTextExtractor.GetText(page)
                );
            }

            return text.ToString();
        }

        public List<string> SplitIntoChunks(
            string text,
            int chunkSize = 200,
            int overlap = 30)
        {
            if (chunkSize <= 0 ||
                overlap < 0 ||
                overlap >= chunkSize)
            {
                throw new ArgumentException(
                    "Invalid chunk size or overlap.");
            }

            string[] words = text.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries
            );

            List<string> chunks = new();

            int step = chunkSize - overlap;

            for (int i = 0; i < words.Length; i += step)
            {
                chunks.Add(string.Join(
                    " ", words.Skip(i).Take(chunkSize)
                ));

                if (i + chunkSize >= words.Length)
                    break;
            }

            return chunks;
        }
    }
}
