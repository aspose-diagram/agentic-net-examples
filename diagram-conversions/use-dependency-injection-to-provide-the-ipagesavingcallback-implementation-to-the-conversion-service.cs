using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class MyPageSavingCallback : IPageSavingCallback
{
    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}.");
    }

    // Called after a page has been saved
    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}.");
        // Example: stop after the first page (optional)
        // args.HasMorePages = BOOL.False;
    }
}

// Service interface for diagram conversion
interface IConversionService
{
    void Convert(string inputPath, string outputPath);
}

// Implementation that uses Aspose.Diagram to convert to PDF
class DiagramConversionService : IConversionService
{
    private readonly IPageSavingCallback _callback;

    // Dependency injection via constructor
    public DiagramConversionService(IPageSavingCallback callback)
    {
        _callback = callback;
    }

    public void Convert(string inputPath, string outputPath)
    {
        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options and assign the callback
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = _callback;

            // Save the diagram as PDF using the configured options
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create the callback instance
        IPageSavingCallback callback = new MyPageSavingCallback();

        // Inject the callback into the conversion service
        IConversionService conversionService = new DiagramConversionService(callback);

        // Perform the conversion
        conversionService.Convert(inputPath, outputPath);
    }
}