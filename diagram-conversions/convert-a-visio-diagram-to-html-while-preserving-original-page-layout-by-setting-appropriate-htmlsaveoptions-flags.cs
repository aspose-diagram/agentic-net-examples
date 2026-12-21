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
        // Output folder for HTML files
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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page to export it as a separate HTML file
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Configure HTML save options for the current page
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions
                    {
                        // Do not export hidden pages
                        ExportHiddenPage = false,
                        // Do not export comments
                        IsExportComments = false,
                        // Export a single page at a time
                        PageIndex = i,
                        PageCount = 1,
                        // Keep toolbar and title (optional, can be adjusted)
                        SaveToolBar = true,
                        SaveTitle = true,
                        // Export each page as a separate file
                        SaveAsSingleFile = false
                    };

                    // Build output file name for the current page
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.html");

                    // Save the current page to HTML using the configured options
                    diagram.Save(outputPath, htmlOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}