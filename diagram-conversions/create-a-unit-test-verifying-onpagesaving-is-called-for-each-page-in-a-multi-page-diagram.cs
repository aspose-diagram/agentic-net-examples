using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output PDF file
        string outputPath = "output.pdf";

        try
        {
            // Load the diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create and assign the page saving callback
                var callback = new MyPageSavingCallback();
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSavingCallback = callback;

                // Save the diagram to PDF (triggers callbacks)
                diagram.Save(outputPath, pdfOptions);

                // Verify that callbacks were invoked for each page
                int pageCount = diagram.Pages.Count;
                if (callback.StartCount != pageCount)
                {
                    throw new Exception($"PageStartSaving called {callback.StartCount} times, expected {pageCount}");
                }
                if (callback.EndCount != pageCount)
                {
                    throw new Exception($"PageEndSaving called {callback.EndCount} times, expected {pageCount}");
                }

                Console.WriteLine("Test passed: PageSaving callbacks invoked for each page.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom callback implementation to track page saving events
class MyPageSavingCallback : IPageSavingCallback
{
    public int StartCount { get; private set; }
    public int EndCount { get; private set; }

    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        StartCount++;
        Console.WriteLine($"Starting save of page {args.PageIndex + 1} of {args.PageCount}");
    }

    // Called after a page has finished saving
    public void PageEndSaving(PageEndSavingArgs args)
    {
        EndCount++;
        Console.WriteLine($"Finished save of page {args.PageIndex + 1} of {args.PageCount}");
    }
}