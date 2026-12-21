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
        // Output HTML file
        string outputHtmlPath = "output.html";
        // Output PDF file (snapshot of the HTML)
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Export the entire diagram to a single HTML file
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                diagram.Save(outputHtmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram to HTML conversion: {ex.Message}");
            return;
        }

        try
        {
            // Load the generated HTML using Aspose.Pdf and save as PDF
            // Fully qualified types are used to avoid namespace conflicts
            Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(outputHtmlPath);
            pdfDoc.Save(outputPdfPath, Aspose.Pdf.SaveFormat.Pdf);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML to PDF conversion: {ex.Message}");
            return;
        }

        Console.WriteLine("Conversion completed successfully.");
    }
}