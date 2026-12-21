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

        // Output folder for thumbnails
        string outputFolder = "thumbnails";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        Diagram diagram = null;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        try
        {
            // Iterate through each page and generate a thumbnail
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Construct thumbnail file name
                string thumbPath = Path.Combine(outputFolder, $"page_{i + 1}.png");

                // Configure image save options for thumbnail generation
                ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Png)
                {
                    PageIndex = i,          // Export only the current page
                    PageCount = 1,
                    Scale = 0.2f            // Downscale to create a thumbnail
                };

                // Save the page as a PNG thumbnail
                diagram.Save(thumbPath, options);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error generating thumbnails: {ex.Message}");
        }
    }
}