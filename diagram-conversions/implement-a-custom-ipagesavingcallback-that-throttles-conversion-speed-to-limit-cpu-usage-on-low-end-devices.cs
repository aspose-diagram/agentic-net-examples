using System;
using System.IO;
using System.Threading;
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Assign the custom page-saving callback to throttle conversion
                pdfOptions.PageSavingCallback = new ThrottlingCallback();

                // Save the diagram to PDF using the options
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram successfully saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Custom callback that introduces a delay between page saves to limit CPU usage
class ThrottlingCallback : IPageSavingCallback
{
    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // Log the start of page saving
        Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}");
    }

    // Called after a page has been saved
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // Log the completion of page saving
        Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}");

        // Introduce a short pause to throttle CPU usage on low‑end devices
        Thread.Sleep(200); // Pause for 200 milliseconds
    }
}