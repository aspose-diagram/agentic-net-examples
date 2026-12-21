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
        // Output image file path (high‑resolution PNG)
        string outputPath = "output.png";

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Process only non‑deleted connector (1‑D) shapes
                        if (shape.OneD && shape.Del == BOOL.False)
                        {
                            // Apply a simple drop shadow
                            shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
                            shape.Fill.ShdwForegnd.Value = "#000000";          // Shadow color: black
                            shape.Fill.ShdwForegndTrans.Value = 0.3;          // 30% transparency
                            // Optional: set shadow offsets
                            shape.Fill.ShapeShdwOffsetX.Value = 0.1;
                            shape.Fill.ShapeShdwOffsetY.Value = 0.1;
                        }
                    }
                }

                // Configure high‑resolution PNG export options
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Export the first page only
                saveOptions.PageIndex = 0;
                saveOptions.PageCount = 1;
                // Increase image size by scaling factor (e.g., 2× for higher resolution)
                saveOptions.Scale = 2.0f;

                // Save the diagram as a high‑resolution image
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}