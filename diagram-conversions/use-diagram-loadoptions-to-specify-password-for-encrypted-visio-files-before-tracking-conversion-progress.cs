using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (encrypted). Password handling via LoadOptions is not supported,
        // so the diagram is loaded directly. If password support is required, it must be
        // handled by the caller or a different API version.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";
        string password = "password";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram. No password can be set via LoadOptions in this version.
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options with a page-saving callback to track progress.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new ProgressCallback();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;

            // Save the diagram to PDF while tracking progress.
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Implementation of IPageSavingCallback to report conversion progress.
class ProgressCallback : IPageSavingCallback
{
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}.");
    }

    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}.");
        // Continue processing remaining pages.
        args.HasMorePages = true;
    }
}