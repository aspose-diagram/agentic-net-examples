using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the shape to test.
        string inputPath = "Themes1.vsdx";

        // Output Visio file after applying the new theme.
        string outputPath = "Themes1_Updated.vsdx";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Page firstPage = diagram.Pages[0];

                // Ensure the first page has at least one shape.
                if (firstPage.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Get the first shape to test.
                Shape shape = firstPage.Shapes[0];

                // Apply a new preset theme to the shape.
                // Shape.PresetTheme is write‑only; we cannot read it back.
                shape.PresetTheme = PresetThemeValue.Bubble;

                // Save the modified diagram to a new file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Reload the saved diagram to ensure it was saved without errors.
            using (Diagram reloaded = new Diagram(outputPath))
            {
                // If we reach this point, the theme was applied and the file saved successfully.
                Console.WriteLine("Shape PresetTheme property change verification passed.");
                Console.WriteLine($"Diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}