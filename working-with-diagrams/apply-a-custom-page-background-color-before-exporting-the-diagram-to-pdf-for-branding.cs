using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output PDF file.
        string outputPdfPath = "output.pdf";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define the desired background color (hex format).
                string backgroundHexColor = "#FFCC00"; // Example branding color.

                // Iterate over each page to add a full‑page background rectangle.
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions.
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Draw a rectangle that covers the entire page.
                    // The rectangle is positioned at (0,0) with the page's width and height.
                    long rectShapeId = page.DrawRectangle(0, 0, pageWidth, pageHeight);

                    // Retrieve the shape object.
                    Shape backgroundShape = page.Shapes.GetShape(rectShapeId);

                    // Set solid fill pattern.
                    backgroundShape.Fill.FillPattern.Value = 1; // Solid fill.
                    // Apply the branding color.
                    backgroundShape.Fill.FillForegnd.Value = backgroundHexColor;

                    // Send the rectangle to the back so other content appears on top.
                    backgroundShape.SendToBack();
                }

                // Configure PDF save options.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the format (required when mixing namespaces).
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Example: set high resolution for raster content.
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                // Example: enable text compression to reduce file size.
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Save the diagram as PDF with the custom background.
                diagram.Save(outputPdfPath, pdfOptions);
            }

            Console.WriteLine($"Diagram exported successfully to {outputPdfPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}