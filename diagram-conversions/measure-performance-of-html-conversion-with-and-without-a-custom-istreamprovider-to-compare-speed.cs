using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class CustomStreamProvider : IStreamProvider
{
    // Initialize the stream for a given resource during HTML export.
    public void InitStream(StreamProviderOptions options)
    {
        // Set a custom base path for resources (optional).
        options.CustomPath = "custom_resources";

        // Provide a memory stream to capture the resource data.
        options.Stream = new MemoryStream();
    }

    // Clean up the stream after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        // Dispose the stream if it was created.
        options.Stream?.Dispose();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Output HTML files for the two scenarios.
        string outputHtmlPath = "output.html";
        string outputHtmlWithProviderPath = "output_with_provider.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ------------------------------
        // Convert without custom IStreamProvider.
        // ------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Start timing.
                Stopwatch stopwatch = Stopwatch.StartNew();

                // Default HTML save options.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Save the diagram to HTML.
                diagram.Save(outputHtmlPath, htmlOptions);

                // Stop timing.
                stopwatch.Stop();
                Console.WriteLine($"HTML conversion without custom IStreamProvider took {stopwatch.ElapsedMilliseconds} ms.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML conversion without provider: {ex.Message}");
        }

        // ------------------------------
        // Convert with custom IStreamProvider.
        // ------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Start timing.
                Stopwatch stopwatch = Stopwatch.StartNew();

                // HTML save options with custom stream provider.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions
                {
                    StreamProvider = new CustomStreamProvider()
                };

                // Save the diagram to HTML using the custom provider.
                diagram.Save(outputHtmlWithProviderPath, htmlOptions);

                // Stop timing.
                stopwatch.Stop();
                Console.WriteLine($"HTML conversion with custom IStreamProvider took {stopwatch.ElapsedMilliseconds} ms.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML conversion with provider: {ex.Message}");
        }
    }
}