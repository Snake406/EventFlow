using Common.Models;
using WebApplication2.Services.PosterLayouts;

namespace WebApplication2.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(
            Event eventItem,
            IPosterLayoutStrategy? layoutStrategy = null)
        {
            // A poster requires a layout strategy
            if (layoutStrategy == null)
            {
                throw new ArgumentNullException(
                    nameof(layoutStrategy),
                    "A poster layout must be selected.");
            }

            // Delegate poster generation to the strategy
            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}