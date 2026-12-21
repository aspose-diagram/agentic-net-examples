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

        // Parameters for orientation and scaling
        string orientation = "Landscape"; // Options: "Landscape" or "Portrait"
        double scaleX = 0.75; // 75% scaling on X axis
        double scaleY = 0.75; // 75% scaling on Y axis
        int pageIndex = 0; // Zero‑based page index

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

            // Apply orientation and scaling to the specified page
            SetOrientationAndScaling(diagram, pageIndex, orientation, scaleX, scaleY);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Sets the page orientation and scaling factors for a given page in the diagram.
    /// </summary>
    /// <param name="diagram">The Aspose.Diagram.Diagram instance.</param>
    /// <param name="pageIndex">Zero‑based index of the page to modify.</param>
    /// <param name="orientation">Desired orientation: "Landscape" or "Portrait".</param>
    /// <param name="scaleX">Scaling factor for the X axis (e.g., 0.75 for 75%).</param>
    /// <param name="scaleY">Scaling factor for the Y axis (e.g., 0.75 for 75%).</param>
    static void SetOrientationAndScaling(Diagram diagram, int pageIndex, string orientation, double scaleX, double scaleY)
    {
        try
        {
            // Validate page index
            if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
            {
                Console.Error.WriteLine($"Invalid page index: {pageIndex}");
                return;
            }

            // Retrieve the target page
            Page page = diagram.Pages[pageIndex];

            // Set orientation based on the provided string
            if (orientation.Equals("Landscape", StringComparison.OrdinalIgnoreCase))
            {
                page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
            }
            else if (orientation.Equals("Portrait", StringComparison.OrdinalIgnoreCase))
            {
                page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
            }
            else
            {
                Console.Error.WriteLine($"Unsupported orientation value: {orientation}");
                return;
            }

            // Apply scaling factors
            page.PageSheet.PrintProps.ScaleX.Value = scaleX;
            page.PageSheet.PrintProps.ScaleY.Value = scaleY;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error setting orientation/scaling: {ex.Message}");
        }
    }
}