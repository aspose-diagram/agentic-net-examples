using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output folder for individual shape PDFs
        string outputFolder = "output";
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Page index to process (0‑based)
        int pageIndex = 0;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Validate page index
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine($"Invalid page index: {pageIndex}");
                    return;
                }

                // Get the specific page
                Page page = diagram.Pages[pageIndex];

                // Iterate over each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Build output file name using the shape ID
                    string shapePdfPath = Path.Combine(outputFolder, $"{shape.ID}.pdf");

                    try
                    {
                        // Export the shape to a PDF file (no additional options required)
                        shape.ToPdf(shapePdfPath);
                    }
                    catch (Exception exShape)
                    {
                        Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {exShape.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}