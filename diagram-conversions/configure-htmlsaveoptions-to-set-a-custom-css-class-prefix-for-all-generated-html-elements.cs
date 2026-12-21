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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create HTML save options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // The Aspose.Diagram API does not provide a property to set a custom CSS class prefix.
                // This comment documents the limitation and proceeds with default options.

                // Example of setting other available options (optional)
                htmlOptions.ExportHiddenPage = false; // Do not export hidden pages
                htmlOptions.SaveToolBar = false;      // Hide the toolbar in generated HTML

                // Save the diagram as HTML using the configured options
                diagram.Save(outputPath, htmlOptions);
            }

            Console.WriteLine($"Diagram successfully saved to HTML: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}