namespace WebApplication2.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return Convert.ToBase64String(pdfBytes);
        }
    }
}