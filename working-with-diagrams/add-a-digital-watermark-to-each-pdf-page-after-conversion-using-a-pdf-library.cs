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
        // Intermediate PDF after conversion
        string outputPdfPath = "output.pdf";
        // Final PDF with watermark
        string watermarkedPdfPath = "output_watermarked.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load Visio diagram and convert to PDF
            using (Aspose.Diagram.Diagram diagram = new Aspose.Diagram.Diagram(inputPath))
            {
                // Configure PDF save options
                Aspose.Diagram.Saving.PdfSaveOptions pdfOptions = new Aspose.Diagram.Saving.PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Save the diagram as PDF
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during Visio to PDF conversion: {ex.Message}");
            return;
        }

        try
        {
            // Load the generated PDF
            Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(outputPdfPath);

            // Iterate through each page and add a watermark
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Aspose.Pdf.Page page = pdfDoc.Pages[i];

                // Create a text fragment for the watermark
                Aspose.Pdf.Text.TextFragment watermark = new Aspose.Pdf.Text.TextFragment("CONFIDENTIAL");

                // Set font properties
                watermark.TextState.FontSize = 72;
                watermark.TextState.Font = Aspose.Pdf.Text.FontRepository.FindFont("Arial");
                watermark.TextState.FontStyle = Aspose.Pdf.Text.FontStyles.Bold;

                // Set color (light gray) using normalized RGB values
                watermark.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(0.78, 0.78, 0.78);

                // Rotate the watermark
                watermark.TextState.Rotation = (float)45;

                // Position the watermark at the center of the page
                double centerX = page.PageInfo.Width / 2;
                double centerY = page.PageInfo.Height / 2;
                watermark.Position = new Aspose.Pdf.Text.Position(centerX, centerY);

                // Add the watermark to the page
                page.Paragraphs.Add(watermark);
            }

            // Save the watermarked PDF
            pdfDoc.Save(watermarkedPdfPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error adding watermark to PDF: {ex.Message}");
            return;
        }

        Console.WriteLine("Watermarked PDF created successfully.");
    }
}