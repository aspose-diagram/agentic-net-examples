using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output SVG file path
        string outputPath = "output.svg";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure SVG save options.
                // OLE objects are retained by default when saving to SVG, so no extra flag is required.
                SVGSaveOptions svgOptions = new SVGSaveOptions
                {
                    // Example: preserve the original viewbox
                    SVGFitToViewPort = true,
                    // Export guide shapes if needed
                    ExportGuideShapes = false, // changed from BOOL.False to bool
                    // Export comments if needed
                    IsExportComments = false   // changed from BOOL.False to bool
                };

                // Save the diagram as SVG with the configured options
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
