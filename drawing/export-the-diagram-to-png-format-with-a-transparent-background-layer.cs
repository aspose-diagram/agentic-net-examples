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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages to find background pages
                foreach (Page page in diagram.Pages)
                {
                    // Check if the page is a background page
                    if (page.Background.Equals(BOOL.True))
                    {
                        // Set full transparency for each shape on the background page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Make foreground fill fully transparent
                            shape.Fill.FillForegndTrans.Value = 1.0;
                            // Make background fill fully transparent
                            shape.Fill.FillBkgndTrans.Value = 1.0;
                        }
                    }
                }

                // Configure PNG export options
                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Do not export hidden pages
                pngOptions.ExportHiddenPage = false;

                // Save the diagram as PNG with transparent background
                diagram.Save(outputPath, pngOptions);
            }

            Console.WriteLine($"Diagram exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}
