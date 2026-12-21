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
        // Output HTML file
        string outputPath = "output.html";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set up HTML export options to embed all resources in a single file
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.SaveAsSingleFile = true;   // embed images, CSS, scripts
                htmlOptions.SaveToolBar = false;       // hide the default toolbar
                htmlOptions.SaveTitle = true;          // include diagram title in HTML

                // Export the diagram to HTML
                diagram.Save(outputPath, htmlOptions);
                Console.WriteLine($"Diagram exported to HTML: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML export: {ex.Message}");
        }
    }
}