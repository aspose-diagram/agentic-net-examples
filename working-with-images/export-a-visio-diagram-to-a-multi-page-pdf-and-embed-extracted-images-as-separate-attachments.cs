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

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options for high‑quality multi‑page export
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                pdfOptions.JpegQuality = 100;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.TextCompression = Aspose.Diagram.Saving.PdfTextCompression.Flate;

                // Export the entire diagram to a PDF file
                diagram.Save(outputPdfPath, pdfOptions);

                // Open the generated PDF to embed extracted images
                Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(outputPdfPath);

                // Iterate through all pages and shapes to find embedded images
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Identify foreign (image) shapes
                        if (shape.Type == Aspose.Diagram.TypeValue.Foreign)
                        {
                            byte[] imageBytes = shape.ForeignData?.Value;
                            if (imageBytes != null && imageBytes.Length > 0)
                            {
                                // Create a memory stream for the image data
                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                {
                                    // Build a unique attachment name
                                    string attachmentName = $"Image_Page{page.ID}_Shape{shape.ID}.png";

                                    // Add the image as an embedded file attachment
                                    Aspose.Pdf.FileSpecification fileSpec = new Aspose.Pdf.FileSpecification(ms, attachmentName);
                                    pdfDoc.EmbeddedFiles.Add(fileSpec);
                                }
                            }
                        }
                    }
                }

                // Save the PDF with the embedded image attachments
                pdfDoc.Save(outputPdfPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}