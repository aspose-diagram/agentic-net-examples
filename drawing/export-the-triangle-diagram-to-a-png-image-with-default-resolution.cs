using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram containing the triangle.
        string inputPath = "input.vsdx";
        // Output PNG image path.
        string outputPath = "output.png";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create image save options for PNG format with default settings.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);

                // Export the entire diagram to a PNG image.
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Diagram exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}