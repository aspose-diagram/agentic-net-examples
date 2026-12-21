using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PDF file path
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the first page (most diagrams have at least one page)
            Page page = diagram.Pages[0];

            // ------------------------------------------------------------
            // Configure page orientation for optimal printing
            // Landscape orientation is often preferred for wide diagrams
            // ------------------------------------------------------------
            page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;

            // ------------------------------------------------------------
            // Set scaling factors to control the size of the printed output
            // 0.75 means 75% of the original size (adjust as needed per printer)
            // ------------------------------------------------------------
            page.PageSheet.PrintProps.ScaleX.Value = 0.75;
            page.PageSheet.PrintProps.ScaleY.Value = 0.75;

            // ------------------------------------------------------------
            // Enable "Fit to Sheet" to ensure the diagram fits within the printable area
            // This forces the diagram to be scaled to fit the defined number of pages
            // ------------------------------------------------------------
            page.PageSheet.PrintProps.OnPage.Value = BOOL.True;
            page.PageSheet.PrintProps.PagesX.Value = 1; // Fit across 1 page horizontally
            page.PageSheet.PrintProps.PagesY.Value = 1; // Fit down 1 page vertically

            // ------------------------------------------------------------
            // Set printer margins (values are in inches)
            // Adjust margins based on printer capabilities for best edge-to-edge printing
            // ------------------------------------------------------------
            page.PageSheet.PrintProps.PageLeftMargin.Value = 0.25;
            page.PageSheet.PrintProps.PageRightMargin.Value = 0.25;
            page.PageSheet.PrintProps.PageTopMargin.Value = 0.25;
            page.PageSheet.PrintProps.PageBottomMargin.Value = 0.25;

            // ------------------------------------------------------------
            // Prepare PDF save options with high resolution for print quality
            // 300 DPI is a common standard for high-quality prints
            // ------------------------------------------------------------
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;
            pdfOptions.HorizontalResolution = 300;
            pdfOptions.VerticalResolution = 300;
            pdfOptions.JpegQuality = 100;
            pdfOptions.TextCompression = PdfTextCompression.Flate;
            pdfOptions.ExportHiddenPage = false; // Do not export hidden pages unless required

            // Save the configured diagram as a PDF
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}