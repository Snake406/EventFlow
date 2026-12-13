using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace WebApplication2.Services.PosterLayouts
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(14));

                    page.Content()
                        .Border(2)
                        .BorderColor(Colors.Blue.Darken4)
                        .Padding(30)
                        .ScaleToFit()
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item().AlignCenter()
                                .Text("EVENTFLOW")
                                .FontSize(16);

                            column.Item().AlignCenter()
                                .Text(eventItem.Title)
                                .FontSize(36)
                                .Bold()
                                .FontColor(Colors.Blue.Darken4);

                            column.Item().LineHorizontal(1);

                            column.Item().AlignCenter()
                                .Text(eventItem.Description);

                            column.Item().AlignCenter()
                                .Text($"{eventItem.Date:dd MMMM yyyy}");

                            column.Item().AlignCenter()
                                .Text($"Venue: {eventItem.Venue}");

                            column.Item().AlignCenter()
                                .Text($"Category: {eventItem.Category}");

                            column.Item().AlignCenter()
                                .Text($"Organiser: {eventItem.Organiser}");

                            column.Item().AlignCenter()
                                .Text($"Ticket price: €{eventItem.TicketPrice:F2}")
                                .Bold();

                            column.Item().AlignCenter()
                                .Text($"Capacity: {eventItem.Capacity}");
                        });
                });
            }).GeneratePdf();
        }
    }
}