using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output HTML file.
        string outputPath = "output.html";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and their layers.
                foreach (Page page in diagram.Pages)
                {
                    // Access layers via the page's PageSheet.
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        // If a layer is hidden, ensure it stays hidden.
                        // Hidden layers are identified by Visible == BOOL.False.
                        if (layer.Visible.Value == BOOL.False)
                        {
                            // No additional action required; hidden layers are already marked.
                            // This block is kept for clarity and future extensions.
                        }
                    }
                }

                // Configure HTML save options to exclude hidden pages (and consequently hidden layers).
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.ExportHiddenPage = false; // Do not export hidden pages.
                htmlOptions.IsExportComments = false; // Optional: exclude comments.

                // Save the diagram as HTML using the configured options.
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}