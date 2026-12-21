using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class MemoryCacheStreamProvider : IStreamProvider
{
    // Cache to store streams keyed by the default resource path.
    private readonly Dictionary<string, MemoryStream> _cache = new Dictionary<string, MemoryStream>(StringComparer.OrdinalIgnoreCase);

    // Called by Aspose when a new stream is required for a resource.
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path as the key (CustomPath cannot be read).
        string key = options.DefaultPath;

        // Reuse an existing cached stream if available.
        if (_cache.TryGetValue(key, out MemoryStream existingStream))
        {
            // Reset position to overwrite previous content.
            existingStream.Position = 0;
            options.Stream = existingStream;
        }
        else
        {
            // Create a new memory stream, cache it, and assign to the options.
            MemoryStream newStream = new MemoryStream();
            _cache[key] = newStream;
            options.Stream = newStream;
        }
    }

    // Called by Aspose after the stream has been used. No special cleanup required.
    public void CloseStream(StreamProviderOptions options)
    {
        // No action needed; streams remain cached for later use.
    }

    // Expose the cached streams for external processing (e.g., writing to disk).
    public IReadOnlyDictionary<string, MemoryStream> CachedStreams => _cache;
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Output folder where HTML files and resources will be written.
        string outputFolder = "output";

        // Guard against missing input file.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Create the custom stream provider.
            MemoryCacheStreamProvider provider = new MemoryCacheStreamProvider();

            // Configure HTML save options to use the custom provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = provider;

            // Save the diagram to a placeholder HTML file.
            string placeholderHtmlPath = Path.Combine(outputFolder, "placeholder.html");
            diagram.Save(placeholderHtmlPath, htmlOptions);

            // Write each cached resource stream to its corresponding file in the output folder.
            foreach (var kvp in provider.CachedStreams)
            {
                string resourcePath = kvp.Key;
                MemoryStream stream = kvp.Value;

                // Reset stream position for reading.
                stream.Position = 0;

                // Determine full path for the resource.
                string fullPath = Path.Combine(outputFolder, resourcePath);

                // Ensure the directory for the resource exists.
                string dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // Write the cached content to disk.
                using (FileStream fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                {
                    stream.CopyTo(fileStream);
                }
            }

            // Optionally delete the placeholder HTML file if it is not needed.
            if (File.Exists(placeholderHtmlPath))
            {
                File.Delete(placeholderHtmlPath);
            }

            Console.WriteLine("HTML export completed with cached resources.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}