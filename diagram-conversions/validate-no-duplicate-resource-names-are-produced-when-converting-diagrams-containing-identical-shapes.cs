using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing identical shapes.
        string inputPath = "input.vsdx";

        // Output folder where HTML files and resources will be written.
        string outputFolder = "output";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare HTML export options.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Export all pages.
                htmlOptions.PageIndex = 0;
                htmlOptions.PageCount = diagram.Pages.Count;

                // Use a custom stream provider to track resource names.
                ResourceNameTracker tracker = new ResourceNameTracker(outputFolder);
                htmlOptions.StreamProvider = tracker;

                // Save the diagram as HTML. The main HTML file will be named "output.html".
                string htmlPath = Path.Combine(outputFolder, "output.html");
                diagram.Save(htmlPath, htmlOptions);

                // After saving, check if any duplicate resource names were detected.
                if (tracker.HasDuplicates)
                {
                    Console.Error.WriteLine("Duplicate resource names were produced during conversion.");
                }
                else
                {
                    Console.WriteLine("Conversion completed successfully with unique resource names.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}

// Custom IStreamProvider implementation that records each resource path.
class ResourceNameTracker : IStreamProvider
{
    private readonly string _baseFolder;
    private readonly HashSet<string> _seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private readonly List<Stream> _openStreams = new List<Stream>();

    public bool HasDuplicates { get; private set; } = false;

    public ResourceNameTracker(string baseFolder)
    {
        _baseFolder = baseFolder;
    }

    // Called by Aspose.Diagram when a new resource stream is needed.
    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path provided by Aspose.Diagram.
        string resourcePath = options.DefaultPath ?? string.Empty;

        // Ensure the path is rooted in the output folder.
        string fullPath = Path.Combine(_baseFolder, resourcePath);

        // Detect duplicate resource names.
        if (!_seenPaths.Add(fullPath))
        {
            HasDuplicates = true;
        }

        // Create a stream for the resource (write to file).
        Stream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        options.Stream = stream;
        _openStreams.Add(stream);
    }

    // Called by Aspose.Diagram when the resource stream is no longer needed.
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream != null)
        {
            options.Stream.Dispose();
            _openStreams.Remove(options.Stream);
            options.Stream = null;
        }
    }
}