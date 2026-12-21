using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output HTML file path
        string outputPath = "output.html";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram within a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options to embed CSS and resources into a single HTML file
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.SaveAsSingleFile = true; // Embed CSS and images (changed from BOOL.True to true)
                htmlOptions.ExportHiddenPage = false;    // Do not export hidden pages

                // Save the diagram as HTML with the configured options
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
