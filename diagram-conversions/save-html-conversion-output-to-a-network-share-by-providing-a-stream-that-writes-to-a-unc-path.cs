using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output HTML file path on a network share (UNC)
        string outputPath = @"\\Server\Share\VisioHtml\output.html";

        // Folder on the network share where HTML resources (images, CSS, etc.) will be written
        string resourceFolder = @"\\Server\Share\VisioHtml\Resources";

        // Ensure the resource folder exists
        if (!Directory.Exists(resourceFolder))
        {
            Directory.CreateDirectory(resourceFolder);
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with a custom stream provider
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new NetworkShareStreamProvider(resourceFolder);

            // Save the diagram as HTML to the UNC path
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Custom stream provider that writes HTML resources to a network share folder
class NetworkShareStreamProvider : IStreamProvider
{
    private readonly string _baseFolder;

    public NetworkShareStreamProvider(string baseFolder)
    {
        _baseFolder = baseFolder;
    }

    // Called by Aspose.Diagram when a resource stream is needed
    public void InitStream(StreamProviderOptions options)
    {
        // Combine the base folder with the default resource name (e.g., image files)
        string filePath = Path.Combine(_baseFolder, options.DefaultPath);

        // Ensure the directory for the specific file exists
        string dir = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Create a writable file stream and assign it to the options
        options.Stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
    }

    // Called by Aspose.Diagram after the resource has been written
    public void CloseStream(StreamProviderOptions options)
    {
        // Close and dispose the stream if it was created
        if (options.Stream != null)
        {
            options.Stream.Close();
            options.Stream.Dispose();
            options.Stream = null;
        }
    }
}