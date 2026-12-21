using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output thumbnail paths
        string beforeThumbPath = "before.png";
        string afterThumbPath = "after.png";
        // Output diagram path after theme application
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

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("First page contains no shapes.");
                return;
            }

            // Retrieve the first shape (skip logically deleted shapes)
            Shape shape = null;
            foreach (Shape s in page.Shapes)
            {
                if (s.Del == BOOL.False)
                {
                    shape = s;
                    break;
                }
            }

            if (shape == null)
            {
                Console.Error.WriteLine("No non-deleted shape found on the first page.");
                return;
            }

            // Render thumbnail before applying theme
            shape.ToImage(beforeThumbPath, new ImageSaveOptions(SaveFileFormat.Png));

            // Apply a preset theme to the shape
            shape.PresetTheme = PresetThemeValue.Clouds;
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

            // Render thumbnail after applying theme
            shape.ToImage(afterThumbPath, new ImageSaveOptions(SaveFileFormat.Png));

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}