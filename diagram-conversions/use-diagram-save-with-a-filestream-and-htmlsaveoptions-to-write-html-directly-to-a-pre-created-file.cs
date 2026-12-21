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
        // Output HTML file path (pre‑created file will be overwritten)
        string outputPath = "output.html";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions
                {
                    ExportHiddenPage = false,   // Do not export hidden pages
                    SaveToolBar = false,        // Exclude toolbar from HTML
                    SaveTitle = true,           // Include title in HTML
                    IsExportComments = false    // Do not export comments
                };

                // Assign a simple stream provider (optional, can be omitted if not needed)
                htmlOptions.StreamProvider = new SimpleStreamProvider();

                // Create a file stream for the output HTML file
                using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    // Save the diagram as HTML directly to the file stream
                    diagram.Save(outputStream, htmlOptions);
                }
            }

            Console.WriteLine("Diagram successfully saved as HTML.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}

// Simple implementation of IStreamProvider required by HTMLSaveOptions
class SimpleStreamProvider : IStreamProvider
{
    // Called when Aspose.Diagram needs to initialize a stream for a resource
    public void InitStream(StreamProviderOptions options)
    {
        // No custom stream handling is required for this example
        // The default behavior will be used
    }

    // Called when Aspose.Diagram finishes using a resource stream
    public void CloseStream(StreamProviderOptions options)
    {
        // No custom cleanup is required for this example
    }
}
