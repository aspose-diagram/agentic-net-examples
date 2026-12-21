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
        // Output folder for per‑page PDFs
        string outputFolder = "output";

        // Guard for input file existence
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        Diagram diagram;
        try
        {
            // Load the diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Iterate over each page and save with retry logic
        for (int i = 0; i < diagram.Pages.Count; i++)
        {
            string pageOutputPath = Path.Combine(outputFolder, $"page_{i + 1}.pdf");
            int maxRetries = 3;
            int attempt = 0;
            bool saved = false;

            while (attempt < maxRetries && !saved)
            {
                attempt++;
                try
                {
                    // Configure PDF save options for a single page
                    PdfSaveOptions pdfOptions = new PdfSaveOptions
                    {
                        PageIndex = i,
                        PageCount = 1,
                        // Assign a simple callback to log progress
                        PageSavingCallback = new SimplePageSavingCallback()
                    };

                    // Save the current page to PDF
                    diagram.Save(pageOutputPath, pdfOptions);
                    saved = true;
                    Console.WriteLine($"Page {i} saved successfully on attempt {attempt}.");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Attempt {attempt} failed for page {i}: {ex.Message}");
                    if (attempt >= maxRetries)
                    {
                        Console.Error.WriteLine($"Giving up on page {i} after {maxRetries} attempts.");
                    }
                }
            }
        }
    }

    // Simple implementation of IPageSavingCallback to log start/end of each page save
    private class SimplePageSavingCallback : IPageSavingCallback
    {
        public void PageStartSaving(PageStartSavingArgs args)
        {
            Console.WriteLine($"Start saving page index {args.PageIndex} of {args.PageCount}");
        }

        public void PageEndSaving(PageEndSavingArgs args)
        {
            Console.WriteLine($"End saving page index {args.PageIndex} of {args.PageCount}");
        }
    }
}