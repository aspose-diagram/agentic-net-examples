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
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages to add a title based on page width
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Calculate font size as a proportion of page width (e.g., 5%)
                double fontSize = pageWidth * 0.05;

                // Define title text
                string titleText = "Page Title";

                // Define text box dimensions: full page width, 10% of page height
                double textBoxWidth = pageWidth;
                double textBoxHeight = pageHeight * 0.10;

                // Position the text box at the top of the page
                double pinX = 0.0;
                double pinY = pageHeight - textBoxHeight; // top margin

                // Add the title text shape with calculated font size
                page.AddText(pinX, pinY, textBoxWidth, textBoxHeight, titleText, "Arial", "#000000", fontSize);
            }

            // Configure PDF save options (default settings)
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Save the diagram as PDF
            diagram.Save(outputPdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}