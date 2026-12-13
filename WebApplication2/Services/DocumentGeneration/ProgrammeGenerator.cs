using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WebApplication2.Services.PosterLayouts;

namespace WebApplication2.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(
            Event eventItem,
            IPosterLayoutStrategy? layoutStrategy = null)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Programme heading
                    page.Header()
                        .AlignCenter()
                        .Text("Event Programme")
                        .FontSize(28)
                        .Bold();

                    page.Content().PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            // Event information
                            column.Item()
                                .Text(eventItem.Title)
                                .FontSize(22)
                                .Bold();

                            column.Item().Text(eventItem.Description);

                            column.Item().Text(
                                $"Date: {eventItem.Date:dd MMMM yyyy}");

                            column.Item().Text(
                                $"Venue: {eventItem.Venue}");

                            column.Item().Text(
                                $"Category: {eventItem.Category}");

                            column.Item().Text(
                                $"Organiser: {eventItem.Organiser}");

                            column.Item().Text(
                                $"Ticket price: €{eventItem.TicketPrice:F2}");

                            column.Item().Text(
                                $"Capacity: {eventItem.Capacity}");

                            column.Item().PaddingTop(15)
                                .Text("Session Timetable")
                                .FontSize(20)
                                .Bold();

                            // Check whether sessions exist
                            if (!eventItem.Sessions.Any())
                            {
                                column.Item()
                                    .Text("No sessions have been scheduled.");
                            }
                            else
                            {
                                column.Item().Table(table =>
                                {
                                    // Define the table columns
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn();
                                    });

                                    // Table headings
                                    table.Header(header =>
                                    {
                                        foreach (var heading in new[]
                                        {
                                        "Time", "Session",
                                        "Speaker", "Room"
                                    })
                                        {
                                            header.Cell()
                                                .Background(Colors.Blue.Darken3)
                                                .Padding(6)
                                                .Text(heading)
                                                .FontColor(Colors.White)
                                                .Bold();
                                        }
                                    });

                                    // Display sessions in time order
                                    foreach (var session in eventItem.Sessions
                                        .OrderBy(s => s.StartTime))
                                    {
                                        table.Cell().Padding(6).Text(
                                            $"{session.StartTime:HH:mm} - " +
                                            $"{session.EndTime:HH:mm}");

                                        table.Cell().Padding(6)
                                            .Text(session.Title);

                                        table.Cell().Padding(6)
                                            .Text(session.Speaker);

                                        table.Cell().Padding(6)
                                            .Text(session.Room);
                                    }
                                });
                            }
                        });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                    });
                });
                //Questpdf
            }).GeneratePdf();
        }
    }
}