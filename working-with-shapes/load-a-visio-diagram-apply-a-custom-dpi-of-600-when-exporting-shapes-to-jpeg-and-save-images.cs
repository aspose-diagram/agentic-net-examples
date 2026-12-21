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
                // Configure image save options for JPEG with 600 DPI
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Jpeg);
                imgOptions.Resolution = 600f;          // Set DPI (resolution)
                imgOptions.JpegQuality = 90;           // Optional: set JPEG quality
                imgOptions.ExportHiddenPage = false;   // Do not export hidden pages

                int pageIndex = 0;
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Build a unique file name for each shape
                        string shapeFileName = $"shape_page{pageIndex}_id{shape.ID}.jpg";
                        string outputPath = Path.Combine(outputFolder, shapeFileName);

                        try
                        {
                            // Export the shape to JPEG using the configured DPI
                            shape.ToImage(outputPath, imgOptions);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Failed to export shape ID {shape.ID} on page {pageIndex}: {exShape.Message}");
                        }
                    }
                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}