using Common.Models;

namespace WebApplication2.Services.PosterLayouts
{
    public interface IPosterLayoutStrategy
    {
        byte[] GeneratePoster(Event eventItem);
    }
}