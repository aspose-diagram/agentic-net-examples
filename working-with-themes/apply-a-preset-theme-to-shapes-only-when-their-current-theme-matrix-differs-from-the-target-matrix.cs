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

            // Define target theme matrix values
            // These values represent the desired style and color matrices.
            // Adjust as needed for your specific theme requirements.
            PresetStyleMatricsValue targetStyle = PresetStyleMatricsValue.Style2;
            PresetColorMatricsValue targetColor = PresetColorMatricsValue.Color7;

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // NOTE:
                    // Aspose.Diagram does not provide a read accessor for the current theme matrix,
                    // so we cannot directly compare the existing matrix with the target.
                    // As a practical approach, we apply the target theme matrix to every shape.
                    // In environments where the current matrix can be read, replace this block
                    // with a proper comparison before applying the theme.

                    // Apply preset theme to the shape
                    shape.PresetTheme = PresetThemeValue.Bubble;
                    shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                    shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

                    // Apply the specific style and color matrices
                    shape.SetPresetThemeStyleMatrics(targetStyle, targetColor);
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}