using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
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
                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Set the format tracker explicitly
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Assign the custom page-saving callback
                pdfOptions.PageSavingCallback = new CustomPageSavingCallback();

                // Save the diagram to PDF; the callback will be invoked per page
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}

// Custom callback implementing IPageSavingCallback to handle page events
class CustomPageSavingCallback : IPageSavingCallback
{
    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"Start saving page index {args.PageIndex} of {args.PageCount}");
    }

    // Called after a page has been saved
    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"End saving page index {args.PageIndex} of {args.PageCount}");

        // Downstream processing placeholder for the saved page
        // In a real scenario, you could extract the page, move files, etc.
        string processedFileName = $"processed_page_{args.PageIndex + 1}.pdf";
        Console.WriteLine($"Processing saved page file: {processedFileName}");
        // Example: simulate processing delay or additional logic here
    }
}