using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class NetworkStreamProvider : IStreamProvider
{
    private readonly string _outputFolder;
    private const int MaxRetryAttempts = 3;
    private const int RetryDelayMilliseconds = 500;

    public NetworkStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    // Initialize the stream for a given resource.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Use the default path provided by Aspose to derive a file name.
            string fileName = Path.GetFileName(options.DefaultPath ?? "resource.bin");

            // Combine with the network output folder.
            string fullPath = Path.Combine(_outputFolder, fileName);

            // Ensure the target directory exists.
            string directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Retry logic for creating the file stream.
            int attempt = 0;
            while (true)
            {
                try
                {
                    // Assign the custom path (optional, but clarifies the intended location).
                    options.CustomPath = fullPath;

                    // Open a file stream for writing the resource.
                    options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
                    break; // Success
                }
                catch (IOException)
                {
                    attempt++;
                    if (attempt >= MaxRetryAttempts)
                        throw; // Re‑throw after max attempts

                    // Wait before retrying.
                    Thread.Sleep(RetryDelayMilliseconds);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to initialize stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
        }
    }

    // Close the stream after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            options.Stream?.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to close stream for resource '{options.DefaultPath}': {ex.Message}");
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
        string outputHtmlPath = "output.html";

        // Network folder where HTML resources (images, etc.) will be saved.
        string outputFolder = "network_output";

        // Guard for input file existence.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the network output folder exists.
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new NetworkStreamProvider(outputFolder);

            // Save the diagram as HTML; resources will be written via the stream provider.
            diagram.Save(outputHtmlPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}