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
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a stylesheet for light gray background
            StyleSheet bgStyle = new StyleSheet();
            bgStyle.ID = diagram.StyleSheets.Count + 1;
            // Set solid fill pattern
            bgStyle.Fill.FillPattern.Value = 1;
            // Set light gray color (hex)
            bgStyle.Fill.FillForegnd.Value = "#D3D3D3";

            // Add the stylesheet to the diagram
            diagram.StyleSheets.Add(bgStyle);

            // Apply the background style to each page
            foreach (Page page in diagram.Pages)
            {
                page.ApplyStyle(bgStyle.ID, bgStyle.ID, bgStyle.ID);
            }

            // Configure PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;
            pdfOptions.TextCompression = PdfTextCompression.Flate;

            // Save the diagram as PDF
            diagram.Save(outputPdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}