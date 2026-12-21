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
        // Output folder for cached thumbnails
        string outputFolder = "cache";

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        try
                        {
                            // Prepare thumbnail file name
                            string thumbPath = Path.Combine(outputFolder, $"shape_{page.ID}_{shape.ID}.png");

                            // Configure image save options for a 64×64 PNG thumbnail
                            ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                            imgOptions.PageSize = new PageSize(64f, 64f);

                            // Export the shape to an image file
                            shape.ToImage(thumbPath, imgOptions);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Failed to export shape ID {shape.ID} on page ID {page.ID}: {exShape.Message}");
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