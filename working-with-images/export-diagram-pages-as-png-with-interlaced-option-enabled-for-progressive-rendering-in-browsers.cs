using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output folder for PNG files
        string outputFolder = "output";
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Prepare PNG save options for the current page
                    ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    pngOptions.PageIndex = i;   // Export only this page
                    pngOptions.PageCount = 1;

                    // NOTE: Aspose.Diagram does not support an interlaced PNG option.
                    // The export will produce standard PNG files suitable for browsers,
                    // but progressive/interlaced rendering cannot be enabled via the API.

                    // Build the output file path (e.g., output/page_1.png)
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");

                    // Save the current page as PNG
                    diagram.Save(outputPath, pngOptions);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}