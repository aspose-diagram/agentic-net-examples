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
        // Output PDF will be written to a memory stream (no file on disk)
        string outputPath = "output.pdf";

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
                // Configure PDF save options and assign the custom page-saving callback
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSavingCallback = new MockPageSavingCallback();
                // Explicitly set the format tracker as required by the API
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save to a memory stream to avoid creating a physical file
                using (MemoryStream ms = new MemoryStream())
                {
                    diagram.Save(ms, pdfOptions);
                    Console.WriteLine($"PDF saved to memory stream, length = {ms.Length} bytes.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}

// Mock implementation of IPageSavingCallback to simulate progress events
class MockPageSavingCallback : IPageSavingCallback
{
    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"Start saving page index {args.PageIndex} of {args.PageCount}");
        // Simulate any custom logic here (e.g., logging, cancellation)
    }

    // Called after a page has finished saving
    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"End saving page index {args.PageIndex} of {args.PageCount}");
        // Example: stop after first page (uncomment to test cancellation)
        // if (args.PageIndex == 0) args.HasMorePages = false;
    }
}