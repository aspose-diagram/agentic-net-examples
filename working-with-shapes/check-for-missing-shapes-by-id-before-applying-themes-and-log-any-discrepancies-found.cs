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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Expected shape IDs that should be present before applying the theme
        long[] expectedShapeIds = new long[] { 1, 2, 3, 4, 5 };

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Check each expected shape ID on the current page
                    foreach (long shapeId in expectedShapeIds)
                    {
                        // Retrieve the shape by ID
                        Shape shape = page.Shapes.GetShape(shapeId);

                        // If shape is missing or logically deleted, log the discrepancy
                        if (shape == null || shape.Del == BOOL.True)
                        {
                            Console.WriteLine($"Missing or deleted shape with ID {shapeId} on page {page.ID}");
                        }
                    }

                    // Apply a preset theme to the page after validation
                    page.PresetTheme = PresetThemeValue.Bubble;
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}