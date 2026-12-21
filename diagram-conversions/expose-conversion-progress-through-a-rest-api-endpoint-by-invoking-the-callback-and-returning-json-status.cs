using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    // Input and output file paths
    static string inputPath = "input.vsdx";
    static string outputPath = "output.pdf";

    // Simple thread‑safe progress holder
    class ConversionProgress
    {
        public int TotalPages;
        public int CurrentPage;
        public int CompletedPages;
        public bool IsCompleted;
    }

    // Callback implementation that updates progress
    class PageSavingCallback : IPageSavingCallback
    {
        private readonly ConversionProgress _progress;

        public PageSavingCallback(ConversionProgress progress)
        {
            _progress = progress;
        }

        public void PageStartSaving(PageStartSavingArgs args)
        {
            // Record total pages on first call
            if (_progress.TotalPages == 0)
                _progress.TotalPages = args.PageCount;

            // Update current page index (0‑based)
            _progress.CurrentPage = args.PageIndex + 1;
        }

        public void PageEndSaving(PageEndSavingArgs args)
        {
            // Increment completed pages count
            _progress.CompletedPages = args.PageIndex + 1;

            // If this was the last page, mark conversion as finished
            if (args.PageIndex + 1 >= args.PageCount)
                _progress.IsCompleted = true;
        }
    }

    static void Main(string[] args)
    {
        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Shared progress object
        var progress = new ConversionProgress();

        // Start HTTP listener in a background thread
        var listenerThread = new Thread(() => RunHttpListener(progress));
        listenerThread.IsBackground = true;
        listenerThread.Start();

        // Perform conversion in a separate thread to keep the listener responsive
        var conversionThread = new Thread(() => ConvertDiagram(progress));
        conversionThread.IsBackground = true;
        conversionThread.Start();

        // Keep the main thread alive while conversion runs
        conversionThread.Join();
        // Optionally stop the listener after conversion completes
        // (In a real service you might keep it running)
    }

    // Handles HTTP requests and returns JSON status
    static void RunHttpListener(ConversionProgress progress)
    {
        HttpListener listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5000/");
        try
        {
            listener.Start();
            while (listener.IsListening)
            {
                var context = listener.GetContext();
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        var request = context.Request;
                        var response = context.Response;

                        if (request.Url.AbsolutePath.Equals("/status", StringComparison.OrdinalIgnoreCase))
                        {
                            // Build status object
                            var status = new
                            {
                                totalPages = progress.TotalPages,
                                currentPage = progress.CurrentPage,
                                completedPages = progress.CompletedPages,
                                isCompleted = progress.IsCompleted
                            };
                            string json = JsonSerializer.Serialize(status);
                            byte[] buffer = Encoding.UTF8.GetBytes(json);
                            response.ContentType = "application/json";
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                        }
                        else
                        {
                            // Simple 404 for unknown endpoints
                            response.StatusCode = 404;
                        }
                        response.OutputStream.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"HTTP handling error: {ex.Message}");
                    }
                });
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Listener error: {ex.Message}");
        }
        finally
        {
            listener.Close();
        }
    }

    // Loads the diagram, sets up PDF options with callback, and saves
    static void ConvertDiagram(ConversionProgress progress)
    {
        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options and assign the callback
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new PageSavingCallback(progress);

            // Save the diagram as PDF
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion error: {ex.Message}");
        }
    }
}