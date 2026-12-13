using Common.Models;
using WebApplication2.Services.PosterLayouts;

namespace WebApplication2.Services.DocumentGeneration
{
    public interface IDocumentGenerator
    {
        byte[] Generate(
            Event eventItem,
            IPosterLayoutStrategy? layoutStrategy = null);
    }
}