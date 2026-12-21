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
                writer.WriteLine("ShapeId,Text");

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve shape ID
                        long shapeId = shape.ID;

                        // Retrieve plain text from the shape
                        string text = shape.Text?.Value?.Text ?? string.Empty;

                        // Escape double quotes in text
                        string escapedText = text.Replace("\"", "\"\"");

                        // If text contains commas, quotes, or newlines, wrap it in quotes
                        if (escapedText.Contains(",") || escapedText.Contains("\"") || escapedText.Contains("\n") || escapedText.Contains("\r"))
                        {
                            escapedText = $"\"{escapedText}\"";
                        }

                        // Write CSV line
                        writer.WriteLine($"{shapeId},{escapedText}");
                    }
                }
            }

            Console.WriteLine($"Extraction completed. CSV saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}