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

            // Iterate through all pages to locate the 'Confidential' layer
            foreach (Page page in diagram.Pages)
            {
                // Access the layer collection via the page sheet
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    // Compare layer name using the .Value property
                    if (layer.Name.Value == "Confidential")
                    {
                        // Set print visibility to false
                        layer.Print.Value = BOOL.False;
                    }
                }
            }

            // Configure PDF save options (print‑ready defaults)
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;

            // Save the diagram as a PDF
            diagram.Save(outputPdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}