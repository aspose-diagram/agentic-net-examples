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
        // Output PDF file path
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
                // Define the desired background color (hex string)
                const string backgroundHex = "#ADD8E6"; // Light blue

                // Iterate over all pages to add a full‑page background rectangle
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Convert dimensions to points (Visio uses inches; shape size expects inches)
                    // Position the rectangle at the origin (0,0)
                    double pinX = 0;
                    double pinY = 0;
                    double width = pageWidth;
                    double height = pageHeight;

                    // Add a rectangle shape using the built‑in "Rectangle" master
                    long shapeId = page.AddShape(pinX, pinY, width, height, "Rectangle");
                    Shape bgShape = page.Shapes.GetShape(shapeId);

                    // Set solid fill pattern
                    bgShape.Fill.FillPattern.Value = 1;
                    // Set fill foreground color
                    bgShape.Fill.FillForegnd.Value = backgroundHex;
                    // Send the shape to back so it appears behind other content
                    bgShape.SendToBack();
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Optional: compress text streams
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Save the diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram saved as PDF to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}