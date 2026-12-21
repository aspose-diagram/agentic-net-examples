using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Create PDF save options and assign the custom page-saving callback.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new MemoryProfilingCallback();

            // Save the diagram to PDF using the options.
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Custom callback to profile memory usage for each page during PDF conversion.
class MemoryProfilingCallback : IPageSavingCallback
{
    private long _pageStartMemory;

    // Called before a page starts saving.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // Capture memory usage at the start of the page.
        _pageStartMemory = Process.GetCurrentProcess().PrivateMemorySize64;
        Console.WriteLine($"Starting page {args.PageIndex + 1}/{args.PageCount}. Memory: {_pageStartMemory} bytes.");
    }

    // Called after a page has finished saving.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // Capture memory usage at the end of the page.
        long endMemory = Process.GetCurrentProcess().PrivateMemorySize64;
        long diff = endMemory - _pageStartMemory;
        Console.WriteLine($"Finished page {args.PageIndex + 1}/{args.PageCount}. Memory: {endMemory} bytes. Diff: {diff} bytes.");
    }
}