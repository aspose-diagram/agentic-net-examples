using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class CustomPageLogger : IPageSavingCallback, IDisposable
{
    private readonly StreamWriter _writer;

    // Initialize logger with the path to the log file
    public CustomPageLogger(string logFilePath)
    {
        _writer = new StreamWriter(logFilePath, false);
    }

    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        _writer.WriteLine($"Start saving page index {args.PageIndex} of pages {args.PageCount}");
        _writer.Flush();
    }

    // Called after a page finishes saving
    public void PageEndSaving(PageEndSavingArgs args)
    {
        _writer.WriteLine($"End saving page index {args.PageIndex} of pages {args.PageCount}");
        _writer.Flush();
    }

    // Release the underlying StreamWriter
    public void Dispose()
    {
        _writer?.Dispose();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
        string outputPath = "output.pdf";
        // Log file for page notifications
        string logPath = "log.txt";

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

                // Initialize custom logger and assign it to the callback
                using (CustomPageLogger logger = new CustomPageLogger(logPath))
                {
                    pdfOptions.PageSavingCallback = logger;

                    // Save the diagram as PDF; page callbacks will write to the log file
                    diagram.Save(outputPath, pdfOptions);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}