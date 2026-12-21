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
        // Output folder for PNG pages
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Set up PDF save options with a page saving callback to track progress
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new PageProgressCallback();

            // Optional: save a PDF to trigger the callback (not required for PNG export)
            string pdfPath = Path.Combine(outputFolder, "combined.pdf");
            diagram.Save(pdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF export with callback: {ex.Message}");
            return;
        }

        try
        {
            // Load the diagram again for PNG extraction (or reuse if still in scope)
            Diagram diagram = new Diagram(inputPath);

            // Iterate over each page and export as a separate PNG file
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Configure image save options for a single page
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                imgOptions.PageIndex = i;
                imgOptions.PageCount = 1;

                // Build output file name
                string pngPath = Path.Combine(outputFolder, $"page_{i + 1}.png");

                // Save the current page as PNG
                diagram.Save(pngPath, imgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PNG extraction: {ex.Message}");
        }
    }

    // Implementation of IPageSavingCallback to report progress
    private class PageProgressCallback : IPageSavingCallback
    {
        public void PageStartSaving(PageStartSavingArgs args)
        {
            Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}");
        }

        public void PageEndSaving(PageEndSavingArgs args)
        {
            Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}");
            // Continue processing remaining pages
            // args.HasMorePages = BOOL.True; // default behavior, no need to set
        }
    }
}