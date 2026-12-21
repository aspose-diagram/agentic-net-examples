using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class ProgressCallback : IPageSavingCallback
{
    private readonly string _logPath;

    public ProgressCallback(string logPath)
    {
        _logPath = logPath;
    }

    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        try
        {
            var info = new
            {
                Event = "Start",
                PageIndex = args.PageIndex,
                PageCount = args.PageCount,
                Timestamp = DateTime.UtcNow
            };
            string json = JsonSerializer.Serialize(info);
            File.AppendAllText(_logPath, json + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error in PageStartSaving callback: {ex.Message}");
        }
    }

    // Called after a page has been saved
    public void PageEndSaving(PageEndSavingArgs args)
    {
        try
        {
            var info = new
            {
                Event = "End",
                PageIndex = args.PageIndex,
                PageCount = args.PageCount,
                Timestamp = DateTime.UtcNow
            };
            string json = JsonSerializer.Serialize(info);
            File.AppendAllText(_logPath, json + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error in PageEndSaving callback: {ex.Message}");
        }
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

        // Path to the JSON log file in the simulated cloud bucket
        string outputFolder = "bucket";
        string logPath = Path.Combine(outputFolder, "progress.json");

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the bucket folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Set up PDF save options with progress callback
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new ProgressCallback(logPath);

            // Save the diagram as PDF while tracking progress
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}