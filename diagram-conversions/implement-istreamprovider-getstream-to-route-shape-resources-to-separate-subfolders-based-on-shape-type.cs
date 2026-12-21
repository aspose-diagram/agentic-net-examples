using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class CustomStreamProvider : IStreamProvider
{
    // Initialize the stream for each resource based on its file extension.
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Determine subfolder: images for raster formats, shapes for SVG, otherwise generic resources.
            string extension = Path.GetExtension(options.DefaultPath).ToLowerInvariant();
            string subFolder = "resources";

            if (extension == ".png" || extension == ".jpg" || extension == ".jpeg" || extension == ".gif")
                subFolder = "images";
            else if (extension == ".svg")
                subFolder = "shapes";

            // Ensure the output folder exists (relative to the current directory).
            string outputRoot = "output";
            string targetFolder = Path.Combine(outputRoot, subFolder);
            Directory.CreateDirectory(targetFolder);

            // Create the full file path and assign the stream.
            string filePath = Path.Combine(targetFolder, options.DefaultPath);
            options.Stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error initializing stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
        }
    }

    // Close the stream after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            options.Stream?.Close();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error closing stream for resource '{options.DefaultPath}': {ex.Message}");
            throw;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Output folder and HTML file.
        string outputFolder = "output";
        string outputHtmlPath = Path.Combine(outputFolder, "output.html");

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options with the custom stream provider.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            htmlOptions.StreamProvider = new CustomStreamProvider();

            // Save the diagram as HTML; resources will be routed by the provider.
            diagram.Save(outputHtmlPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}