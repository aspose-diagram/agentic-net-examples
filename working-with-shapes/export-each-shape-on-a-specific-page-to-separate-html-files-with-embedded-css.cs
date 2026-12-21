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

        // Output folder for HTML files
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Specify the page index to process (0‑based)
            int pageIndex = 0;

            // Validate page index
            if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
            {
                Console.Error.WriteLine($"Invalid page index: {pageIndex}");
                return;
            }

            // Get the target page
            Page page = diagram.Pages[pageIndex];

            // Prepare HTML save options (default options embed CSS)
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

            // Iterate over each shape on the page
            foreach (Shape shape in page.Shapes)
            {
                try
                {
                    // Build output file name using the shape's unique ID
                    string shapeHtmlPath = Path.Combine(outputFolder, $"shape_{shape.ID}.html");

                    // Export the shape to an individual HTML file
                    shape.ToHTML(shapeHtmlPath, htmlOptions);
                }
                catch (Exception exShape)
                {
                    Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {exShape.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}