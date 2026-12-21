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

            // Assume the first page contains the target group shape
            Page page = diagram.Pages[0];

            // Find the first group shape on the page
            Shape? groupShape = null;
            foreach (Shape shape in page.Shapes)
            {
                if (shape.Type == TypeValue.Group)
                {
                    groupShape = shape;
                    break;
                }
            }

            if (groupShape == null)
            {
                Console.Error.WriteLine("No group shape found on the first page.");
                return;
            }

            // Apply a preset theme and variant to the group shape itself
            groupShape.PresetTheme = PresetThemeValue.Bubble;
            groupShape.PresetThemeVariant = PresetThemeVariantValue.Variant1;

            // Iterate through child shapes of the group and set the same variant
            foreach (Shape child in groupShape.Shapes)
            {
                // Skip logically deleted shapes
                if (child.Del == BOOL.True)
                    continue;

                // Apply the same preset theme variant to each child shape
                child.PresetTheme = PresetThemeValue.Bubble;
                child.PresetThemeVariant = PresetThemeVariantValue.Variant1;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}