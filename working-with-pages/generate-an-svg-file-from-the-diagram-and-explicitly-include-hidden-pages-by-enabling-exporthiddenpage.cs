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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set up SVG save options and enable export of hidden pages
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.ExportHiddenPage = true;

                // Save the diagram as SVG using the configured options
                diagram.Save(outputPath, svgOptions);
            }

            Console.WriteLine($"Diagram successfully exported to {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}