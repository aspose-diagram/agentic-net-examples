using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for HTML and thumbnails
        string outputFolder = "output";
        // Output HTML index file path
        string outputHtmlPath = Path.Combine(outputFolder, "index.html");

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare a dictionary to hold thumbnail image data keyed by the default resource path
            Dictionary<string, byte[]> thumbnailResources = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

            // Generate a PNG thumbnail for each page
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Configure image save options for a single page PNG
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png)
                {
                    PageIndex = i,
                    PageCount = 1
                };

                // Save the page to a memory stream
                using (MemoryStream imgStream = new MemoryStream())
                {
                    diagram.Save(imgStream, imgOptions);
                    imgStream.Position = 0;
                    byte[] imgBytes = imgStream.ToArray();

                    // Determine the default resource name the HTML exporter will request (e.g., "page1.png")
                    string resourceName = $"page{i + 1}.png";

                    // Store the thumbnail bytes for later retrieval by the stream provider
                    thumbnailResources[resourceName] = imgBytes;
                }
            }

            // Implement a custom IStreamProvider that supplies the generated thumbnails
            IStreamProvider streamProvider = new CustomStreamProvider(thumbnailResources);

            // Configure HTML save options and assign the custom stream provider
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions
            {
                StreamProvider = streamProvider
            };

            // Save the diagram as HTML; the stream provider will embed the thumbnails
            diagram.Save(outputHtmlPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Custom stream provider that returns pre-generated thumbnail streams based on the requested path
    private class CustomStreamProvider : IStreamProvider
    {
        private readonly Dictionary<string, byte[]> _resources;

        public CustomStreamProvider(Dictionary<string, byte[]> resources)
        {
            _resources = resources;
        }

        // Called by Aspose when a resource stream is needed
        public void InitStream(StreamProviderOptions options)
        {
            // Try to find the requested resource by its default path
            if (_resources.TryGetValue(options.DefaultPath, out byte[] data))
            {
                // Provide a memory stream containing the thumbnail image
                options.Stream = new MemoryStream(data);
            }
            else
            {
                // If not found, provide an empty stream to avoid null reference issues
                options.Stream = new MemoryStream();
            }
        }

        // Called after the resource has been written; no cleanup needed for memory streams
        public void CloseStream(StreamProviderOptions options)
        {
            // Dispose the stream if it implements IDisposable
            if (options.Stream is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}