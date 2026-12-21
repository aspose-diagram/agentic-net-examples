using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class TestStreamProvider : IStreamProvider
{
    // Stores the default paths received during InitStream calls
    public List<string> CapturedPaths { get; } = new List<string>();

    public void InitStream(StreamProviderOptions options)
    {
        // Record the identifier for the resource being saved
        CapturedPaths.Add(options.DefaultPath);
        // Provide a dummy stream for the resource
        options.Stream = new MemoryStream();
    }

    public void CloseStream(StreamProviderOptions options)
    {
        // Dispose the dummy stream after the resource is written
        options.Stream?.Dispose();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output HTML file (the main HTML page)
        string outputPath = "output.html";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create and assign a custom stream provider
                var provider = new TestStreamProvider();
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = provider;

                // Save the diagram to HTML, triggering the stream provider
                diagram.Save(outputPath, htmlOptions);

                // Verify that the provider received both image and shape resources
                bool hasImage = false;
                bool hasShape = false;

                foreach (string path in provider.CapturedPaths)
                {
                    // Identify image resources by common image extensions
                    if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                        path.EndsWith(".gif", StringComparison.OrdinalIgnoreCase) ||
                        path.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    {
                        hasImage = true;
                    }

                    // Identify shape resources (typically saved as SVG files)
                    if (path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                    {
                        hasShape = true;
                    }
                }

                // Throw if any expected resource type was not captured
                if (!hasImage)
                    throw new Exception("IStreamProvider did not receive any image resources.");
                if (!hasShape)
                    throw new Exception("IStreamProvider did not receive any shape resources.");

                Console.WriteLine("IStreamProvider received both image and shape resources successfully.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}