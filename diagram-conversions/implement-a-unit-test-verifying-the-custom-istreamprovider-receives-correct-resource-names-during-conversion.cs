using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class MyStreamProvider : IStreamProvider
{
    // Stores the resource names (DefaultPath) received during conversion.
    public List<string> CapturedPaths { get; } = new List<string>();

    // Called by Aspose.Diagram when a resource stream is needed.
    public void InitStream(StreamProviderOptions options)
    {
        // Record the default path of the requested resource.
        if (!string.IsNullOrEmpty(options.DefaultPath))
        {
            CapturedPaths.Add(options.DefaultPath);
        }

        // Provide an empty stream to satisfy the API.
        options.Stream = new MemoryStream();
    }

    // Called after the resource stream is no longer needed.
    public void CloseStream(StreamProviderOptions options)
    {
        // Dispose the stream if it was created.
        options.Stream?.Dispose();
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

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Create HTML save options and assign the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            MyStreamProvider provider = new MyStreamProvider();
            htmlOptions.StreamProvider = provider;

            // Perform the conversion to HTML.
            diagram.Save(outputPath, htmlOptions);

            // Verify that the stream provider received at least one resource name.
            if (provider.CapturedPaths.Count == 0)
            {
                throw new Exception("IStreamProvider did not receive any resource names during conversion.");
            }

            // Output the captured resource names for verification.
            Console.WriteLine("IStreamProvider captured the following resource names:");
            foreach (string path in provider.CapturedPaths)
            {
                Console.WriteLine(path);
            }

            Console.WriteLine("HTML conversion completed successfully.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}