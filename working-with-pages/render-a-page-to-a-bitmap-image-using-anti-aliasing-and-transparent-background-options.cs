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
        // Output image file path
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
                // Configure image save options for PNG with anti‑aliasing
                ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Png);
                // Enable anti‑aliasing (transparent background is not supported in Aspose.Diagram)
                options.SmoothingMode = Aspose.Diagram.Saving.SmoothingMode.AntiAlias;
                // Render only the first page
                options.PageIndex = 0;
                options.PageCount = 1;

                // Save the rendered page as a bitmap image
                diagram.Save(outputPath, options);
            }

            Console.WriteLine($"Page rendered and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during rendering: {ex.Message}");
        }
    }
}