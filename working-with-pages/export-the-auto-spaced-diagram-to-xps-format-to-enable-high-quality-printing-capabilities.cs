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
        string outputPath = "output.xps";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure auto-spacing options.
                AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
                autoSpaceOptions.DistanceInHorizontal = 0.5;
                autoSpaceOptions.DistanceInVertical = 0.5;

                // Apply auto-spacing to each page.
                foreach (Page page in diagram.Pages)
                {
                    page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
                }

                // Set XPS save options.
                XPSSaveOptions xpsOptions = new XPSSaveOptions();
                xpsOptions.ExportHiddenPage = false;

                // Save the diagram as XPS.
                diagram.Save(outputPath, xpsOptions);
            }

            Console.WriteLine($"Diagram successfully exported to XPS: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}