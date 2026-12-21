using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page and one shape
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Page page = diagram.Pages[0];
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Get the first shape on the first page
                Shape shape = page.Shapes[0];

                // Apply a preset theme to the shape
                shape.PresetTheme = PresetThemeValue.Bubble;
                shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
                shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle2;

                // Configure a simple drop shadow to enhance visual depth
                shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;          // Enable simple shadow
                shape.Fill.ShdwForegnd.Value = "#000000";                           // Shadow color (black)
                shape.Fill.ShdwForegndTrans.Value = 0.3;                            // 30% transparency
                shape.Fill.ShapeShdwOffsetX.Value = 0.1;                            // Horizontal offset (in inches)
                shape.Fill.ShapeShdwOffsetY.Value = 0.1;                            // Vertical offset (in inches)

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}