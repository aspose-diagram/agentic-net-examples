using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class RetryStreamProvider : IStreamProvider
{
    private readonly string _outputFolder;
    private const int MaxRetryAttempts = 3;
    private const int RetryDelayMilliseconds = 500;

    public RetryStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    // Initialize the stream with retry logic for transient I/O errors
    public void InitStream(StreamProviderOptions options)
    {
        // Determine the full path for the resource file
        string targetPath = Path.Combine(_outputFolder, options.DefaultPath);

        // Ensure the directory exists
        string? directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        int attempt = 0;
        while (true)
        {
            try
            {
                // Create a file stream for writing the resource
                options.Stream = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None);
                break; // Success
            }
            catch (IOException ex) when (IsTransient(ex) && attempt < MaxRetryAttempts)
            {
                // Transient error encountered – wait and retry
                attempt++;
                Thread.Sleep(RetryDelayMilliseconds);
            }
        }
    }

    // Close the stream after writing is complete
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            try
            {
                options.Stream.Dispose();
            }
            catch (IOException)
            {
                // Swallow exceptions during cleanup
            }
        }
    }

    // Simple heuristic to identify transient I/O errors
    private bool IsTransient(IOException ex)
    {
        // For demonstration, treat all IOExceptions as transient
        return true;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for HTML files and resources
        string outputFolder = "output";
        // Main HTML file path
        string outputPath = Path.Combine(outputFolder, "output.html");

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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new RetryStreamProvider(outputFolder);

            // Save the diagram as HTML, resources will be written via the provider
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}