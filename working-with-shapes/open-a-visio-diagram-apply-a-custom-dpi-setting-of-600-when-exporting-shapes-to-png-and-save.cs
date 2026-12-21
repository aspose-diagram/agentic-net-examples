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
            // Load the Visio diagram from the input file inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure image export options with a custom DPI of 600.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Set the resolution (DPI) for the exported image.
                saveOptions.Resolution = 600f;
                // Do not export hidden pages.
                saveOptions.ExportHiddenPage = false;

                // Save the diagram as a PNG image using the configured options.
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}