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
            // Load the diagram using a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Example of existing options
                htmlOptions.ExportHiddenPage = false;
                htmlOptions.SaveToolBar = false;
                htmlOptions.SaveTitle = true;

                // TODO: Set maximum image dimensions for HTML export if supported by HTMLSaveOptions.
                // Aspose.Diagram currently does not expose properties for limiting image size directly.
                // If such properties become available, assign them here, e.g.,
                // htmlOptions.MaxImageWidth = 800;
                // htmlOptions.MaxImageHeight = 600;

                // Save the diagram as HTML with the configured options
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}