using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Paths for the source diagram, template diagram, and the resulting HTML file
        string inputPath = "input.vsdx";
        string templatePath = "template.vstx";
        string outputPath = "output.html";

        // Verify that the input files exist before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template file does not exist: {templatePath}");
            return;
        }

        try
        {
            // Load the source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Load the template diagram
                using (Diagram templateDiagram = new Diagram(templatePath))
                {
                    // Merge the template diagram into the source diagram
                    sourceDiagram.Combine(templateDiagram);
                }

                // Configure HTML export options to embed resources in a single file
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions
                {
                    SaveAsSingleFile = true,
                    SaveToolBar = false,
                    SaveTitle = true
                };

                // Save the merged diagram as HTML
                sourceDiagram.Save(outputPath, htmlOptions);
            }

            // Embed custom CSS into the generated HTML file
            if (File.Exists(outputPath))
            {
                string htmlContent = File.ReadAllText(outputPath);
                string customCss = @"
<style>
/* Embedded custom CSS */
body { font-family: Arial, Helvetica, sans-serif; margin: 0; padding: 0; }
.diagram-container { max-width: 100%; overflow: auto; }
</style>
";
                // Insert the CSS right after the opening <head> tag
                string modifiedHtml = htmlContent.Replace("<head>", "<head>" + customCss);
                File.WriteAllText(outputPath, modifiedHtml);
            }
            else
            {
                Console.Error.WriteLine($"Failed to generate HTML output: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}