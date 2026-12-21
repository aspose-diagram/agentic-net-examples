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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure SVG save options
            SVGSaveOptions svgOptions = new SVGSaveOptions();
            // Preserve the original viewbox by fitting the SVG to the viewport
            svgOptions.SVGFitToViewPort = true;
            // Note: CSS styling for shapes is not directly supported by Aspose.Diagram.
            // The closest alternative is to rely on the default SVG output which uses inline styles.

            // Save the diagram as SVG with the configured options
            diagram.Save(outputPath, svgOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}