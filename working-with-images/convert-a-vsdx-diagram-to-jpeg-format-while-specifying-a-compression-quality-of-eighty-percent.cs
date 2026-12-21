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
        string outputPath = "output.jpg";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set up image save options for JPEG format with 80% quality.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg);
                saveOptions.JpegQuality = 80;

                // Save the diagram as a JPEG image.
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Diagram successfully converted to JPEG: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}