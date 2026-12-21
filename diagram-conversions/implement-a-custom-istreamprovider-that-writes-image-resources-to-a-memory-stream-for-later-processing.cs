using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class MemoryImageStreamProvider : IStreamProvider
{
    // Stores the image resources written during HTML export.
    private readonly List<(string Path, byte[] Data)> _resources = new List<(string, byte[])>();

    // Exposes the captured resources for later processing.
    public IReadOnlyList<(string Path, byte[] Data)> Resources => _resources.AsReadOnly();

    // Called by Aspose.Diagram before writing a resource.
    public void InitStream(StreamProviderOptions options)
    {
        // Create a fresh memory stream for the resource.
        var ms = new MemoryStream();
        options.Stream = ms;
        // Use the default path as the identifier for this resource.
        options.CustomPath = options.DefaultPath;
    }

    // Called by Aspose.Diagram after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        // Retrieve the memory stream that was used.
        if (options.Stream is MemoryStream ms)
        {
            // Ensure the stream is ready for reading.
            ms.Position = 0;
            byte[] data = ms.ToArray();
            // Store the data together with its path.
            _resources.Add((options.DefaultPath, data));
        }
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

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create the custom stream provider.
        var streamProvider = new MemoryImageStreamProvider();

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options with the custom provider.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = streamProvider;

                // Save the diagram to HTML.
                diagram.Save(outputPath, htmlOptions);
            }

            // After saving, process the captured image resources.
            Console.WriteLine($"HTML export completed: {outputPath}");
            Console.WriteLine($"Captured {streamProvider.Resources.Count} image resource(s).");

            // Example processing: write each image to a separate file.
            int index = 1;
            foreach (var resource in streamProvider.Resources)
            {
                // Derive a file name based on the resource path or index.
                string imageFileName = $"image_{index}{Path.GetExtension(resource.Path)}";
                File.WriteAllBytes(imageFileName, resource.Data);
                Console.WriteLine($"Saved image resource to: {imageFileName}");
                index++;
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}