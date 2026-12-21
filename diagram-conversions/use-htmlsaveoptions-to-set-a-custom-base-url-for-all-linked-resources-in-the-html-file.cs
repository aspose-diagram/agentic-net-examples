using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output HTML file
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
                // Configure HTML save options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                // Do not export hidden pages
                htmlOptions.ExportHiddenPage = false;
                // Assign custom stream provider to set base URL for resources
                htmlOptions.StreamProvider = new CustomStreamProvider();

                // Save the diagram as HTML with the configured options
                diagram.Save(outputPath, htmlOptions);
                Console.WriteLine($"Diagram saved to HTML: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}

// Custom stream provider to set a custom base URL for linked resources
class CustomStreamProvider : IStreamProvider
{
    // Called when a resource stream is initialized
    public void InitStream(StreamProviderOptions options)
    {
        // Set the custom base URL (CustomPath) for all linked resources
        options.CustomPath = "https://example.com/resources/";
        // No stream is provided here; default handling will be used
    }

    // Called when a resource stream is closed
    public void CloseStream(StreamProviderOptions options)
    {
        // No special cleanup required
    }
}