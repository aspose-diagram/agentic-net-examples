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
        // Output PDF file with embedded page dimension metadata in header
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Perform export with metadata
        ExportDiagramWithPageMetadata(inputPath, outputPath);
    }

    /// <summary>
    /// Loads a Visio diagram, embeds page width/height information into the header,
    /// and saves the diagram as a PDF.
    /// </summary>
    static void ExportDiagramWithPageMetadata(string inputPath, string outputPath)
    {
        try
        {
            // Load the diagram from the specified file
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page to extract dimensions from
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Retrieve dimensions of the first page (in inches)
            Page firstPage = diagram.Pages[0];
            double pageWidth = firstPage.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = firstPage.PageSheet.PageProps.PageHeight.Value;

            // Compose header text with page dimension metadata
            string headerText = $"Page Size: {pageWidth:F2} in × {pageHeight:F2} in";

            // Set the header (centered) for the diagram
            diagram.HeaderFooter.HeaderCenter = headerText;

            // Configure PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.ExportHiddenPage = false;                     // Do not export hidden pages
            pdfOptions.TextCompression = PdfTextCompression.Flate;   // Enable text compression
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;              // Explicitly set format

            // Save the diagram as PDF with the configured options
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}