using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output CSV report paths
        string inputPath = "input.vsdx";
        string outputReportPath = "output.csv";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create CSV writer
            using (StreamWriter writer = new StreamWriter(outputReportPath))
            {
                // Write CSV header
                writer.WriteLine("PageName,ShapeId,ShapeName,MasterName,LineInheritColor,FillInheritColor");

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Gather shape information
                        string pageName = page.Name ?? string.Empty;
                        long shapeId = shape.ID;
                        string shapeName = shape.NameU ?? string.Empty;
                        string masterName = shape.Master != null ? shape.Master.Name ?? string.Empty : string.Empty;

                        // Retrieve inheritance data (line color and fill color)
                        string lineInheritColor = string.Empty;
                        try
                        {
                            lineInheritColor = shape.InheritLine?.LineColor?.Value ?? string.Empty;
                        }
                        catch { /* ignore if property not available */ }

                        string fillInheritColor = string.Empty;
                        try
                        {
                            fillInheritColor = shape.InheritFill?.FillForegnd?.Value ?? string.Empty;
                        }
                        catch { /* ignore if property not available */ }

                        // Write a CSV row
                        writer.WriteLine($"{EscapeCsv(pageName)},{shapeId},{EscapeCsv(shapeName)},{EscapeCsv(masterName)},{EscapeCsv(lineInheritColor)},{EscapeCsv(fillInheritColor)}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to escape CSV fields
    static string EscapeCsv(string field)
    {
        if (field == null)
            return string.Empty;

        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            string escaped = field.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }

        return field;
    }
}