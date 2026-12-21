using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VSDX) to be exported.
        string inputPath = "input.vsdx";
        // Output JPEG file path.
        string outputPath = "output.jpg";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Configure image save options for JPEG export.
            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg);
            // Set JPEG quality (0-100). Higher value yields better quality.
            saveOptions.JpegQuality = 90;
            // Example: do not export hidden pages.
            saveOptions.ExportHiddenPage = false;

            // Save the diagram as a JPEG image using the configured options.
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}