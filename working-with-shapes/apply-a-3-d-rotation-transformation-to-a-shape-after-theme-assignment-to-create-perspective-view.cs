using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the Visio diagram from the input file
            Diagram diagram = new Diagram(inputPath);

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

            // Retrieve the first shape on the first page
            Shape shape = page.Shapes[0];

            // Apply a preset theme to the shape
            shape.PresetTheme = PresetThemeValue.Bubble;
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle2;

            // Apply 3‑D rotation properties to create a perspective view
            shape.ThreeDFormat.RotationType.Value = RotationTypeValue.Perspective;
            shape.ThreeDFormat.RotationXAngle.Value = 30.0; // Rotate 30° around X‑axis
            shape.ThreeDFormat.RotationYAngle.Value = 30.0; // Rotate 30° around Y‑axis
            shape.ThreeDFormat.RotationZAngle.Value = 0.0;  // No Z‑axis rotation
            shape.ThreeDFormat.KeepTextFlat.Value = BOOL.True; // Keep text flat while rotating

            // Save the modified diagram to the output file in VSDX format
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}