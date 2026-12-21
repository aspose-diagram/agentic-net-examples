using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output folder for HTML and resources
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML export with a custom stream provider to control resource locations
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = new HtmlStreamProvider(outputFolder);

                // Save the diagram as HTML (first page)
                string htmlPath = Path.Combine(outputFolder, "index.html");
                diagram.Save(htmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram conversion: {ex.Message}");
            return;
        }

        // Validate that all external resources referenced in generated HTML files exist
        try
        {
            // Regex to capture src and href attribute values
            Regex resourceRegex = new Regex(@"(?:src|href)\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);

            // Iterate over all HTML files in the output folder
            foreach (string htmlFile in Directory.GetFiles(outputFolder, "*.html"))
            {
                string htmlContent = File.ReadAllText(htmlFile);
                foreach (Match match in resourceRegex.Matches(htmlContent))
                {
                    string relativePath = match.Groups[1].Value;

                    // Skip absolute URLs (http, https, data, etc.)
                    if (relativePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        relativePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                        relativePath.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Resolve the resource path relative to the HTML file location
                    string resourcePath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(htmlFile) ?? outputFolder, relativePath));

                    if (!File.Exists(resourcePath))
                    {
                        Console.Error.WriteLine($"Missing resource referenced in '{Path.GetFileName(htmlFile)}': {relativePath}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during resource validation: {ex.Message}");
        }
    }
}

// Custom stream provider to direct HTML resources into a specific folder
class HtmlStreamProvider : IStreamProvider
{
    private readonly string _baseFolder;

    public HtmlStreamProvider(string baseFolder)
    {
        _baseFolder = baseFolder;
    }

    public void InitStream(StreamProviderOptions options)
    {
        // Use the default path provided by Aspose as the file name
        string fileName = options.DefaultPath;
        string fullPath = Path.Combine(_baseFolder, fileName);

        // Ensure the target directory exists
        string dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Assign a writable file stream to the options
        options.Stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
    }

    public void CloseStream(StreamProviderOptions options)
    {
        // Close and dispose the stream if it was created
        options.Stream?.Close();
        options.Stream?.Dispose();
    }
}