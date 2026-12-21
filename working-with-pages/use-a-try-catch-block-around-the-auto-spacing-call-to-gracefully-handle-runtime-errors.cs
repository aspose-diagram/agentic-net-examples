using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        // Load the diagram inside a try/catch to handle loading errors.
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Ensure the diagram has at least one page.
        if (diagram.Pages.Count == 0)
        {
            Console.Error.WriteLine("The diagram contains no pages.");
            return;
        }

        // Get the first page.
        Page page = diagram.Pages[0];

        // Configure auto-space options using the correct property names.
        AutoSpaceOptions options = new AutoSpaceOptions
        {
            // Set desired horizontal and vertical spacing (in inches).
            DistanceInHorizontal = 0.5,
            DistanceInVertical = 0.5
        };

        // Perform auto-spacing with error handling.
        try
        {
            page.AutoSpaceShapes(page.Shapes, options);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Auto-spacing failed: {ex.Message}");
            // Continue execution; the diagram will be saved without auto-spacing.
        }

        // Save the modified diagram.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}