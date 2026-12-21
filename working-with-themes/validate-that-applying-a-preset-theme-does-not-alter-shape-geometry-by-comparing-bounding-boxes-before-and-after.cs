using System;
using System.IO;
using System.Collections.Generic;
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
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Store original geometry of each non-deleted shape
            var originalGeometry = new Dictionary<long, (double PinX, double PinY, double Width, double Height)>();
            foreach (Shape shape in page.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Capture geometry values
                double pinX = shape.XForm.PinX.Value;
                double pinY = shape.XForm.PinY.Value;
                double width = shape.XForm.Width.Value;
                double height = shape.XForm.Height.Value;

                originalGeometry[shape.ID] = (pinX, pinY, width, height);
            }

            // Apply a preset theme to the page
            page.PresetTheme = PresetThemeValue.Bubble;

            // Compare geometry after theme application
            foreach (Shape shape in page.Shapes)
            {
                if (shape.Del == BOOL.True)
                    continue;

                if (!originalGeometry.TryGetValue(shape.ID, out var original))
                {
                    Console.Error.WriteLine($"Shape ID {shape.ID} was not captured before theme application.");
                    continue;
                }

                double newPinX = shape.XForm.PinX.Value;
                double newPinY = shape.XForm.PinY.Value;
                double newWidth = shape.XForm.Width.Value;
                double newHeight = shape.XForm.Height.Value;

                // Check for any differences
                if (newPinX != original.PinX ||
                    newPinY != original.PinY ||
                    newWidth != original.Width ||
                    newHeight != original.Height)
                {
                    throw new Exception($"Geometry changed for shape ID {shape.ID} after applying theme.");
                }
            }

            // Save the diagram after applying the theme (optional)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            Console.WriteLine("Theme applied successfully and shape geometry remained unchanged.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}