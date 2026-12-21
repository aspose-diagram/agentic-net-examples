using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.svg";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page of the diagram.
                Page page = diagram.Pages[0];

                // Ensure the page contains at least one shape.
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("No shapes found on the first page.");
                    return;
                }

                // Retrieve the first shape on the page.
                Shape shape = page.Shapes[0];

                // Prepare SVG save options (default settings).
                SVGSaveOptions svgOptions = new SVGSaveOptions();

                // Convert the shape to SVG and save to the output file.
                shape.ToSvg(outputPath, svgOptions);
            }
        }
        catch (DiagramException ex)
        {
            // Log detailed error information for SVG conversion failures.
            Console.Error.WriteLine($"Error during SVG conversion: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Log any other unexpected errors.
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}