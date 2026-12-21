using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class LoggingStreamProvider : IStreamProvider
{
    // Called when Aspose.Diagram needs a stream for a resource (e.g., image) during HTML export.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Log the creation event using the default path provided by Aspose.
            Console.WriteLine($"[IStreamProvider] InitStream called for resource: {options.DefaultPath}");

            // Provide a memory stream for the resource. Aspose will write the resource data into this stream.
            options.Stream = new MemoryStream();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[IStreamProvider] Error in InitStream: {ex.Message}");
            throw;
        }
    }

    // Called after Aspose.Diagram has finished writing to the stream.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            // Log the closing event using the default path.
            Console.WriteLine($"[IStreamProvider] CloseStream called for resource: {options.DefaultPath}");

            // Dispose the stream if it was created.
            options.Stream?.Dispose();
            options.Stream = null;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[IStreamProvider] Error in CloseStream: {ex.Message}");
            throw;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram.
        string inputPath = "input.vsdx";

        // Output HTML file.
        string outputPath = "output.html";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new LoggingStreamProvider();

            // Save the diagram as HTML. Resources (images, etc.) will be handled via the stream provider.
            diagram.Save(outputPath, htmlOptions);

            Console.WriteLine($"Diagram successfully saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}