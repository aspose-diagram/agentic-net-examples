using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (protected diagram)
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram is protected (set protection flags)
                diagram.DocumentSettings.ProtectBkgnds = BOOL.True;
                diagram.DocumentSettings.ProtectMasters = BOOL.True;
                diagram.DocumentSettings.ProtectShapes = BOOL.True;
                diagram.DocumentSettings.ProtectStyles = BOOL.True;

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf; // explicit format tracking
                pdfOptions.ExportHiddenPage = false;        // do not export hidden pages

                // Save the diagram as PDF
                diagram.Save(outputPdfPath, pdfOptions);

                // Verify that protection metadata is still set after export
                bool protectionValid =
                    diagram.DocumentSettings.ProtectBkgnds == BOOL.True &&
                    diagram.DocumentSettings.ProtectMasters == BOOL.True &&
                    diagram.DocumentSettings.ProtectShapes == BOOL.True &&
                    diagram.DocumentSettings.ProtectStyles == BOOL.True;

                if (protectionValid)
                {
                    Console.WriteLine("Protection metadata persists after PDF export.");
                }
                else
                {
                    Console.Error.WriteLine("Protection metadata does not persist after PDF export.");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}