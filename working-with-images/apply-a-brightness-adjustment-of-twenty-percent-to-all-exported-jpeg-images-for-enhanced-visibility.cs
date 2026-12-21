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
        // Output folder for JPEG images
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Configure JPEG export options with brightness adjustment
                    ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Jpeg)
                    {
                        // Export only the current page
                        PageIndex = i,
                        PageCount = 1,
                        // Increase brightness by 20%
                        ImageBrightness = 0.2f,
                        // Set JPEG quality (optional)
                        JpegQuality = 90
                    };

                    // Build output file path for the current page
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.jpg");

                    // Save the page as a JPEG image with the specified options
                    diagram.Save(outputPath, options);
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