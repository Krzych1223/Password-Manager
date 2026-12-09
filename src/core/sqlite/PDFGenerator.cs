using Microsoft.Data.Sqlite;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Password_Manager.core.sqlite;

public class PDFGenerator
{
    public static byte[] GeneratePdf(SqliteDataReader reader)
    {
        QuestPDF.Settings.License = LicenseType.Community;
    
        // Read database records
        var records = new List<(long Id, DateTime Timestamp, string Status)>();
        Console.WriteLine(reader.HasRows);
        while (reader.Read())
        {
            records.Add((
                (long)reader["Id"],
                DateTime.Parse(
                    (string)reader["Time_Stamp"],
                    CultureInfo.CurrentCulture
                ),
                (string)reader["Status"]
            ));
        }
    
        // Generate PDF in memory
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));
    
                page.Header()
                    .Text("Database Report")
                    .FontSize(20)
                    .Bold()
                    .AlignCenter();
    
                page.Content()
                    .PaddingVertical(20)
                    .Table(table =>
                    {
                        // Column definitions
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(50);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                        });
    
                        // Table header
                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle)
                                .Text("ID");
    
                            header.Cell().Element(HeaderStyle)
                                .Text("Timestamp");
    
                            header.Cell().Element(HeaderStyle)
                                .Text("Status");
                        });
    
                        // Table data
                        foreach (var record in records)
                        {
                            table.Cell().Element(CellStyle)
                                .Text(record.Id.ToString());
    
                            table.Cell().Element(CellStyle)
                                .Text(record.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
    
                            table.Cell().Element(CellStyle)
                                .Text(record.Status);
                        }
                    });
    
                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generated: ");
                        text.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    });
            });
        })
        .GeneratePdf();
    
        // Cell formatting
        static IContainer HeaderStyle(IContainer container)
        {
            return container
                .Background(Colors.Grey.Darken2)
                .Padding(8)
                .DefaultTextStyle(x => x
                    .FontColor(Colors.White)
                    .Bold());
        }
    
        static IContainer CellStyle(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(8);
        }
    }
}