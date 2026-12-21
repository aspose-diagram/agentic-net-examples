using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths
        string inputPath = "input.vsdx";
        string logoPath = "logo.png";
        string outputPath = "output.png";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify logo image file exists
        if (!File.Exists(logoPath))
        {
            Console.Error.WriteLine($"Logo file does not exist: {logoPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read logo image bytes once
                byte[] logoBytes = File.ReadAllBytes(logoPath);

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Replace foreign (image) shapes with the logo
                        if (shape.Type == TypeValue.Foreign)
                        {
                            shape.ForeignData.Value = logoBytes;
                        }
                    }
                }

                // Configure high‑resolution PNG export options
                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                pngOptions.Resolution = 300f; // DPI for both dimensions
                pngOptions.PageIndex = 0;     // Export first page (change as needed)
                pngOptions.PageCount = 1;     // Export a single page

                // Save the diagram as a high‑resolution PNG
                diagram.Save(outputPath, pngOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}