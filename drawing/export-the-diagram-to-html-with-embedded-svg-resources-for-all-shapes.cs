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
        // Output HTML file with embedded SVG resources
        string outputPath = "output.html";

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
                // Configure HTML save options to embed all resources into a single file
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.SaveAsSingleFile = true; // Embeds images/SVG as base64

                // Assign a stream provider to handle resource streams during HTML export
                htmlOptions.StreamProvider = new MemoryStreamProvider();

                // Export the diagram to HTML with embedded SVG resources
                diagram.Save(outputPath, htmlOptions);
                Console.WriteLine($"Diagram successfully exported to HTML: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML export: {ex.Message}");
        }
    }

    // Simple IStreamProvider implementation that supplies a MemoryStream for each resource
    private class MemoryStreamProvider : IStreamProvider
    {
        public void InitStream(StreamProviderOptions options)
        {
            // Provide a new memory stream for the requested resource
            options.Stream = new MemoryStream();
        }

        public void CloseStream(StreamProviderOptions options)
        {
            // Dispose the stream after use
            options.Stream?.Dispose();
        }
    }
}