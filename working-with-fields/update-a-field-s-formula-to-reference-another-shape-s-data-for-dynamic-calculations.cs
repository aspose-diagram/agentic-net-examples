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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Find the source shape (the shape whose data will be referenced)
            Shape? sourceShape = FindShapeByName(diagram, "SourceShape");
            if (sourceShape == null)
            {
                Console.Error.WriteLine("Source shape not found.");
                return;
            }

            // Find the target shape (the shape containing the field to update)
            Shape? targetShape = FindShapeByName(diagram, "TargetShape");
            if (targetShape == null)
            {
                Console.Error.WriteLine("Target shape not found.");
                return;
            }

            // Ensure the target shape has at least one field
            if (targetShape.Fields == null || targetShape.Fields.Count == 0)
            {
                Console.Error.WriteLine("Target shape does not contain any fields to update.");
                return;
            }

            // Update the first field's formula to reference the source shape's Data1 property
            // Visio formula syntax: =Sheet.<ShapeID>!Data1
            Field field = targetShape.Fields[0];
            field.Value.Ufev.F = $"=Sheet.{sourceShape.ID}!Data1";
            // Optionally clear the unit (set to Undefined)
            field.Value.Ufev.Unit = MeasureConst.Undefined;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper method to locate a shape by its NameU across all pages
    private static Shape? FindShapeByName(Diagram diagram, string nameU)
    {
        foreach (Page page in diagram.Pages)
        {
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shape = page.Shapes[i];
                if (shape.NameU == nameU)
                {
                    return shape;
                }
            }
        }
        return null;
    }
}