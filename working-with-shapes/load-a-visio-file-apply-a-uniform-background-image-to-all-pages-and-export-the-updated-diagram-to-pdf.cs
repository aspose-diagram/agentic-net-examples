using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, background image, and output PDF file
        string inputPath = "input.vsdx";
        string imagePath = "background.png";
        string outputPath = "output.pdf";

        // Verify that the input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Add the background image to each page
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate the center point for the shape
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;

                    // Open the image file as a stream
                    using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        // Insert a shape that spans the whole page using the image stream
                        long shapeId = page.AddShape(pinX, pinY, pageWidth, pageHeight, imgStream);
                        Shape backgroundShape = page.Shapes.GetShape(shapeId);

                        // Send the image shape to the back so it appears behind other content
                        backgroundShape.SendToBack();

                        // Make the background shape non‑selectable
                        backgroundShape.Protection.LockSelect.Value = BOOL.True;
                    }
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                pdfOptions.ExportHiddenPage = false;
                pdfOptions.TextCompression = PdfTextCompression.Flate;
                pdfOptions.JpegQuality = 100;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;

                // Export the updated diagram to PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}