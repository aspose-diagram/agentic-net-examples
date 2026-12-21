using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output CSV report file
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare to write CSV report
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Write CSV header
                    writer.WriteLine("PageName,FromShapeID,FromShapeName,ToShapeID,ToShapeName");

                    // Iterate through each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through each connector (Connect) on the page
                        foreach (Connect connect in page.Connects)
                        {
                            // Retrieve source shape information
                            Shape fromShape = page.Shapes.GetShape(connect.FromSheet);
                            string fromName = fromShape != null ? fromShape.Name ?? string.Empty : string.Empty;

                            // Retrieve target shape information
                            Shape toShape = page.Shapes.GetShape(connect.ToSheet);
                            string toName = toShape != null ? toShape.Name ?? string.Empty : string.Empty;

                            // Write a CSV line for this connector
                            writer.WriteLine($"{EscapeCsv(page.Name)},{connect.FromSheet},{EscapeCsv(fromName)},{connect.ToSheet},{EscapeCsv(toName)}");
                        }
                    }
                }

                Console.WriteLine($"Connector report generated: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to escape CSV fields containing commas, quotes, or newlines
    private static string EscapeCsv(string field)
    {
        if (field == null)
            return string.Empty;

        if (field.Contains("\""))
            field = field.Replace("\"", "\"\"");

        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            field = $"\"{field}\"";

        return field;
    }
}