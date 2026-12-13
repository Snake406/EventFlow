namespace WebApplication2.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            switch (documentType?.Trim().ToLowerInvariant())
            {
                case "poster":
                    return new PosterGenerator();

                case "programme":
                    return new ProgrammeGenerator();

                default:
                    throw new ArgumentException(
                        "Invalid document type.",
                        nameof(documentType));
            }
        }
    }
}