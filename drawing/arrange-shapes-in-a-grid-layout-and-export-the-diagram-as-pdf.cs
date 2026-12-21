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

        // Load diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Grid layout parameters
                int columns = 5;                 // Number of columns in the grid
                double spacingX = 2.0;           // Horizontal spacing between shapes
                double spacingY = 1.5;           // Vertical spacing between shapes

                int shapeCounter = 0;

                // Iterate over each page and each shape to set new positions
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        int col = shapeCounter % columns;
                        int row = shapeCounter / columns;

                        // Set the shape's PinX and PinY to position it in the grid
                        shape.XForm.PinX.Value = (col + 1) * spacingX;
                        shape.XForm.PinY.Value = (row + 1) * spacingY;

                        shapeCounter++;
                    }
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.ExportHiddenPage = false; // Do not export hidden pages

                // Save the arranged diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}