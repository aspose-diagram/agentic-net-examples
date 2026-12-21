using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for generated HTML files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Create a shared IStreamProvider instance for HTML export
        IStreamProvider streamProvider = new SharedStreamProvider(outputFolder);

        try
        {
            // Get all Visio files in the input folder (VSDX format)
            string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

            foreach (string inputPath in visioFiles)
            {
                // Determine output HTML file path
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".html";
                string outputPath = Path.Combine(outputFolder, outputFileName);

                try
                {
                    // Load diagram inside a using block
                    using (Diagram diagram = new Diagram(inputPath))
                    {
                        // Configure HTML save options and assign the shared stream provider
                        HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                        htmlOptions.StreamProvider = streamProvider;
                        // Set options using bool values
                        htmlOptions.SaveToolBar = false; // Do not include toolbar
                        htmlOptions.SaveTitle = true;    // Include title

                        // Save diagram as HTML
                        diagram.Save(outputPath, htmlOptions);
                    }

                    Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}

// Shared implementation of IStreamProvider for HTML export
class SharedStreamProvider : IStreamProvider
{
    private readonly string _baseOutputFolder;

    public SharedStreamProvider(string baseOutputFolder)
    {
        _baseOutputFolder = baseOutputFolder;
    }

    // Called by Aspose when a resource stream is needed
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Build full path for the requested resource using the default path provided by Aspose
            string resourcePath = Path.Combine(_baseOutputFolder, options.DefaultPath ?? string.Empty);
            string directory = Path.GetDirectoryName(resourcePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Create the file stream for writing the resource
            options.Stream = new FileStream(resourcePath, FileMode.Create, FileAccess.Write);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to initialize stream: {ex.Message}");
            throw;
        }
    }

    // Called by Aspose after the resource has been written
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            options.Stream?.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to close stream: {ex.Message}");
        }
    }
}
