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
        // Output PDF file
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Store page orientation information (true = landscape, false = portrait)
        bool[] diagramOrientations = new bool[diagram.Pages.Count];
        for (int i = 0; i < diagram.Pages.Count; i++)
        {
            var page = diagram.Pages[i];
            double width = page.PageSheet.PageProps.PageWidth.Value;
            double height = page.PageSheet.PageProps.PageHeight.Value;
            diagramOrientations[i] = width > height; // true if landscape
        }

        // Prepare PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();
        pdfOptions.ExportHiddenPage = false;
        // Ensure the options know the target format
        pdfOptions.SaveFormat = SaveFileFormat.Pdf;

        try
        {
            // Save diagram as PDF
            diagram.Save(outputPdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save PDF: {ex.Message}");
            return;
        }

        // Verify the PDF was created
        if (!File.Exists(outputPdfPath))
        {
            Console.Error.WriteLine($"PDF file was not created: {outputPdfPath}");
            return;
        }

        // Load the generated PDF using Aspose.Pdf (fully qualified to avoid namespace clash)
        Aspose.Pdf.Document pdfDocument;
        try
        {
            pdfDocument = new Aspose.Pdf.Document(outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load PDF: {ex.Message}");
            return;
        }

        // Validate orientation for each page
        bool allMatch = true;
        int pageCount = Math.Min(diagram.Pages.Count, pdfDocument.Pages.Count);
        for (int i = 1; i <= pageCount; i++) // Aspose.Pdf pages are 1‑based
        {
            // Diagram orientation
            bool diagramIsLandscape = diagramOrientations[i - 1];

            // PDF page dimensions
            Aspose.Pdf.Page pdfPage = pdfDocument.Pages[i];
            double pdfWidth = pdfPage.PageInfo.Width;
            double pdfHeight = pdfPage.PageInfo.Height;
            bool pdfIsLandscape = pdfWidth > pdfHeight;

            if (diagramIsLandscape != pdfIsLandscape)
            {
                allMatch = false;
                string diagramOri = diagramIsLandscape ? "Landscape" : "Portrait";
                string pdfOri = pdfIsLandscape ? "Landscape" : "Portrait";
                Console.Error.WriteLine($"Orientation mismatch on page {i}: Diagram {diagramOri} vs PDF {pdfOri}");
            }
        }

        if (allMatch)
        {
            Console.WriteLine("All pages orientation match between Visio and PDF.");
        }
        else
        {
            throw new Exception("Page orientation validation failed.");
        }
    }
}