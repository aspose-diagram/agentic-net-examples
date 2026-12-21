using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing SolutionXML.
        string inputPath = "input.vsdx";
        // Output thumbnail image path.
        string outputPath = "output.png";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure image save options for a low‑resolution thumbnail.
            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
            // Render only the first page.
            saveOptions.PageIndex = 0;
            saveOptions.PageCount = 1;
            // Set a low DPI resolution (e.g., 72 DPI).
            saveOptions.Resolution = 72f;
            // Optionally scale down the image further.
            saveOptions.Scale = 0.2f;

            // Save the rendered thumbnail.
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}