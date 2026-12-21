using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output PDF path
        string outputPdfPath = "output.pdf";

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
                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Export hidden pages flag (example setting)
                pdfOptions.ExportHiddenPage = false;
                // Set high resolution for raster images inside PDF
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;
                // Enable text compression to reduce file size
                pdfOptions.TextCompression = PdfTextCompression.Flate;
                // Assign a page saving callback to inspect each page during export
                pdfOptions.PageSavingCallback = new PageInspectionCallback();

                // Save the diagram as PDF using the configured options
                diagram.Save(outputPdfPath, pdfOptions);
            }

            Console.WriteLine($"Diagram exported successfully to PDF: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }

    // Implementation of IPageSavingCallback to inspect page saving events
    private class PageInspectionCallback : IPageSavingCallback
    {
        // Called before a page starts saving
        public void PageStartSaving(PageStartSavingArgs args)
        {
            Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}");
        }

        // Called after a page has been saved
        public void PageEndSaving(PageEndSavingArgs args)
        {
            Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}");
            // Example: continue processing all pages (no early termination)
            // args.HasMorePages = false; // Uncomment to stop after first page
        }
    }
}