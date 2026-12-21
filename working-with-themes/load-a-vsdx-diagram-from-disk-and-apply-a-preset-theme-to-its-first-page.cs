using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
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
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count > 0)
                {
                    // Access the first page
                    Page page = diagram.Pages[0];

                    // Apply a preset theme to the page
                    page.PresetTheme = PresetThemeValue.Bubble;

                    // Optionally set a theme variant
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;

                    // Save the modified diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                else
                {
                    Console.Error.WriteLine("The diagram contains no pages to apply a theme.");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}