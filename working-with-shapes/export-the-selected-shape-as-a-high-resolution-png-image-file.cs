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
        // Output folder for exported PNG images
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
                // Get the active page (first page) of the diagram
                Page page = diagram.ActivePage;

                // If there are no shapes on the page, inform the user and exit
                if (page == null || page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("No shapes are present in the diagram.");
                    return;
                }

                // Iterate over each shape on the page and export it as a high‑resolution PNG
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Build output file name using the shape ID to keep it unique
                    string outputPath = Path.Combine(outputFolder, $"shape_{shape.ID}.png");

                    try
                    {
                        // Configure high‑resolution PNG export options
                        ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                        pngOptions.Resolution = 300f; // 300 DPI for high quality

                        // Export the shape to PNG
                        shape.ToImage(outputPath, pngOptions);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
