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
                // Define a custom color palette (hex strings)
                string[] palette = new string[]
                {
                    "#FF5733", // reddish
                    "#33FF57", // greenish
                    "#3357FF", // bluish
                    "#F1C40F", // yellow
                    "#9B59B6", // purple
                    "#E67E22"  // orange
                };

                int colorIndex = 0;

                // Iterate through all pages and shapes to apply colors
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape has a fill pattern (solid)
                        shape.Fill.FillPattern.Value = 1; // Solid fill

                        // Apply fill foreground color from palette
                        shape.Fill.FillForegnd.Value = palette[colorIndex];

                        // Apply line color from the same palette
                        shape.Line.LineColor.Value = palette[colorIndex];

                        // Move to next color in the palette (cycle)
                        colorIndex = (colorIndex + 1) % palette.Length;
                    }
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;          // Explicitly set format
                pdfOptions.ExportHiddenPage = false;                // Do not export hidden pages
                pdfOptions.HorizontalResolution = 300;              // DPI settings
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;                       // Max quality for raster images

                // Save the diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram successfully saved to PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}