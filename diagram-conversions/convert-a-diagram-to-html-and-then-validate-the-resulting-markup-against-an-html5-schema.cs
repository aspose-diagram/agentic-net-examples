using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output HTML file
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
                // Configure HTML export options (default PNG images)
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Save the entire diagram as a single HTML file
                diagram.Save(outputHtmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram conversion: {ex.Message}");
            return;
        }

        // Validate the generated HTML markup (basic checks for HTML5 structure)
        try
        {
            if (!File.Exists(outputHtmlPath))
            {
                Console.Error.WriteLine($"Output HTML file was not created: {outputHtmlPath}");
                return;
            }

            string htmlContent = File.ReadAllText(outputHtmlPath);

            bool hasDoctype = htmlContent.IndexOf("<!DOCTYPE html>", StringComparison.OrdinalIgnoreCase) >= 0;
            bool hasHtmlTag = htmlContent.IndexOf("<html", StringComparison.OrdinalIgnoreCase) >= 0;

            if (hasDoctype && hasHtmlTag)
            {
                Console.WriteLine("HTML validation passed: document contains HTML5 doctype and <html> tag.");
            }
            else
            {
                Console.Error.WriteLine("HTML validation failed: missing HTML5 doctype or <html> tag.");
                // Optionally, throw to indicate failure
                // throw new Exception("Invalid HTML5 markup.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML validation: {ex.Message}");
        }
    }
}