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
        // Output folder for PDF pages
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];

                    // Apply drop shadow to all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Set simple drop shadow type
                        shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
                        // Set shadow color to black
                        shape.Fill.ShdwForegnd.Value = "#000000";
                        // Set shadow transparency (30%)
                        shape.Fill.ShdwForegndTrans.Value = 0.3;
                    }

                    // Prepare PDF save options for the current page
                    PdfSaveOptions pdfOptions = new PdfSaveOptions
                    {
                        // Export only the current page
                        PageIndex = i,
                        PageCount = 1,
                        // Explicitly set the format tracker
                        SaveFormat = SaveFileFormat.Pdf
                    };

                    // Define output PDF file path for the page
                    string pagePdfPath = Path.Combine(outputFolder, $"page_{i + 1}.pdf");

                    // Save the current page as a PDF
                    diagram.Save(pagePdfPath, pdfOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}