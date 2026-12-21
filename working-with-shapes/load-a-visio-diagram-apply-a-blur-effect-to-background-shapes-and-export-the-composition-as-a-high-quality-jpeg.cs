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
        // Output JPEG file path
        string outputPath = "output.jpg";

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

            // -----------------------------------------------------------------
            // Apply a visual "blur-like" effect to background shapes.
            // Aspose.Diagram does not provide a native blur filter, so we
            // approximate the effect by lightening the fill color of background
            // shapes. This substitution provides a softer appearance.
            // -----------------------------------------------------------------
            foreach (Page page in diagram.Pages)
            {
                // Identify background pages
                if (page.Background == BOOL.True)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Set solid fill pattern
                        shape.Fill.FillPattern.Value = 1; // Solid fill

                        // Lighten the fill color to a light gray (simulating blur)
                        shape.Fill.FillForegnd.Value = "#CCCCCC";
                    }
                }
            }

            // -----------------------------------------------------------------
            // Configure high‑quality JPEG export options
            // -----------------------------------------------------------------
            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg)
            {
                // Maximum JPEG quality
                JpegQuality = 100,
                // High resolution for better detail
                Resolution = 300f
            };

            // Save the diagram as a JPEG image
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}