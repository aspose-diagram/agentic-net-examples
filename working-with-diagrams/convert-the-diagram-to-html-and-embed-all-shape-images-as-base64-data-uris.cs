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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML export options to embed images as Base64 data URIs
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.SaveAsSingleFile = true;          // Embed all resources in a single HTML file
                htmlOptions.SaveToolBar = false;              // Optional: hide toolbar for cleaner output
                htmlOptions.SaveTitle = true;                 // Optional: include title

                // Export the entire diagram to HTML with the configured options
                diagram.Save(outputPath, htmlOptions);
            }

            Console.WriteLine($"Diagram successfully exported to HTML: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}