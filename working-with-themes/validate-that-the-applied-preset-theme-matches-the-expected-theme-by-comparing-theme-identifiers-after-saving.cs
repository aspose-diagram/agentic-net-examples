using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the diagram to modify.
        string inputPath = "Themes1.vsdx";
        // Output file where the modified diagram will be saved.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Apply a preset theme to the first page.
                Page page = diagram.Pages[0];
                page.PresetTheme = PresetThemeValue.Bubble;
                page.PresetThemeVariant = PresetThemeVariantValue.Variant1;

                // Save the modified diagram to the output path.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Reload the saved diagram to verify the applied theme.
            using (Diagram reloadedDiagram = new Diagram(outputPath))
            {
                // TODO: Implement validation of the applied preset theme identifier.
                // The Aspose.Diagram API does not provide a read accessor for PresetTheme,
                // so a direct comparison is not possible with the current version.
                // Add validation logic here when the API supports reading the applied theme.
                Console.WriteLine("Diagram saved and reloaded successfully. Theme validation pending implementation.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}