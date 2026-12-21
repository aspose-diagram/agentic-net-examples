using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class AuditingStreamProvider : IStreamProvider
{
    // Initialize the stream for a given resource.
    public void InitStream(StreamProviderOptions options)
    {
        // Ensure the directory for the default path exists.
        string directory = Path.GetDirectoryName(options.DefaultPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a file stream to write the resource.
        options.Stream = new FileStream(options.DefaultPath, FileMode.Create, FileAccess.Write);
    }

    // Called after the resource stream has been written and closed.
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            // Log the size of the saved resource.
            long size = options.Stream.Length;
            Console.WriteLine($"Resource saved: {options.DefaultPath}, Size: {size} bytes");

            // Dispose the stream if it hasn't been disposed yet.
            options.Stream.Dispose();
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
        string outputPath = "output.html";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options with the custom stream provider.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = new AuditingStreamProvider();

                // Save the diagram to HTML, resources will be handled by the provider.
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}