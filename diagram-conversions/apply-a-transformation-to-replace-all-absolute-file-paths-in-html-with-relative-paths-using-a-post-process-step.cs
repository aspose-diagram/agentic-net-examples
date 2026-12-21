using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for generated HTML files
        string outputFolder = "output";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Export each page as a separate HTML file
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                    htmlOptions.PageIndex = i;          // Export current page
                    htmlOptions.PageCount = 1;          // Single page per file
                    htmlOptions.SaveToolBar = false;    // Hide toolbar (plain bool)

                    string htmlPath = Path.Combine(outputFolder, $"page_{i + 1}.html");
                    diagram.Save(htmlPath, htmlOptions);
                }
            }

            // Post‑process: replace absolute paths with relative paths in generated HTML files
            string absolutePath = Path.GetFullPath(outputFolder);
            foreach (string htmlFile in Directory.GetFiles(outputFolder, "*.html"))
            {
                try
                {
                    string content = File.ReadAllText(htmlFile);
                    // Replace occurrences of the absolute output folder path with a relative dot
                    string updated = content.Replace(absolutePath, ".");
                    if (!string.Equals(content, updated))
                    {
                        File.WriteAllText(htmlFile, updated);
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing file {htmlFile}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}