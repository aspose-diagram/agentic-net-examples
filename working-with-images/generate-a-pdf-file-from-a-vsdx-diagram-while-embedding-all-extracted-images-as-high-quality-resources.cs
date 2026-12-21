using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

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
                // Collect all foreign (image) shapes
                List<(string fileName, byte[] data)> extractedImages = new List<(string, byte[])>();

                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Type == TypeValue.Foreign)
                        {
                            byte[] imgData = shape.ForeignData?.Value;
                            if (imgData != null && imgData.Length > 0)
                            {
                                string imgName = $"image_{extractedImages.Count + 1}.png";
                                extractedImages.Add((imgName, imgData));
                            }
                        }
                    }
                }

                // Configure PDF save options for high‑quality output
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.JpegQuality = 100;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save diagram to a memory stream as PDF
                using (MemoryStream pdfStream = new MemoryStream())
                {
                    diagram.Save(pdfStream, pdfOptions);
                    pdfStream.Position = 0;

                    // Load the PDF with Aspose.Pdf (fully qualified)
                    Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(pdfStream);

                    // Embed each extracted image as an attachment
                    foreach (var img in extractedImages)
                    {
                        using (MemoryStream imgStream = new MemoryStream(img.data))
                        {
                            Aspose.Pdf.FileSpecification fileSpec = new Aspose.Pdf.FileSpecification(imgStream, img.fileName);
                            pdfDoc.EmbeddedFiles.Add(fileSpec);
                        }
                    }

                    // Save the final PDF with embedded images
                    pdfDoc.Save(outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}