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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create an output folder named with the current date (yyyyMMdd)
        string outputFolder = $"output_{DateTime.Now:yyyyMMdd}";
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Configure high‑resolution TIFF save options
                        ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Tiff);
                        // Set DPI resolution (applies to both horizontal and vertical)
                        saveOptions.Resolution = 300f;
                        // Optional: use LZW compression for TIFF
                        saveOptions.TiffCompression = TiffCompression.Lzw;

                        // Build a unique file name for each shape
                        string shapeFileName = $"Shape_Page{page.ID}_Shape{shape.ID}.tiff";
                        string shapeOutputPath = Path.Combine(outputFolder, shapeFileName);

                        // Export the shape to a TIFF image
                        shape.ToImage(shapeOutputPath, saveOptions);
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