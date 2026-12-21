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

        // Page index to process (0‑based)
        int pageIndex = 0;

        // Calculated scaling factor to apply
        double scalingFactor = 1.5;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Validate page index
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine($"Invalid page index: {pageIndex}");
                    return;
                }

                // Get the selected page
                Page page = diagram.Pages[pageIndex];

                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Apply scaling to position coordinates
                    shape.XForm.PinX.Value *= scalingFactor;
                    shape.XForm.PinY.Value *= scalingFactor;

                    // Apply scaling to size dimensions
                    shape.XForm.Width.Value *= scalingFactor;
                    shape.XForm.Height.Value *= scalingFactor;

                    // Apply scaling to local pin offsets (optional but keeps relative geometry consistent)
                    shape.XForm.LocPinX.Value *= scalingFactor;
                    shape.XForm.LocPinY.Value *= scalingFactor;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}