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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the preset theme to apply
            PresetThemeValue presetTheme = PresetThemeValue.Bubble;

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Apply the preset theme to the page
                page.PresetTheme = presetTheme;

                // Log the theme application for the page
                Console.WriteLine($"Applied preset theme '{presetTheme}' to page '{page.NameU}'.");

                // Iterate through each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Apply the preset theme to the shape
                    shape.PresetTheme = presetTheme;

                    // Log the theme application for the shape
                    Console.WriteLine($"Applied preset theme '{presetTheme}' to shape ID {shape.ID} on page '{page.NameU}'.");
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}