using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class AzureBlobStreamProvider : IStreamProvider
{
    // Initialize the stream for a resource. This implementation creates an in‑memory stream,
    // uploads its content to Azure Blob Storage (placeholder), and sets a public URL.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Create a memory stream that Aspose will write the resource into.
            MemoryStream memoryStream = new MemoryStream();
            options.Stream = memoryStream;

            // Build the public URL for the resource based on the default file name.
            // In a real implementation, you would upload the stream to Azure Blob Storage here
            // and obtain the actual URL. For this example we construct a placeholder URL.
            string publicUrl = $"https://myaccount.blob.core.windows.net/container/{options.DefaultPath}";
            options.CustomPath = publicUrl;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error initializing stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
        }
    }

    // Close the stream after Aspose finishes writing. Dispose the memory stream.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            if (options.Stream != null)
            {
                // In a real scenario, you would upload the completed stream to Azure here.
                // Since the placeholder URL is already set, we simply dispose the stream.
                options.Stream.Dispose();
                options.Stream = null;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error closing stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path.
        string inputPath = "input.vsdx";

        // Output HTML file path.
        string outputPath = "output.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options and assign the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new AzureBlobStreamProvider();

            // Save the diagram to HTML. Resources will be uploaded via the stream provider.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}