using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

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
            // Load the source diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page (assumes at least one page exists)
                Page page = diagram.Pages[0];

                // Find a shape to clone (skip connectors based on master name)
                Shape originalShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    // Simple check: skip shapes whose master name is "Dynamic connector"
                    if (shape.Master != null && shape.Master.Name == "Dynamic connector")
                        continue;

                    originalShape = shape;
                    break;
                }

                if (originalShape == null)
                {
                    Console.Error.WriteLine("No suitable shape found to clone.");
                    return;
                }

                // Create a new shape instance and copy the original shape's data
                Shape clonedShape = new Shape();
                clonedShape.Copy(originalShape);

                // Add the cloned shape to the page and obtain its new ID
                long clonedShapeId = page.Shapes.Add(clonedShape);
                Shape insertedClonedShape = page.Shapes.GetShape(clonedShapeId);

                // Offset the cloned shape position to avoid overlap
                insertedClonedShape.XForm.PinX.Value = originalShape.XForm.PinX.Value + 2.0;
                insertedClonedShape.XForm.PinY.Value = originalShape.XForm.PinY.Value + 2.0;

                // Preserve gluing: find all connector shapes glued to the original shape
                foreach (Shape possibleConnector in page.Shapes)
                {
                    // Identify connectors by master name "Dynamic connector"
                    if (possibleConnector.Master == null || possibleConnector.Master.Name != "Dynamic connector")
                        continue;

                    // Check if this connector is glued to the original shape
                    if (possibleConnector.IsGlued(originalShape))
                    {
                        // Glue the same connector to the cloned shape using the center point
                        page.GlueShapes(possibleConnector.ID, ConnectionPointPlace.Center, insertedClonedShape.ID);
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}