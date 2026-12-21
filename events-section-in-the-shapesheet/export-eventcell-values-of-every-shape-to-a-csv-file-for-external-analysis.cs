using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare CSV writer
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("PageIndex,ShapeID,ShapeName,EventDrop,EventDblClick,EventXFMod,EventMultiDrop");

                // Iterate through all pages
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the page
                    for (int shapeIdx = 0; shapeIdx < page.Shapes.Count; shapeIdx++)
                    {
                        Shape shape = page.Shapes[shapeIdx];

                        // Retrieve shape identifiers
                        long shapeId = shape.ID;
                        string shapeName = shape.NameU ?? string.Empty;

                        // Retrieve event formulas, handling possible nulls
                        string eventDrop = shape.Event?.EventDrop?.Ufe?.F ?? string.Empty;
                        string eventDblClick = shape.Event?.EventDblClick?.Ufe?.F ?? string.Empty;
                        string eventXFMod = shape.Event?.EventXFMod?.Ufe?.F ?? string.Empty;
                        string eventMultiDrop = shape.Event?.EventMultiDrop?.Ufe?.F ?? string.Empty;

                        // Escape commas in values
                        eventDrop = EscapeCsv(eventDrop);
                        eventDblClick = EscapeCsv(eventDblClick);
                        eventXFMod = EscapeCsv(eventXFMod);
                        eventMultiDrop = EscapeCsv(eventMultiDrop);
                        shapeName = EscapeCsv(shapeName);

                        // Write CSV line
                        writer.WriteLine($"{pageIndex},{shapeId},{shapeName},{eventDrop},{eventDblClick},{eventXFMod},{eventMultiDrop}");
                    }
                }
            }

            Console.WriteLine($"Event cell values exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to escape CSV fields containing commas or quotes
    private static string EscapeCsv(string field)
    {
        if (field.Contains("\""))
        {
            field = field.Replace("\"", "\"\"");
        }
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
        {
            field = $"\"{field}\"";
        }
        return field;
    }
}