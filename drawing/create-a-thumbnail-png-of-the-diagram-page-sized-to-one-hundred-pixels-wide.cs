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
        // Output thumbnail PNG file
        string outputPath = "thumbnail.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Retrieve page width in inches
                double pageWidthInches = page.PageSheet.PageProps.PageWidth.Value;

                // Assume default DPI of 96 for Visio rendering
                const double dpi = 96.0;

                // Calculate original pixel width of the page
                double originalPixelWidth = pageWidthInches * dpi;

                // Desired thumbnail width in pixels
                const double targetWidthPixels = 100.0;

                // Compute scaling factor
                float scale = (float)(targetWidthPixels / originalPixelWidth);

                // Configure image save options for PNG thumbnail
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                saveOptions.Scale = scale;               // Set scaling to achieve target width
                saveOptions.PageIndex = 0;                // Export only the first page
                saveOptions.PageCount = 1;                // Single-page export

                // Save the thumbnail PNG
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Thumbnail saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}