using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output folder.
        string inputPath = "input.vsdx";
        string outputFolder = "output";
        int pageIndex = 0;

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Validate the requested page index.
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine($"Invalid page index: {pageIndex}");
                    return;
                }

                // Get the specific page.
                Page page = diagram.Pages[pageIndex];

                // Iterate over all shapes on the page.
                foreach (Shape shape in page.Shapes)
                {
                    // Skip shapes that are marked as deleted.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Build the SVG file path for the current shape.
                    string svgPath = Path.Combine(outputFolder, $"shape_{shape.ID}.svg");

                    try
                    {
                        // Create default SVG save options.
                        SVGSaveOptions svgOptions = new SVGSaveOptions();

                        // Export the shape to an individual SVG file.
                        shape.ToSvg(svgPath, svgOptions);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {ex.Message}");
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