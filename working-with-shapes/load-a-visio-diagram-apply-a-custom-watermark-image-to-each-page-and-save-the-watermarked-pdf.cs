using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Watermark image file path
        string imagePath = "watermark.png";
        // Output PDF file path
        string outputPdfPath = "output.pdf";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify watermark image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Watermark image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read watermark image bytes once
                byte[] watermarkBytes = File.ReadAllBytes(imagePath);

                // Add watermark image to each page
                foreach (Page page in diagram.Pages)
                {
                    // Create a fresh stream for each insertion
                    using (MemoryStream imgStream = new MemoryStream(watermarkBytes))
                    {
                        // Determine page dimensions (in inches)
                        double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                        double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                        // Insert the image as a shape covering the whole page
                        long shapeId = page.AddShape(0, 0, pageWidth, pageHeight, imgStream);

                        // Retrieve the inserted shape
                        Shape watermarkShape = page.Shapes.GetShape(shapeId);

                        // Send the watermark to back so it appears behind other content
                        watermarkShape.SendToBack();

                        // Make the watermark non‑selectable
                        watermarkShape.Protection.LockSelect.Value = BOOL.True;
                    }
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // High‑quality image settings
                pdfOptions.JpegQuality = 100;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                // Optional text compression
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Save the diagram as a PDF with the watermarks applied
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}