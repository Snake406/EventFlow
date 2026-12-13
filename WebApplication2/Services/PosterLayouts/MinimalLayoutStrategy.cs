using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace WebApplication2.Services.PosterLayouts
{
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(13));

                    page.Content().ScaleToFit().Column(column =>
                    {
                        column.Spacing(15);

                        column.Item()
                            .Text(eventItem.Category.ToUpperInvariant())
                            .FontSize(12)
                            .FontColor(Colors.Grey.Darken1);

                        column.Item()
                            .Text(eventItem.Title)
                            .FontSize(40)
                            .Bold();

                        column.Item().LineHorizontal(1);

                        column.Item().Text(eventItem.Description);

                        column.Item().PaddingTop(15)
                            .Text($"{eventItem.Date:dd MMMM yyyy}")
                            .Bold();

                        column.Item()
                            .Text($"Venue: {eventItem.Venue}");

                        column.Item()
                            .Text($"Organiser: {eventItem.Organiser}");

                        column.Item()
                            .Text($"Tickets: €{eventItem.TicketPrice:F2}");

                        column.Item()
                            .Text($"Capacity: {eventItem.Capacity}");
                    });
                });
            }).GeneratePdf();
        }
    }
}