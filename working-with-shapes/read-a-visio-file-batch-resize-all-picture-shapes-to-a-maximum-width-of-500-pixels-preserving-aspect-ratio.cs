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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define maximum width in inches (500 pixels at 96 DPI)
                const double dpi = 96.0;
                double maxWidthInches = 500.0 / dpi;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Process only picture (foreign) shapes
                        if (shape.Type == TypeValue.Foreign)
                        {
                            // Current dimensions (in inches)
                            double currentWidth = shape.XForm.Width.Value;
                            double currentHeight = shape.XForm.Height.Value;

                            // If width exceeds the maximum, scale down preserving aspect ratio
                            if (currentWidth > maxWidthInches && currentWidth > 0)
                            {
                                double scale = maxWidthInches / currentWidth;
                                double newWidth = maxWidthInches;
                                double newHeight = currentHeight * scale;

                                // Apply new dimensions
                                shape.SetWidth(newWidth);
                                shape.SetHeight(newHeight);
                            }
                        }
                    }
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