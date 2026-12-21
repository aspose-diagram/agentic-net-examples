using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output PDF file (required to trigger PDF callbacks).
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
                // Capture the page count from the loaded diagram.
                int diagramPageCount = diagram.Pages.Count;

                // Configure PDF save options and assign the custom callback.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSavingCallback = new PageCountValidatorCallback(diagramPageCount);

                // Save the diagram as PDF, which will invoke the callback for each page.
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom callback to validate that the total page count reported during PDF saving
// matches the page count of the loaded diagram.
class PageCountValidatorCallback : IPageSavingCallback
{
    private readonly int _expectedPageCount;

    public PageCountValidatorCallback(int expectedPageCount)
    {
        _expectedPageCount = expectedPageCount;
    }

    // Called before a page starts saving; no validation needed here.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // No action required at the start of page saving.
    }

    // Called after a page has been saved; validate total page count.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        if (args.PageCount != _expectedPageCount)
        {
            throw new Exception($"Callback page count {args.PageCount} does not match diagram page count {_expectedPageCount}.");
        }

        // Optional: output validation info for each page.
        Console.WriteLine($"Page {args.PageIndex + 1}/{args.PageCount} validated.");
    }
}