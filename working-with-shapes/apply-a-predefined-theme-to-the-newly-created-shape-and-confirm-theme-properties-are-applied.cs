using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Add a new page to the diagram.
            Page page = new Page();
            diagram.Pages.Add(page);

            // Add a rectangle shape to the page.
            // Parameters: pinX, pinY, master name, isCalculate (set to false for simplicity).
            long shapeId = page.AddShape(2.0, 2.0, "Rectangle", false);

            // Retrieve the newly added shape using its ID.
            Shape shape = page.Shapes.GetShape(shapeId);

            // Apply a predefined theme to the shape.
            shape.PresetTheme = PresetThemeValue.Bubble;
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

            // Confirm that the theme properties were set (write‑only, so we rely on successful assignment).
            Console.WriteLine("Theme applied to shape: PresetTheme=Bubble, Variant=Variant1, QuickStyle=VariantStyle1");

            // Save the diagram to the specified output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}