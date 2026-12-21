using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output HTML file path
        string outputPath = "output.html";

        // Verify input file exists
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
                // Configure HTML save options with a custom stream provider
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = new CustomStreamProvider();

                // Save the diagram as HTML
                diagram.Save(outputPath, htmlOptions);
                Console.WriteLine($"Diagram successfully saved to HTML: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML conversion: {ex.Message}");
        }
    }
}

// Custom stream provider implementation for HTML export
class CustomStreamProvider : IStreamProvider
{
    // Called when a new stream is required
    public void InitStream(StreamProviderOptions options)
    {
        // Set a custom base path for resources (e.g., images)
        options.CustomPath = "custom/base/url/";

        // Provide a memory stream to capture the resource data
        options.Stream = new MemoryStream();
    }

    // Called when the stream is no longer needed
    public void CloseStream(StreamProviderOptions options)
    {
        // Dispose the stream if it was created
        if (options.Stream != null)
        {
            options.Stream.Dispose();
        }
    }
}