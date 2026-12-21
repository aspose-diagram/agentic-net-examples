using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VDX files
        string inputFolder = "input";
        // Output folder for generated PDFs
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VDX files in the input folder
        string[] vdxFiles = Directory.GetFiles(inputFolder, "*.vdx");

        // Process each VDX file
        foreach (string inputPath in vdxFiles)
        {
            // Determine output PDF path
            string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".pdf";
            string outputPath = Path.Combine(outputFolder, outputFileName);

            try
            {
                // Load the Visio diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Configure custom PDF save options
                    PdfSaveOptions pdfOptions = new PdfSaveOptions();
                    pdfOptions.DefaultFont = "Arial";               // Fallback font
                    pdfOptions.ExportHiddenPage = false;            // Do not export hidden pages
                    pdfOptions.HorizontalResolution = 300;          // DPI for raster images
                    pdfOptions.VerticalResolution = 300;            // DPI for raster images
                    pdfOptions.JpegQuality = 100;                   // Maximum JPEG quality
                    pdfOptions.SplitMultiPages = false;             // Keep all pages in a single PDF

                    // Save the diagram as PDF using the configured options
                    diagram.Save(outputPath, pdfOptions);
                }

                Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during loading or saving
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}