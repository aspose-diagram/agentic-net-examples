using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio stencil file
        string inputPath = "input.vst";

        // Output folder for thumbnail images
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

        try
        {
            // Load the Visio stencil
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the stencil
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Retrieve the current page
                Page page = diagram.Pages[i];

                // Get page dimensions in inches
                double pageWidthInches = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeightInches = page.PageSheet.PageProps.PageHeight.Value;

                // Assume default DPI of 96 for image rendering
                const double dpi = 96.0;
                double widthPixels = pageWidthInches * dpi;
                double heightPixels = pageHeightInches * dpi;

                // Determine scaling factor to fit within 100 pixels max dimension
                double maxDimension = Math.Max(widthPixels, heightPixels);
                double scaleFactor = maxDimension > 0 ? 100.0 / maxDimension : 1.0;
                if (scaleFactor > 1.0) scaleFactor = 1.0; // Do not upscale

                // Configure image save options for PNG thumbnail
                ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Png);
                options.PageIndex = i;          // Export only the current page
                options.PageCount = 1;
                options.Scale = (float)scaleFactor; // Apply scaling to meet max size

                // Build output file path
                string outputPath = Path.Combine(outputFolder, $"thumbnail_page_{i + 1}.png");

                try
                {
                    // Save the thumbnail image
                    diagram.Save(outputPath, options);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to save thumbnail for page {i + 1}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}