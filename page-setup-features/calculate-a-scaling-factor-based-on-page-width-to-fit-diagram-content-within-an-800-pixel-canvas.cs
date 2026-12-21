using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Retrieve the first (foreground) page.
                Page page = diagram.Pages[0];

                // Get the page width in inches.
                double pageWidthInches = page.PageSheet.PageProps.PageWidth.Value;

                // Define the target canvas width in pixels.
                const double canvasPixels = 800.0;

                // Assume a standard screen DPI of 96 pixels per inch.
                const double dpi = 96.0;

                // Calculate the scaling factor needed to fit the page width into the canvas.
                double scalingFactor = canvasPixels / (pageWidthInches * dpi);

                // Output the calculated scaling factor.
                Console.WriteLine($"Page width (inches): {pageWidthInches}");
                Console.WriteLine($"Scaling factor to fit {canvasPixels}px canvas: {scalingFactor}");

                // Optionally, apply the scaling factor to the page's print properties.
                page.PageSheet.PrintProps.ScaleX.Value = scalingFactor;
                page.PageSheet.PrintProps.ScaleY.Value = scalingFactor;

                // Save the diagram with the updated scaling (optional).
                string outputPath = "output.vsdx";
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved with updated scaling to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}