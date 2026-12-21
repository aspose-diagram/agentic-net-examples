using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class GzipStreamProvider : IStreamProvider
{
    // Initialize a GZIP-compressed stream for the resource being saved.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Use the default path provided by Aspose as the target file name.
            string targetPath = options.DefaultPath;

            // Ensure the directory for the target path exists.
            string? directory = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Create a file stream and wrap it with GZip compression.
            FileStream fileStream = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
            GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Compress);
            options.Stream = gzipStream;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error initializing GZIP stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
        }
    }

    // Close and dispose the stream after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            options.Stream?.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error closing GZIP stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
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

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom GZIP stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new GzipStreamProvider();

            // Save the diagram to HTML; resources (images, etc.) will be written via the GZIP stream provider.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred during processing: {ex.Message}");
        }
    }
}