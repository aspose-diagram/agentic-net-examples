using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class HttpResponseStreamProvider : IStreamProvider
{
    // Initialize a stream for each resource (e.g., images) generated during HTML export.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Use the default path provided by Aspose to determine the resource file name.
            // The DefaultPath property is read‑only; we do not attempt to read CustomPath.
            string targetPath = Path.Combine("output", options.DefaultPath);

            // Ensure the directory for the resource exists.
            string directory = Path.GetDirectoryName(targetPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Create a file stream where Aspose will write the resource.
            options.Stream = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error initializing stream for resource '{options.DefaultPath}': {ex.Message}");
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
            Console.Error.WriteLine($"Error closing stream for resource '{options.DefaultPath}': {ex.Message}");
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

        // Output HTML file (main entry point).
        string outputPath = "output.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists for auxiliary resources (images, etc.).
        string outputFolder = "output";
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options and assign the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new HttpResponseStreamProvider();

            // Save the diagram to HTML; resources will be streamed via the provider.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred during conversion: {ex.Message}");
        }
    }
}