using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output HTML file for the shape
        string outputHtmlPath = "shape.html";
        // Output CSS file that will contain extracted styles
        string outputCssPath = "shape.css";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            Shape shape = page.Shapes[0];

            // Export the shape to HTML using default HTMLSaveOptions
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            shape.ToHTML(outputHtmlPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
            return;
        }

        try
        {
            // Read the generated HTML content
            string htmlContent = File.ReadAllText(outputHtmlPath);

            // Regex to find inline style attributes
            Regex styleRegex = new Regex(@"style\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase);
            MatchCollection matches = styleRegex.Matches(htmlContent);

            // Dictionary to map unique style strings to generated class names
            var styleToClass = new System.Collections.Generic.Dictionary<string, string>();
            var cssBuilder = new StringBuilder();
            int classCounter = 1;

            // Build CSS classes for each distinct style
            foreach (Match match in matches)
            {
                string styleValue = match.Groups[1].Value.Trim();
                if (!styleToClass.ContainsKey(styleValue))
                {
                    string className = $"style{classCounter}";
                    styleToClass[styleValue] = className;
                    cssBuilder.AppendLine($".{className} {{{styleValue}}}");
                    classCounter++;
                }
            }

            // Replace inline style attributes with class attributes
            string updatedHtml = styleRegex.Replace(htmlContent, m =>
            {
                string styleVal = m.Groups[1].Value.Trim();
                if (styleToClass.TryGetValue(styleVal, out string className))
                {
                    return $"class=\"{className}\"";
                }
                return m.Value; // fallback, should not happen
            });

            // Insert link to external CSS file inside the <head> element
            string linkTag = $"<link rel=\"stylesheet\" href=\"{Path.GetFileName(outputCssPath)}\" />";
            Regex headRegex = new Regex(@"<head\s*>", RegexOptions.IgnoreCase);
            updatedHtml = headRegex.Replace(updatedHtml, $"<head>\n    {linkTag}");

            // Write the modified HTML back to the file
            File.WriteAllText(outputHtmlPath, updatedHtml);

            // Write the generated CSS to the external stylesheet file
            File.WriteAllText(outputCssPath, cssBuilder.ToString());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing HTML/CSS files: {ex.Message}");
        }
    }
}