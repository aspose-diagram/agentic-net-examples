using System;
using System.IO;
using System.Threading.Tasks;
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

        // Collect diagram file paths (Visio VSDX files)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each diagram in parallel
        Parallel.ForEach(diagramFiles, filePath =>
        {
            try
            {
                // Load diagram inside a using block
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Determine output HTML path
                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    string htmlOutputPath = Path.Combine(outputFolder, fileName + ".html");

                    // Configure HTML save options with a custom stream provider
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                    htmlOptions.StreamProvider = new CustomStreamProvider(outputFolder);

                    // Save diagram as HTML
                    diagram.Save(htmlOutputPath, htmlOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{filePath}': {ex.Message}");
            }
        });
    }
}

// Custom stream provider to handle resource streams during HTML export
class CustomStreamProvider : IStreamProvider
{
    private readonly string _baseFolder;

    public CustomStreamProvider(string baseFolder)
    {
        _baseFolder = baseFolder;
    }

    // Called by Aspose.Diagram to obtain a stream for a specific resource
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path supplied by Aspose as the relative file name
        string fullPath = Path.Combine(_baseFolder, options.DefaultPath);
        string directory = Path.GetDirectoryName(fullPath);

        // Ensure the directory hierarchy exists
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Assign a writable file stream to the options
        options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
    }

    // Called by Aspose.Diagram after the resource has been written
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            options.Stream.Dispose();
            options.Stream = null;
        }
    }
}