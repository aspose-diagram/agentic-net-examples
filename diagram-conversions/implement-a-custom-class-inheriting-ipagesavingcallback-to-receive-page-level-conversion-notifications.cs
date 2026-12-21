using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class MyPageSavingCallback : IPageSavingCallback
{
    // Called before a page starts saving.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"[Callback] Starting to save page {args.PageIndex + 1} of {args.PageCount}");
    }

    // Called after a page has been saved.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"[Callback] Finished saving page {args.PageIndex + 1} of {args.PageCount}");
        // Example: stop after the first page (optional)
        // if (args.PageIndex == 0)
        //     args.HasMorePages = BOOL.False;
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
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options and assign the page‑saving callback.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new MyPageSavingCallback();

            // Optional: enable text compression to reduce PDF size.
            pdfOptions.TextCompression = PdfTextCompression.Flate;

            // Save the diagram as PDF using the configured options.
            diagram.Save(outputPath, pdfOptions);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}