using Common.Models;
using WebApplication2.Services.DocumentStorage;
using WebApplication2.Services.PosterLayouts;

namespace WebApplication2.Services.DocumentGeneration
{
    //constructor  injectjion
    public class DocumentGenerationService(IDocumentStorage documentStorage, EventDocumentFactory documentFactory)
    {
        private readonly IDocumentStorage _documentStorage = documentStorage;
        private readonly EventDocumentFactory _documentFactory = documentFactory;

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.SaveDocument(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(
            Event eventItem,
            string documentType,
            string? layout = null)
        {
            // Use the factory to obtain the correct generator
            IDocumentGenerator generator =
                _documentFactory.CreateGenerator(documentType);

            IPosterLayoutStrategy? layoutStrategy = null;

            // Only posters require a layout strategy
            if (documentType.Trim().Equals("poster"))
            {
                switch (layout?.Trim().ToLowerInvariant())
                {
                    case "professional":
                        layoutStrategy = new ProfessionalLayoutStrategy();
                        break;

                    case "minimal":
                        layoutStrategy = new MinimalLayoutStrategy();
                        break;

                    case "conference":
                        layoutStrategy = new ConferenceLayoutStrategy();
                        break;

                    case null:
                        layoutStrategy = new ProfessionalLayoutStrategy();
                        break;

                    default:
                        throw new ArgumentException(
                            "Invalid poster layout.",
                            nameof(layout));
                }
            }

            // Generate the PDF using the appropriate generator
            return generator.Generate(eventItem, layoutStrategy);
        }
    }
}