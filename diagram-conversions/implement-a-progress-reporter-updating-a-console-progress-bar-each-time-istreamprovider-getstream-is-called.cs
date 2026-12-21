using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class ProgressStreamProvider : IStreamProvider
{
    private readonly string _outputFolder;
    private int _resourceCount = 0;

    public ProgressStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    // Called before each resource stream is created.
    public void InitStream(StreamProviderOptions options)
    {
        // Increment the processed resource counter.
        _resourceCount++;

        // Update console progress bar.
        Console.Write($"\rResources processed: {_resourceCount}");

        // Ensure the output folder exists.
        Directory.CreateDirectory(_outputFolder);

        // Use the default path provided by Aspose to derive a file name.
        string fileName = Path.GetFileName(options.DefaultPath);

        // Fallback to a generic name if DefaultPath is empty.
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = $"resource_{_resourceCount}";
        }

        // Create the full path for the resource file.
        string fullPath = Path.Combine(_outputFolder, fileName);

        // Assign a writable file stream to the options.
        options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
    }

    // Called after the resource stream has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            options.Stream.Dispose();
            options.Stream = null;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Output folder for HTML resources.
        string outputFolder = "output";

        // Output HTML file path.
        string outputPath = Path.Combine(outputFolder, "output.html");

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new ProgressStreamProvider(outputFolder);

            // Save the diagram as HTML; resources are written via the provider.
            diagram.Save(outputPath, htmlOptions);

            // Move to the next line after progress output.
            Console.WriteLine();
            Console.WriteLine("HTML export completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}