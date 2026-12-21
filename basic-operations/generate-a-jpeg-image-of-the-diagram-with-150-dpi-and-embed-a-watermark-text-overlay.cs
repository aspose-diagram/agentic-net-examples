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
        // Output JPEG file
        string outputPath = "output.jpg";

        // Verify the input file exists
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
                // Add a watermark text shape to each page
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Position the watermark at the top‑left corner (0,0)
                    double pinX = 0;
                    double pinY = 0;

                    // Add the watermark text shape covering the whole page
                    // Font size is specified in inches (e.g., 0.5 inches ≈ 36 points)
                    page.AddText(pinX, pinY, pageWidth, pageHeight,
                                 "Sample Watermark", "Arial", "#CCCCCC", 0.5);
                }

                // Configure image save options for JPEG with 150 DPI
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg);
                saveOptions.Resolution = 150f;          // Set DPI
                saveOptions.JpegQuality = 90;           // Quality (0‑100)
                saveOptions.ExportHiddenPage = false;   // Do not export hidden pages

                // Save the diagram as a JPEG image
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Diagram exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}