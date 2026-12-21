using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output XPS file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.xps";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure XPS save options to exclude hidden pages
                XPSSaveOptions options = new XPSSaveOptions();
                options.ExportHiddenPage = false;

                // Save the diagram as XPS using the configured options
                diagram.Save(outputPath, options);
            }

            Console.WriteLine($"Diagram successfully exported to XPS: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during XPS export: {ex.Message}");
        }
    }
}