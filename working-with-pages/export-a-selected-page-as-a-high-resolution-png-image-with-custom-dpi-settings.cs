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
        // Output PNG file path
        string outputPath = "output.png";
        // Index of the page to export (zero‑based)
        int pageIndex = 0;
        // Desired DPI (dots per inch) for the exported image
        int dpi = 300;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure image save options for PNG with custom DPI
            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
            saveOptions.PageIndex = pageIndex;   // Export only the selected page
            saveOptions.PageCount = 1;           // Export a single page
            saveOptions.Resolution = (float)dpi; // Set horizontal and vertical DPI

            // Save the selected page as a high‑resolution PNG image
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}