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
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output HTML file that will contain pages 2 through 4.
        string outputPath = "output.html";

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure HTML save options to export a custom page range.
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            // PageIndex is zero‑based; set to 1 to start from page 2.
            htmlOptions.PageIndex = 1;
            // Export three pages (pages 2, 3, and 4).
            htmlOptions.PageCount = 3;

            // Save the selected page range to HTML.
            diagram.Save(outputPath, htmlOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML export: {ex.Message}");
        }
    }
}