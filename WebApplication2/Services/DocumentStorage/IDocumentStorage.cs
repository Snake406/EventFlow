namespace WebApplication2.Services.DocumentStorage
{
    public interface IDocumentStorage
    {
        string SaveDocument(byte[] pdfBytes, string fileName);
    }
}