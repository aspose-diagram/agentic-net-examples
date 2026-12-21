using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VSDX) and output PNG file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.png";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure image save options with a custom resolution (e.g., 300 DPI)
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                saveOptions.Resolution = 300f; // Set DPI resolution

                // Optional: export all pages (if the diagram has multiple pages)
                saveOptions.PageIndex = 0;
                saveOptions.PageCount = diagram.Pages.Count;

                // Save the diagram to PNG using the configured options
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}