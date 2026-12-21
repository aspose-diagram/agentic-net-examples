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

        Diagram diagram = null;
        try
        {
            // Load the Visio diagram.
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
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

        // Prepare auto-space options (example distances in inches).
        AutoSpaceOptions options = new AutoSpaceOptions
        {
            DistanceInHorizontal = 0.5,
            DistanceInVertical = 0.5
        };

        try
        {
            // Auto-space all shapes on the page.
            page.AutoSpaceShapes(page.Shapes, options);
        }
        catch (Exception ex)
        {
            // Log any exception thrown during auto-spacing.
            Console.Error.WriteLine($"Auto-spacing failed: {ex.Message}");
            return;
        }

        try
        {
            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
        }
    }
}