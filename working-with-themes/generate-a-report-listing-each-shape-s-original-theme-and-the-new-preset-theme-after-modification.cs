using System;
using System.IO;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output Visio file after theme changes.
        string outputPath = "output.vsdx";
        // Output text report file.
        string outputReportPath = "theme_report.txt";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Prepare a StringBuilder for the report.
        StringBuilder reportBuilder = new StringBuilder();
        reportBuilder.AppendLine("ShapeID,OriginalTheme,NewTheme");

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page.
                for (int pageIdx = 0; pageIdx < diagram.Pages.Count; pageIdx++)
                {
                    Page page = diagram.Pages[pageIdx];

                    // Apply a new preset theme to the page.
                    // Original page theme cannot be read (write‑only), so we record it as N/A.
                    page.PresetTheme = PresetThemeValue.Bubble;
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;

                    // Iterate through each shape on the page.
                    for (int shapeIdx = 0; shapeIdx < page.Shapes.Count; shapeIdx++)
                    {
                        Shape shape = page.Shapes[shapeIdx];

                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        long shapeId = shape.ID;

                        // Apply a new preset theme to the shape.
                        // Original shape theme cannot be read (write‑only), so we record it as N/A.
                        shape.PresetTheme = PresetThemeValue.Bubble;
                        shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;

                        // Record the new theme name.
                        string newThemeName = "Bubble";

                        // Append a line to the report.
                        reportBuilder.AppendLine($"{shapeId},N/A,{newThemeName}");
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Write the report to the output file.
            File.WriteAllText(outputReportPath, reportBuilder.ToString());
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}