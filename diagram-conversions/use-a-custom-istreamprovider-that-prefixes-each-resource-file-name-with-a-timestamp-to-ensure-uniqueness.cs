using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class TimestampStreamProvider : IStreamProvider
{
    // Called by Aspose.Diagram when a resource stream is needed.
    public void InitStream(StreamProviderOptions options)
    {
        // Generate a timestamp prefix.
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");

        // Extract the original file name.
        string originalFileName = Path.GetFileName(options.DefaultPath);

        // Create a new file name with the timestamp prefix.
        string newFileName = $"{timestamp}_{originalFileName}";

        // Determine the directory (if any) from the default path.
        string directory = Path.GetDirectoryName(options.DefaultPath) ?? string.Empty;

        // Ensure the target directory exists.
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Full path for the new resource file.
        string fullPath = Path.Combine(directory, newFileName);

        // Provide the stream that Aspose.Diagram will write the resource to.
        options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);

        // Set the custom path so the generated HTML references the new file name.
        options.CustomPath = newFileName;
    }

    // Called by Aspose.Diagram after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        options.Stream?.Close();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file.
        string inputPath = "input.vsdx";

        // Output HTML file.
        string outputPath = "output.html";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new TimestampStreamProvider();

            // Save the diagram as HTML; resources will be written with timestamped names.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}