using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output PDF file path
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new page for the triangle
                Page trianglePage = new Page();
                // Optionally set a name for the new page
                trianglePage.Name = "TrianglePage";

                // Add the new page to the diagram
                diagram.Pages.Add(trianglePage);

                // Define triangle vertices (closed polyline)
                double[] trianglePoints = new double[]
                {
                    1, 1,   // Point 1
                    5, 1,   // Point 2
                    3, 4,   // Point 3
                    1, 1    // Close back to Point 1
                };

                // Draw the triangle on the newly added page
                trianglePage.DrawPolyline(trianglePoints);

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf; // Explicitly set format
                pdfOptions.ExportHiddenPage = false;        // Do not export hidden pages
                pdfOptions.DefaultFont = "Arial";           // Fallback font

                // Save the diagram (including the new triangle page) to PDF
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}