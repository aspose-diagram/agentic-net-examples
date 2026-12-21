using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class ReadOnlyStreamProvider : IStreamProvider
{
    // Initialize a read‑only stream for the resource identified by DefaultPath.
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path provided by the options; CustomPath is write‑only.
        string path = options.DefaultPath;

        // If the file exists, open it as a read‑only stream.
        if (File.Exists(path))
        {
            options.Stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        else
        {
            // Provide an empty stream when the resource is missing.
            options.Stream = new MemoryStream();
        }
    }

    // Close and dispose the stream after the HTML save operation.
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            options.Stream.Dispose();
            options.Stream = null;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram and output HTML file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.html";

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

            // Configure HTML save options with the custom read‑only stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new ReadOnlyStreamProvider();

            // Save the diagram as HTML using the custom provider.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}