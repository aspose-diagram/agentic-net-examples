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
        // Output PNG file path
        string outputPath = "output.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages to find background pages
            foreach (Page page in diagram.Pages)
            {
                // Check if the page is a background page
                if (page.Background == BOOL.True)
                {
                    // Iterate through all shapes on the background page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify foreign (image) shapes
                        if (shape.Type == TypeValue.Foreign && shape.Image != null)
                        {
                            // Apply blur filter (e.g., 25% blur)
                            shape.Image.Blur.Value = 0.25;
                        }
                    }
                }
            }

            // Configure PNG export options
            ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
            // Export the entire diagram (first page) to PNG
            diagram.Save(outputPath, pngOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}