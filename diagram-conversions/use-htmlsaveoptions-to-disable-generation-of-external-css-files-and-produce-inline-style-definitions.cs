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
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options to embed all resources inline
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                // Save as a single file to avoid external CSS files
                htmlOptions.SaveAsSingleFile = true; // inline styles
                // Optional: hide toolbar and title
                htmlOptions.SaveToolBar = false;
                htmlOptions.SaveTitle = false;

                // Save the diagram as HTML with the configured options
                diagram.Save(outputPath, htmlOptions);
                Console.WriteLine($"Diagram successfully saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
