using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class TempFolderStreamProvider : IStreamProvider
{
    private readonly string _tempFolder;

    public TempFolderStreamProvider()
    {
        // Create a unique temporary folder for resource streams.
        _tempFolder = Path.Combine(Path.GetTempPath(), "AsposeDiagramTemp_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempFolder);
    }

    // Called by Aspose.Diagram for each resource that needs a stream.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Use the default file name (e.g., image001.png) inside the temp folder.
            string fileName = Path.GetFileName(options.DefaultPath);
            string fullPath = Path.Combine(_tempFolder, fileName);

            // Set the custom path so Aspose knows where the file will be written.
            options.CustomPath = fullPath;

            // Provide a writable file stream.
            options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"InitStream error: {ex.Message}");
            throw;
        }
    }

    // Called after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            options.Stream?.Close();
            options.Stream = null;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"CloseStream error: {ex.Message}");
        }
    }

    // Clean up the temporary folder after conversion is complete.
    public void Cleanup()
    {
        try
        {
            if (Directory.Exists(_tempFolder))
                Directory.Delete(_tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Output folder for the HTML file.
        string outputFolder = "output";

        // Output HTML file path.
        string outputHtmlPath = Path.Combine(outputFolder, "output.html");

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Load the diagram.
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Create the stream provider that writes resources to a temporary folder.
        var streamProvider = new TempFolderStreamProvider();

        // Configure HTML save options with the custom stream provider.
        var htmlOptions = new HTMLSaveOptions();
        htmlOptions.StreamProvider = streamProvider;

        // Save the diagram to HTML using the provider.
        try
        {
            diagram.Save(outputHtmlPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save HTML: {ex.Message}");
            // Cleanup before exiting.
            streamProvider.Cleanup();
            return;
        }

        // Clean up the temporary folder after conversion.
        streamProvider.Cleanup();

        Console.WriteLine("Diagram successfully converted to HTML.");
    }
}