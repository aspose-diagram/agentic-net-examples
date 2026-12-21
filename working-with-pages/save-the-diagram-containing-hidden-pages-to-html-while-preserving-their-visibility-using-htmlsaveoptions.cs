using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing hidden pages.
        string inputPath = "input.vsdx";
        // Output HTML file that will include hidden pages.
        string outputPath = "output.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options to export hidden pages.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.ExportHiddenPage = true;

                // Save the diagram as HTML while preserving hidden pages.
                diagram.Save(outputPath, htmlOptions);
            }

            Console.WriteLine($"Diagram saved to HTML successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}