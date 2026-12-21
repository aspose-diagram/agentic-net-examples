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
        // Folder to store exported JPEG pages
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Retrieve the current page
                    Page page = diagram.Pages[i];

                    // Determine page complexity by counting shapes (excluding deleted shapes)
                    int shapeCount = 0;
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Del == BOOL.False)
                        {
                            shapeCount++;
                        }
                    }

                    // Set JPEG quality based on complexity
                    int jpegQuality = shapeCount > 100 ? 70 : 95;

                    // Configure image save options for JPEG
                    ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg);
                    saveOptions.JpegQuality = jpegQuality;
                    saveOptions.PageIndex = i;          // Export only this page
                    saveOptions.PageCount = 1;
                    saveOptions.ExportHiddenPage = false; // Do not export hidden pages (bool, not BOOL)

                    // Build output file path
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.jpg");

                    try
                    {
                        // Save the current page as JPEG
                        diagram.Save(outputPath, saveOptions);
                        Console.WriteLine($"Exported page {i + 1} to {outputPath} with JPEG quality {jpegQuality}.");
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error exporting page {i + 1}: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to process diagram: {ex.Message}");
        }
    }
}
