using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first non-deleted shape to duplicate
                Shape? sourceShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        sourceShape = shape;
                        break;
                    }
                }

                if (sourceShape == null)
                {
                    Console.Error.WriteLine("No suitable shape found to duplicate.");
                    return;
                }

                // Determine the master name for the new shapes
                string masterName = sourceShape.Master?.Name ?? "Rectangle";

                // Store original shape geometry
                double origPinX = sourceShape.XForm.PinX.Value;
                double origPinY = sourceShape.XForm.PinY.Value;
                double origWidth = sourceShape.XForm.Width.Value;
                double origHeight = sourceShape.XForm.Height.Value;

                // Number of duplicates and offset increments (in inches)
                int copyCount = 5;
                double offsetX = 1.0;
                double offsetY = 1.0;

                // Retrieve source text once
                string sourceText = sourceShape.Text?.Value?.Text ?? string.Empty;

                // Create duplicates with incremental offsets
                for (int i = 1; i <= copyCount; i++)
                {
                    double newPinX = origPinX + i * offsetX;
                    double newPinY = origPinY + i * offsetY;

                    // Add a new shape based on the same master
                    long newShapeId = page.AddShape(newPinX, newPinY, masterName, false);

                    // Retrieve the newly added shape
                    Shape newShape = page.Shapes.GetShape(newShapeId);

                    // Set size to match the source shape
                    newShape.XForm.Width.Value = origWidth;
                    newShape.XForm.Height.Value = origHeight;

                    // Copy text if the source shape has any
                    if (!string.IsNullOrEmpty(sourceText))
                    {
                        // Clear any existing text and add the source text
                        newShape.Text.Value.Clear();
                        newShape.Text.Value.Add(new Txt(sourceText));
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}