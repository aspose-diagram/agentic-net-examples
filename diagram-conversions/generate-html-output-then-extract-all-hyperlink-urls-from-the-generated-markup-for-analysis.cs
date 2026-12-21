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
        // Output HTML file path
        string outputHtmlPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options (default settings)
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Save the diagram as HTML
                diagram.Save(outputHtmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
            return;
        }

        // Verify the HTML output was created
        if (!File.Exists(outputHtmlPath))
        {
            Console.Error.WriteLine($"Failed to create HTML output: {outputHtmlPath}");
            return;
        }

        try
        {
            // Read the generated HTML markup
            string htmlContent = File.ReadAllText(outputHtmlPath);

            // Extract all hyperlink URLs using a regular expression
            Regex hrefRegex = new Regex(@"href\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);
            MatchCollection matches = hrefRegex.Matches(htmlContent);

            Console.WriteLine("Extracted hyperlink URLs:");
            foreach (Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    string url = match.Groups[1].Value;
                    Console.WriteLine(url);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during hyperlink extraction: {ex.Message}");
        }
    }
}