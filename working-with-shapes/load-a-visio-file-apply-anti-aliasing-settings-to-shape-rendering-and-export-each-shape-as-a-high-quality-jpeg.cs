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
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output folder for JPEG files
        string outputFolder = "output";
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the Visio diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                for (int pageIdx = 0; pageIdx < diagram.Pages.Count; pageIdx++)
                {
                    Page page = diagram.Pages[pageIdx];

                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        try
                        {
                            // Configure high‑quality JPEG save options with anti‑aliasing‑like settings
                            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg)
                            {
                                JpegQuality = 100,
                                InterpolationMode = InterpolationMode.HighQualityBicubic,
                                CompositingQuality = CompositingQuality.HighQuality,
                                PixelOffsetMode = PixelOffsetMode.HighQuality
                            };

                            // Build a unique file name for each shape
                            string shapeFileName = $"shape_page{pageIdx + 1}_id{shape.ID}.jpg";
                            string shapeOutputPath = Path.Combine(outputFolder, shapeFileName);

                            // Export the shape to JPEG using the configured options
                            shape.ToImage(shapeOutputPath, saveOptions);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Error exporting shape ID {shape.ID}: {exShape.Message}");
                        }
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