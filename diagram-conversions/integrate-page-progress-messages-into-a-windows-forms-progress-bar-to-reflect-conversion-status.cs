using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class PdfProgressCallback : IPageSavingCallback
{
    // Called before a page starts saving.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // Display start message with page index.
        Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}...");
    }

    // Called after a page has been saved.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // Calculate and display progress percentage.
        int percent = (int)((args.PageIndex + 1) * 100.0 / args.PageCount);
        Console.WriteLine($"Finished page {args.PageIndex + 1}. Progress: {percent}%");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output PDF file.
        string outputPath = "output.pdf";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options with a progress callback.
                var pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSavingCallback = new PdfProgressCallback();

                // Save the diagram to PDF, invoking the callback for each page.
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}