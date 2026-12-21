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
        // Output multi‑page TIFF file
        string outputPath = "output.tiff";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure image save options for multi‑page TIFF with LZW compression
                ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Tiff);
                options.TiffCompression = TiffCompression.Lzw;
                options.PageIndex = 0;                              // Start from first page
                options.PageCount = diagram.Pages.Count;            // Export all pages

                // Save the diagram as a multi‑page TIFF
                diagram.Save(outputPath, options);
            }

            Console.WriteLine($"Diagram successfully exported to TIFF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}