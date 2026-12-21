using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Printing;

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

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set orientation of all pages to Landscape
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                }

                // Prepare PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save the diagram as PDF
                diagram.Save(outputPdfPath, pdfOptions);
            }

            // Verify the PDF page dimensions reflect landscape orientation
            Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(outputPdfPath);
            // Aspose.Pdf pages are 1‑based
            Aspose.Pdf.Page pdfPage = pdfDoc.Pages[1];
            double width = pdfPage.PageInfo.Width;
            double height = pdfPage.PageInfo.Height;

            if (width <= height)
            {
                Console.Error.WriteLine("PDF page is not landscape as expected.");
            }
            else
            {
                Console.WriteLine("PDF page orientation verified as landscape.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}