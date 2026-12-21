using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram.
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Set up a cancellation token that can be triggered by the user.
        var cts = new CancellationTokenSource();

        // Start a background thread that waits for the user to press 'c' to cancel.
        var cancelThread = new Thread(() =>
        {
            Console.WriteLine("Press 'c' to cancel the conversion...");
            while (true)
            {
                var keyInfo = Console.ReadKey(true);
                if (keyInfo.KeyChar == 'c' || keyInfo.KeyChar == 'C')
                {
                    cts.Cancel();
                    Console.WriteLine("Cancellation requested.");
                    break;
                }
            }
        });
        cancelThread.IsBackground = true;
        cancelThread.Start();

        // Configure PDF save options with the custom page-saving callback.
        PdfSaveOptions pdfOptions = new PdfSaveOptions();
        pdfOptions.PageSavingCallback = new CustomPageSavingCallback(cts.Token);

        // Perform the conversion inside a try/catch block.
        try
        {
            diagram.Save(outputPath, pdfOptions);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Custom callback that checks the cancellation token and aborts further page processing.
class CustomPageSavingCallback : IPageSavingCallback
{
    private readonly CancellationToken _token;

    public CustomPageSavingCallback(CancellationToken token)
    {
        _token = token;
    }

    // Called before a page starts saving.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // No special action needed at start; could log if desired.
    }

    // Called after a page has been saved.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // If cancellation was requested, stop further page processing.
        if (_token.IsCancellationRequested)
        {
            args.HasMorePages = false;
        }
    }
}