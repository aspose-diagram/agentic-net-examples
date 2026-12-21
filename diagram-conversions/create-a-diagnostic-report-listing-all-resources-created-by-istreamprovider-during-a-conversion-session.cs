using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class MyStreamProvider : IStreamProvider
{
    // Collect log entries for each resource stream lifecycle.
    private readonly List<string> _log = new List<string>();

    // Called when Aspose needs a stream for a resource (e.g., image, shape).
    public void InitStream(StreamProviderOptions options)
    {
        // Log the default path Aspose intends to use for the resource.
        _log.Add($"InitStream: {options.DefaultPath}");

        // Provide a memory stream for the resource.
        options.Stream = new MemoryStream();
    }

    // Called when Aspose has finished using the resource stream.
    public void CloseStream(StreamProviderOptions options)
    {
        // Log the default path of the resource being closed.
        _log.Add($"CloseStream: {options.DefaultPath}");

        // Dispose the stream if it was created.
        options.Stream?.Dispose();
    }

    // Expose the collected log entries.
    public IEnumerable<string> GetLog()
    {
        return _log;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output HTML file.
        string outputPath = "output.html";
        // Diagnostic report file.
        string reportPath = "outputReport.txt";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with a custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            MyStreamProvider provider = new MyStreamProvider();
            htmlOptions.StreamProvider = provider;

            // Save the diagram to HTML using the custom stream provider.
            diagram.Save(outputPath, htmlOptions);

            // Write the diagnostic report containing all logged resource actions.
            File.WriteAllLines(reportPath, provider.GetLog());

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"HTML output: {outputPath}");
            Console.WriteLine($"Diagnostic report: {reportPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}