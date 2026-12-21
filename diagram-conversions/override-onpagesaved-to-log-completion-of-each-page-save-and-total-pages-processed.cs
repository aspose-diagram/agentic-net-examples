using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class PdfPageSavingLogger : IPageSavingCallback
{
    private int _pagesProcessed = 0;

    // Called before a page starts saving (optional logging)
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // No action needed for start event in this example
    }

    // Called after a page has been saved
    public void PageEndSaving(PageEndSavingArgs args)
    {
        _pagesProcessed++;
        Console.WriteLine($"Completed saving page {args.PageIndex + 1} of {args.PageCount}");
    }

    // Expose the total count after saving completes
    public int PagesProcessed => _pagesProcessed;
}

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create PDF save options and assign the custom callback
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;
            PdfPageSavingLogger logger = new PdfPageSavingLogger();
            pdfOptions.PageSavingCallback = logger;

            // Save the diagram to PDF using the options with the callback
            diagram.Save(outputPath, pdfOptions);

            // Log total pages processed after the save operation completes
            Console.WriteLine($"Total pages processed: {logger.PagesProcessed}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}