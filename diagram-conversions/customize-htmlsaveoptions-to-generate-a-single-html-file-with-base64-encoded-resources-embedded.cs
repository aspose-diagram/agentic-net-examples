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
        // Output HTML file with embedded resources
        string outputPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options for a single file with base64 resources
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.SaveAsSingleFile = true;          // Embed all resources as base64
                htmlOptions.ExportHiddenPage = false;        // Do not export hidden pages (optional)

                // Save the diagram as a single HTML file
                diagram.Save(outputPath, htmlOptions);
                Console.WriteLine($"Diagram successfully saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML export: {ex.Message}");
        }
    }
}