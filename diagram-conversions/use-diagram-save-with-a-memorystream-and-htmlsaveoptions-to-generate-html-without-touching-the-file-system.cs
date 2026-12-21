using System;
using System.IO;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.ExportHiddenPage = false; // do not export hidden pages
                htmlOptions.StreamProvider = new MemoryStreamProvider(); // handle resource streams

                // Prepare a memory stream to receive the HTML output
                using (MemoryStream outputStream = new MemoryStream())
                {
                    try
                    {
                        // Save diagram as HTML into the memory stream
                        diagram.Save(outputStream, htmlOptions);

                        // Convert the stream content to a UTF-8 string
                        string htmlContent = Encoding.UTF8.GetString(outputStream.ToArray());

                        // Output the generated HTML to the console
                        Console.WriteLine(htmlContent);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error during HTML save: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}

// Implementation of IStreamProvider for HTML export
class MemoryStreamProvider : IStreamProvider
{
    // Called when a new resource stream is required
    public void InitStream(StreamProviderOptions options)
    {
        // Provide an empty memory stream for the requested resource
        options.Stream = new MemoryStream();
    }

    // Called after the resource stream has been written
    public void CloseStream(StreamProviderOptions options)
    {
        // Dispose the stream if it was created
        if (options.Stream != null)
        {
            options.Stream.Dispose();
            options.Stream = null;
        }
    }
}