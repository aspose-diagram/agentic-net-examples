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

        // Output folder for PDF pages
        string outputFolder = "output";

        // Desired border thickness (line weight) for all shapes
        double lineWeight = 2.0;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                int pageIndex = 0;
                foreach (Page page in diagram.Pages)
                {
                    // Apply the custom border thickness to every shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Set the line weight (border thickness)
                        shape.Line.LineWeight.Value = lineWeight;
                    }

                    // Prepare PDF save options for the current page
                    PdfSaveOptions pdfOptions = new PdfSaveOptions();
                    pdfOptions.SaveFormat = SaveFileFormat.Pdf;   // Explicitly set the format
                    pdfOptions.PageIndex = pageIndex;            // Zero‑based page index
                    pdfOptions.PageCount = 1;                    // Export only this page

                    // Build the output PDF file name for the current page
                    string outputPdfPath = Path.Combine(outputFolder, $"page_{pageIndex + 1}.pdf");

                    // Save the current page as a PDF using the configured options
                    diagram.Save(outputPdfPath, pdfOptions);

                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}