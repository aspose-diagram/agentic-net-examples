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
        string outputPath = "output.png";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram using a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure image save options for high‑resolution PNG export.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png)
                {
                    // Export only the first page (index 0).
                    PageIndex = 0,
                    PageCount = 1,
                    // Set a high resolution (e.g., 300 DPI) for better quality.
                    Resolution = 300f
                };

                // Save the first page as a PNG image.
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"First page exported successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}