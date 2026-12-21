using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output locations.
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Process each Visio file in the input folder.
        foreach (string inputPath in Directory.GetFiles(inputFolder, "*.vsdx"))
        {
            try
            {
                // Load the diagram.
                Diagram diagram = new Diagram(inputPath);

                // Prepare HTML save options with a custom stream provider.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = new FileStreamProvider(outputFolder);

                // Determine output HTML file path (same name as input, .html extension).
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".html");

                // Save the diagram to HTML using the custom stream provider.
                diagram.Save(outputPath, htmlOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}

// Implements IStreamProvider to supply and dispose streams for HTML resources.
class FileStreamProvider : IStreamProvider
{
    private readonly string _outputFolder;

    public FileStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    // Called by Aspose.Diagram to obtain a stream for a specific resource.
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path provided by Aspose.Diagram.
        string fileName = options.DefaultPath;
        string fullPath = Path.Combine(_outputFolder, fileName);

        // Ensure the directory for the resource exists.
        string dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Create the file stream and assign it to the options.
        options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
    }

    // Called by Aspose.Diagram after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        // Dispose the stream to release file handles and memory.
        if (options.Stream != null)
        {
            options.Stream.Dispose();
            options.Stream = null;
        }
    }
}