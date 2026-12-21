using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output PDF file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Corporate standard margins: 0.5 inch on all sides.
                const double marginInInches = 0.5;

                // Apply margins to each page via the correct PrintProps path.
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PrintProps.PageTopMargin.Value = marginInInches;
                    page.PageSheet.PrintProps.PageBottomMargin.Value = marginInInches;
                    page.PageSheet.PrintProps.PageLeftMargin.Value = marginInInches;
                    page.PageSheet.PrintProps.PageRightMargin.Value = marginInInches;
                }

                // Configure PDF save options.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.ExportHiddenPage = false;                     // Do not export hidden pages.
                pdfOptions.TextCompression = PdfTextCompression.Flate; // Enable text compression.
                pdfOptions.HorizontalResolution = 300;                  // DPI for raster images.
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;                           // Maximum JPEG quality.
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;             // Explicitly set the format.

                // Save the diagram as a PDF with the configured margins.
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}