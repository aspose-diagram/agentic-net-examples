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

            // Ensure there is at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Find the first shape on the page
            Shape? targetShape = null;
            foreach (Shape s in page.Shapes)
            {
                targetShape = s;
                break;
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine("No shapes found on the first page.");
                return;
            }

            // Store original geometry to preserve alignment after theme change
            double originalPinX = targetShape.XForm.PinX.Value;
            double originalPinY = targetShape.XForm.PinY.Value;
            double originalWidth = targetShape.XForm.Width.Value;
            double originalHeight = targetShape.XForm.Height.Value;

            // Apply a preset theme to the shape (write‑only property)
            targetShape.PresetTheme = PresetThemeValue.Bubble;
            targetShape.PresetThemeVariant = PresetThemeVariantValue.Variant1;

            // Optionally apply the same theme to the page for consistency
            page.PresetTheme = PresetThemeValue.Bubble;
            page.PresetThemeVariant = PresetThemeVariantValue.Variant1;

            // Restore original geometry to keep the shape aligned as before
            targetShape.XForm.PinX.Value = originalPinX;
            targetShape.XForm.PinY.Value = originalPinY;
            targetShape.XForm.Width.Value = originalWidth;
            targetShape.XForm.Height.Value = originalHeight;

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