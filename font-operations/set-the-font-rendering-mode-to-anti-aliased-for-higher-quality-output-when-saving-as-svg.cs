using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output SVG file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.svg";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create SVG save options
                SVGSaveOptions options = new SVGSaveOptions();

                // NOTE: Aspose.Diagram does not expose a FontRenderingMode property for SVGSaveOptions.
                // Anti‑aliased font rendering is handled internally and cannot be set via the API.
                // TODO: If future versions add a FontRenderingMode option, set it here.

                // Save the diagram as SVG using the configured options
                diagram.Save(outputPath, options);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}