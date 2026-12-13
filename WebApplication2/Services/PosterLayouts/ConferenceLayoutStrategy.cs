using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace WebApplication2.Services.PosterLayouts
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.PageColor(Colors.Grey.Lighten4);
                    page.DefaultTextStyle(x => x.FontSize(14));

                    page.Content().ScaleToFit().Column(column =>
                    {
                        column.Spacing(20);

                        // Coloured header
                        column.Item()
                            .Background(Colors.Blue.Darken3)
                            .Padding(25)
                            .Column(header =>
                            {
                                header.Spacing(10);

                                header.Item()
                                    .Text(eventItem.Category.ToUpperInvariant())
                                    .FontColor(Colors.White);

                                header.Item()
                                    .Text(eventItem.Title)
                                    .FontSize(42)
                                    .Bold()
                                    .FontColor(Colors.White);
                            });

                        column.Item().Padding(10)
                            .Text(eventItem.Description);

                        column.Item()
                            .Text($"DATE: {eventItem.Date:dd MMMM yyyy}")
                            .Bold()
                            .FontColor(Colors.Blue.Darken3);

                        column.Item()
                            .Text($"VENUE: {eventItem.Venue}")
                            .Bold();

                        column.Item()
                            .Text($"Organiser: {eventItem.Organiser}");

                        column.Item()
                            .Text($"Capacity: {eventItem.Capacity}");

                        column.Item()
                            .Background(Colors.Blue.Darken3)
                            .Padding(20)
                            .AlignCenter()
                            .Text($"Tickets: €{eventItem.TicketPrice:F2}")
                            .FontSize(24)
                            .Bold()
                            .FontColor(Colors.White);
                    });
                });
            }).GeneratePdf();
        }
    }
}