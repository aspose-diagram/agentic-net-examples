using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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

            // Access the first page (assumes at least one page exists)
            Page page = diagram.Pages[0];

            // Retrieve the page height (in inches)
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Calculate vertical spacing as 10% of the page height
            double verticalSpacing = pageHeight * 0.10;

            // Configure auto-space options with the calculated vertical distance
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = 0.0; // No horizontal spacing
            autoSpaceOptions.DistanceInVertical = verticalSpacing;

            // Apply auto-spacing to all shapes on the page
            page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}