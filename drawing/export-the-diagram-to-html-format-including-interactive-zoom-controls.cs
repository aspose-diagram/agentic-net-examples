using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output HTML file
        string outputPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram and export to HTML with interactive toolbar (zoom controls)
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML export options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                // Enable toolbar which provides zoom controls
                htmlOptions.SaveToolBar = true;
                // Include title in the generated HTML
                htmlOptions.SaveTitle = true;
                // Do not export hidden pages
                htmlOptions.ExportHiddenPage = false;
                // Do not export comments
                htmlOptions.IsExportComments = false;

                // Save the diagram as HTML
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML export: {ex.Message}");
        }
    }
}