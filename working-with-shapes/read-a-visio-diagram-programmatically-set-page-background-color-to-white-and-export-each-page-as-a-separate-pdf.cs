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

        // Add a white background rectangle to each page
        for (int i = 0; i < diagram.Pages.Count; i++)
        {
            Page page = diagram.Pages[i];
            try
            {
                // Retrieve page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Center position for the rectangle (PinX, PinY)
                double pinX = pageWidth / 2.0;
                double pinY = pageHeight / 2.0;

                // Add a rectangle shape using the built‑in "Rectangle" master
                long shapeId = page.AddShape(pinX, pinY, "Rectangle", false);
                Shape bgShape = page.Shapes.GetShape(shapeId);

                // Set the rectangle size to cover the whole page
                bgShape.XForm.Width.Value = pageWidth;
                bgShape.XForm.Height.Value = pageHeight;

                // Configure solid white fill
                bgShape.Fill.FillPattern.Value = 1; // Solid fill
                bgShape.Fill.FillForegnd.Value = "#FFFFFF";

                // Remove outline
                bgShape.Line.LinePattern.Value = LinePatternValue.None;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to set background on page {i + 1}: {ex.Message}");
                // Continue processing other pages
            }
        }

        // Export each page as a separate PDF
        for (int i = 0; i < diagram.Pages.Count; i++)
        {
            string outputPath = $"page_{i + 1}.pdf";
            try
            {
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                pdfOptions.PageIndex = i;
                pdfOptions.PageCount = 1;
                pdfOptions.ExportHiddenPage = false;

                diagram.Save(outputPath, pdfOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to export page {i + 1} to PDF: {ex.Message}");
                // Continue with next page
            }
        }
    }
}