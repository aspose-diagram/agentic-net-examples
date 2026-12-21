using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";
        // Output HTML file path.
        string outputPath = "output.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Set whether comments should be exported to HTML.
        bool includeComments = true; // Change to false to exclude comments.

        try
        {
            // Load the Visio diagram.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Enable or disable comment export.
                htmlOptions.IsExportComments = includeComments;

                // Save the diagram as HTML with the specified options.
                diagram.Save(outputPath, htmlOptions);
            }

            Console.WriteLine($"Diagram saved to HTML successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}