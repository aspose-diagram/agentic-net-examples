using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Folder to store exported PNGs
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Loop through each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Build the output file name for the current page
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");

                    // Configure image save options for high‑resolution PNG
                    ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Png);
                    options.PageIndex = i;          // Export only the current page
                    options.PageCount = 1;
                    options.Resolution = 300f;      // High DPI for better quality
                    options.SmoothingMode = Aspose.Diagram.Saving.SmoothingMode.AntiAlias;
                    // Note: Transparent background is not directly supported for PNG export in Aspose.Diagram.

                    // Save the page as a PNG file
                    diagram.Save(outputPath, options);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}