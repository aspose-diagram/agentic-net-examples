using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output folder for TIFF images
        string outputFolder = "output";
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page and export as a high‑resolution TIFF
                int pageIndex = 0;
                foreach (Page page in diagram.Pages)
                {
                    // Configure image save options for TIFF
                    ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Tiff);
                    options.PageIndex = pageIndex;   // Export only the current page
                    options.PageCount = 1;
                    options.Resolution = 300f;       // High‑resolution DPI
                    options.TiffCompression = TiffCompression.Lzw; // LZW compression

                    // Build output file name
                    string outputPath = Path.Combine(outputFolder, $"page_{pageIndex + 1}.tiff");

                    // Save the page as TIFF
                    diagram.Save(outputPath, options);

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