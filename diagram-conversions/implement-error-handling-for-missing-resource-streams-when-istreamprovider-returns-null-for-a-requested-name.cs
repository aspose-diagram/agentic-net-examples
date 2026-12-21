using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class CustomStreamProvider : IStreamProvider
{
    // Initialize the stream for a requested resource.
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path supplied by Aspose to locate the resource.
        string resourcePath = options.DefaultPath;

        // If the resource exists, open a read stream; otherwise handle the missing case.
        if (!string.IsNullOrEmpty(resourcePath) && File.Exists(resourcePath))
        {
            options.Stream = File.OpenRead(resourcePath);
        }
        else
        {
            // Log the missing resource and supply an empty stream to prevent null references.
            Console.Error.WriteLine($"Missing resource stream: {resourcePath}");
            options.Stream = new MemoryStream();
        }
    }

    // Close the stream after the resource has been processed.
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            try
            {
                options.Stream.Close();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error closing stream: {ex.Message}");
            }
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

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new CustomStreamProvider();

            // Save the diagram as HTML using the custom stream provider.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}