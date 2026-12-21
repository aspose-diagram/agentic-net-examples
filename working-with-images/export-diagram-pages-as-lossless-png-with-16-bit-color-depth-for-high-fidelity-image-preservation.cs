using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output folder for PNG pages
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Configure PNG export options
                    ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    // Export a single page at a time
                    pngOptions.PageIndex = i;
                    pngOptions.PageCount = 1;
                    // Use anti-aliasing for higher visual quality
                    pngOptions.SmoothingMode = Aspose.Diagram.Saving.SmoothingMode.AntiAlias;

                    // NOTE: Aspose.Diagram does not expose a direct setting for 16‑bit color depth.
                    // The exported PNG will use the default color depth provided by the library,
                    // which is suitable for lossless high‑fidelity image preservation.

                    // Build output file path
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");

                    // Save the current page as PNG
                    diagram.Save(outputPath, pngOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}