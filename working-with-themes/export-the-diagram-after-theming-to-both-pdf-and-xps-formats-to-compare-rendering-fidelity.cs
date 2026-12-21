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
        // Output PDF and XPS paths
        string outputPdfPath = "output.pdf";
        string outputXpsPath = "output.xps";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // NOTE: Aspose.Diagram does not provide a direct theming API.
                // The diagram is exported as‑is, which is the closest alternative.

                // -------------------- Export to PDF --------------------
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Do not export hidden pages
                pdfOptions.ExportHiddenPage = false;
                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save the diagram as PDF
                diagram.Save(outputPdfPath, pdfOptions);
                Console.WriteLine($"Diagram exported to PDF: {outputPdfPath}");

                // -------------------- Export to XPS --------------------
                XPSSaveOptions xpsOptions = new XPSSaveOptions();
                // Do not export hidden pages
                xpsOptions.ExportHiddenPage = false;
                // Explicitly set the format tracker
                xpsOptions.SaveFormat = SaveFileFormat.Xps;

                // Save the diagram as XPS
                diagram.Save(outputXpsPath, xpsOptions);
                Console.WriteLine($"Diagram exported to XPS: {outputXpsPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}