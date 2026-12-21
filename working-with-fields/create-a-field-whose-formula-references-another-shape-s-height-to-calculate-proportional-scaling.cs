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
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Variables to hold the source and target shapes
                Shape sourceShape = null;
                Shape targetShape = null;

                // Search all pages and shapes for the shapes with the specified NameU values
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.NameU == "SourceShape")
                        {
                            sourceShape = shape;
                        }
                        else if (shape.NameU == "TargetShape")
                        {
                            targetShape = shape;
                        }

                        // Break early if both shapes have been found
                        if (sourceShape != null && targetShape != null)
                            break;
                    }

                    if (sourceShape != null && targetShape != null)
                        break;
                }

                // Ensure both shapes were located
                if (sourceShape == null)
                {
                    Console.Error.WriteLine("Source shape with NameU 'SourceShape' not found.");
                    return;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("Target shape with NameU 'TargetShape' not found.");
                    return;
                }

                // Create a new field to be added to the target shape
                Field field = new Field();

                // Set the field type to Undefined (required for custom formulas)
                field.Type.Value = TypeFieldValue.Undefined;

                // Build the formula that references the source shape's Height.
                // Example: use half of the source shape's height.
                field.Value.Ufev.F = $"Sheet.{sourceShape.ID}!Height*0.5";

                // Set the unit to Undefined (default)
                field.Value.Ufev.Unit = MeasureConst.Undefined;

                // Add the field to the target shape's Fields collection
                targetShape.Fields.Add(field);

                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}