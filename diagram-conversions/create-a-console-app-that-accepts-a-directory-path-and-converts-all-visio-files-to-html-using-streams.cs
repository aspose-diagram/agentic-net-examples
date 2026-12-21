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
        // Output folder for generated HTML files and resources
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Process each Visio file in the input folder
        foreach (string filePath in Directory.GetFiles(inputFolder))
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            // Consider common Visio extensions
            if (extension != ".vsdx" && extension != ".vsd" && extension != ".vdx")
            {
                continue;
            }

            try
            {
                // Load diagram from file stream
                byte[] fileBytes = File.ReadAllBytes(filePath);
                using (MemoryStream ms = new MemoryStream(fileBytes))
                using (Diagram diagram = new Diagram(ms))
                {
                    // Prepare HTML save options with a custom stream provider for resources
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                    htmlOptions.StreamProvider = new FileStreamProvider(outputFolder);

                    // Determine output HTML file path
                    string outputHtmlPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(filePath) + ".html");

                    // Save diagram as HTML
                    diagram.Save(outputHtmlPath, htmlOptions);
                }

                Console.WriteLine($"Converted '{filePath}' to HTML successfully.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}

// Custom stream provider to write HTML resources (images, etc.) to the output folder
class FileStreamProvider : IStreamProvider
{
    private readonly string _baseFolder;

    public FileStreamProvider(string baseFolder)
    {
        _baseFolder = baseFolder;
    }

    // Called by Aspose.Diagram when a resource stream is needed
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path (resource file name) provided by Aspose
        string resourceFileName = options.DefaultPath;
        string fullPath = Path.Combine(_baseFolder, resourceFileName);

        // Ensure the directory exists (in case of subfolders)
        string directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Assign a writable file stream to the options
        options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
    }

    // Called by Aspose.Diagram after the resource has been written
    public void CloseStream(StreamProviderOptions options)
    {
        options.Stream?.Close();
    }
}