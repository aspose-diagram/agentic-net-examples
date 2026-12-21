using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing a shape to test.
        string inputPath = "input.vsdx";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable).
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page.
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape.
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the page.
                Shape shape = page.Shapes[0];

                // Skip shapes that are marked for deletion.
                if (shape.Del == BOOL.True)
                {
                    Console.Error.WriteLine("The selected shape is marked for deletion.");
                    return;
                }

                // Capture theme‑related visual properties before applying the quickstyle.
                string fillForegndBefore = shape.Fill.FillForegnd.Value;
                string lineColorBefore = shape.Line.LineColor.Value;

                // Apply a preset theme, variant, and quickstyle to the shape.
                shape.PresetTheme = PresetThemeValue.Bubble;
                shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
                shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle2;

                // Capture the same visual properties after the quickstyle is applied.
                string fillForegndAfter = shape.Fill.FillForegnd.Value;
                string lineColorAfter = shape.Line.LineColor.Value;

                // Compare fill color before and after.
                if (!fillForegndBefore.Equals(fillForegndAfter, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Fill color changed from {fillForegndBefore} to {fillForegndAfter}.");
                }
                else
                {
                    throw new Exception("Fill color did not change after applying the quickstyle.");
                }

                // Compare line color before and after.
                if (!lineColorBefore.Equals(lineColorAfter, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Line color changed from {lineColorBefore} to {lineColorAfter}.");
                }
                else
                {
                    throw new Exception("Line color did not change after applying the quickstyle.");
                }

                // Save the modified diagram to verify the changes visually.
                string outputPath = "output.vsdx";
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Modified diagram saved to {outputPath}.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}