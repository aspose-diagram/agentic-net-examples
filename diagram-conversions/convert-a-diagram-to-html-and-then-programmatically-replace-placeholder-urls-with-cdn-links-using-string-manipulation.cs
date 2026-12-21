using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output HTML file path
        string outputHtmlPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram and export to HTML
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML export options (default settings)
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                // Export the whole diagram to a single HTML file
                diagram.Save(outputHtmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram to HTML conversion: {ex.Message}");
            return;
        }

        // Replace placeholder URLs with CDN links in the generated HTML
        try
        {
            // Read the generated HTML content
            string htmlContent = File.ReadAllText(outputHtmlPath);

            // Define placeholder and CDN replacement strings
            const string placeholderUrl = "PLACEHOLDER_URL";
            const string cdnUrl = "https://cdn.example.com";

            // Perform the replacement
            string updatedContent = htmlContent.Replace(placeholderUrl, cdnUrl);

            // Write the updated HTML back to the file
            File.WriteAllText(outputHtmlPath, updatedContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during placeholder replacement: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagram successfully converted to HTML and placeholders replaced.");
    }
}