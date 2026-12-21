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
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options with a page-saving callback for progress reporting
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new PdfPageSavingCallback();

            // Save the diagram to PDF while reporting progress
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during conversion
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Custom callback implementation to display real‑time conversion progress
class PdfPageSavingCallback : IPageSavingCallback
{
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // Report the start of a page save operation
        Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}");
    }

    public void PageEndSaving(PageEndSavingArgs args)
    {
        // Report the completion of a page save operation
        Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}");
    }
}