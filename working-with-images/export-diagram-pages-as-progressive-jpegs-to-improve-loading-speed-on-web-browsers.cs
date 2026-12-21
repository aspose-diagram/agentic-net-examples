using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output folder for JPEG pages.
        string outputFolder = "output";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram.
                int pageIndex = 0;
                foreach (Page page in diagram.Pages)
                {
                    // Configure JPEG export options for the current page.
                    ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Jpeg);
                    saveOptions.JpegQuality = 90;               // Set JPEG quality (0-100).
                    saveOptions.PageIndex = pageIndex;          // Export only this page.
                    saveOptions.PageCount = 1;                  // Single page per file.

                    // Build the output file name.
                    string outputPath = Path.Combine(outputFolder, $"page_{pageIndex + 1}.jpg");

                    // Save the page as a JPEG image.
                    diagram.Save(outputPath, saveOptions);

                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}