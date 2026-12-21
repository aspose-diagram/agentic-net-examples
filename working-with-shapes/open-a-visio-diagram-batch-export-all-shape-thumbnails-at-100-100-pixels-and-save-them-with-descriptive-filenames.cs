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
        // Output folder for thumbnails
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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        try
                        {
                            // Build a safe, descriptive filename for the thumbnail
                            string safeName = SanitizeFileName(shape.NameU);
                            string fileName = $"Page{page.ID}_Shape{shape.ID}_{safeName}.png";
                            string outputPath = Path.Combine(outputFolder, fileName);

                            // Configure image export options: PNG format, 100x100 pixels
                            ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Png);
                            options.ExportHiddenPage = false;                     // plain bool
                            options.PageSize = new PageSize(100f, 100f);          // 100 × 100 pixels

                            // Export the shape thumbnail to the specified file
                            shape.ToImage(outputPath, options);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Failed to export shape ID {shape.ID} on page {page.ID}: {exShape.Message}");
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

    // Helper method to replace invalid filename characters with underscores
    private static string SanitizeFileName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return "Unnamed";

        foreach (char c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }

        // Replace spaces with underscores for readability
        name = name.Replace(' ', '_');
        return name;
    }
}