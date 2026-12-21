using System;
using System.IO;
using System.Linq;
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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the text fragment to search for (case-sensitive)
            const string searchText = "Target";

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Select shapes whose text contains the specified fragment
                var matchingShapes = page.Shapes
                    .Cast<Shape>()
                    .Where(s =>
                    {
                        string txt = s.Text?.Value?.ToString() ?? string.Empty;
                        return txt.Contains(searchText);
                    })
                    .ToList();

                // Apply a preset theme quickstyle to each matching shape
                foreach (Shape shape in matchingShapes)
                {
                    // Set the preset theme, variant, and quickstyle (write‑only properties)
                    shape.PresetTheme = PresetThemeValue.Bubble;
                    shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                    shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}