using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options and assign the custom page-saving callback.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;
            TimestampCallback callback = new TimestampCallback();
            pdfOptions.PageSavingCallback = callback;

            // Save the diagram to PDF using the configured options.
            diagram.Save(outputPath, pdfOptions);

            // After saving, calculate and display the average processing time per page.
            double averageMs = callback.GetAverageMilliseconds();
            Console.WriteLine($"Average page processing time: {averageMs:F2} ms");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}

// Custom callback to capture timestamps for each page save.
class TimestampCallback : IPageSavingCallback
{
    // Stores the start time for each page index.
    private readonly Dictionary<int, DateTime> _startTimes = new Dictionary<int, DateTime>();

    // Holds the duration (in milliseconds) for each completed page.
    private readonly List<double> _durations = new List<double>();

    // Called before a page starts saving.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        // Record the start time for the current page.
        _startTimes[args.PageIndex] = DateTime.Now;
    }

    // Called after a page has finished saving.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // Calculate the elapsed time for the page and store it.
        if (_startTimes.TryGetValue(args.PageIndex, out DateTime start))
        {
            double elapsedMs = (DateTime.Now - start).TotalMilliseconds;
            _durations.Add(elapsedMs);
            _startTimes.Remove(args.PageIndex);
        }
    }

    // Returns the average processing time (in milliseconds) across all pages.
    public double GetAverageMilliseconds()
    {
        if (_durations.Count == 0)
            return 0.0;

        double total = 0.0;
        foreach (double d in _durations)
            total += d;

        return total / _durations.Count;
    }
}