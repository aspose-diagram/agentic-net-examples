using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output file path (PDF format)
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        const long maxSizeBytes = 2L * 1024 * 1024; // 2 MB limit

        // Iterate through all pages and shapes to validate embedded images
        foreach (Page page in diagram.Pages)
        {
            foreach (Shape shape in page.Shapes)
            {
                // Identify foreign (image) shapes
                if (shape.Type == TypeValue.Foreign)
                {
                    try
                    {
                        // Retrieve the raw image data
                        byte[] imageData = shape.ForeignData.Value as byte[];
                        if (imageData == null)
                        {
                            // If the data is not a byte array, skip validation
                            continue;
                        }

                        // Check size against the limit
                        if (imageData.Length > maxSizeBytes)
                        {
                            Console.Error.WriteLine($"Image in shape ID {shape.ID} exceeds 2 MB limit (size: {imageData.Length} bytes).");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error processing shape ID {shape.ID}: {ex.Message}");
                        return;
                    }
                }
            }
        }

        try
        {
            // Export the diagram after successful validation
            diagram.Save(outputPath, SaveFileFormat.Pdf);
            Console.WriteLine($"Diagram exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to export diagram: {ex.Message}");
        }
    }
}