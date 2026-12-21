using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (multi‑page diagram)
        string inputPath = "input.vsdx";

        // Output folder where separate HTML files will be saved
        string outputFolder = "output";

        // Verify that the input file exists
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
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Configure HTML save options for a single page
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                    htmlOptions.PageIndex = i;   // zero‑based page index
                    htmlOptions.PageCount = 1;   // export only this page
                    htmlOptions.ExportHiddenPage = false; // optional: do not export hidden pages

                    // Build the output file name for the current page
                    string outputPath = outputFolder + "/page_" + (i + 1) + ".html";

                    // Save the current page as an individual HTML file
                    diagram.Save(outputPath, htmlOptions);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}