namespace WebApplication2.Services.DocumentStorage
{
    public class HostedDocumentStorage(
        IWebHostEnvironment environment,
        IConfiguration configuration) : IDocumentStorage
    {
        private readonly IWebHostEnvironment _environment = environment;
        private readonly IConfiguration _configuration = configuration;

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            string folderName = "documents";

            string folderPath = Path.Combine(
                _environment.WebRootPath, folderName);

            // Create the folder if it does not exist
            Directory.CreateDirectory(folderPath);

            // Prevent directory traversal and duplicate filenames
            fileName = Path.GetFileName(fileName);
            fileName = $"{Guid.NewGuid()}_{fileName}";

            string filePath = Path.Combine(folderPath, fileName);

            // Save the PDF to the server
            File.WriteAllBytes(filePath, pdfBytes);

            string baseUrl = _configuration["DocumentStorage:BaseUrl"]
                ?? throw new InvalidOperationException(
                    "Document storage BaseUrl is missing.");

            // Return the URL of the saved PDF
            return $"{baseUrl.TrimEnd('/')}/{folderName}/{Uri.EscapeDataString(fileName)}";
        }
    }
}

