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
        // Output folder for HTML pages
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Set footer to include page numbers (Visio field codes)
            diagram.HeaderFooter.FooterRight = "Page &p of &P";

            // Loop through each page and export as a separate HTML file
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Configure HTML save options for a single page
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.PageIndex = i;      // Zero‑based page index
                htmlOptions.PageCount = 1;      // Export only this page
                htmlOptions.ExportHiddenPage = false; // Do not export hidden pages

                // Build output file name
                string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.html");

                // Save the current page as HTML
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}