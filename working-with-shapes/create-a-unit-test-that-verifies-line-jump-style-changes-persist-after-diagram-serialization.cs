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
            long targetShapeId = -1;

            // Load the diagram and modify a connector's line jump style
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Find the first shape that has a Layout (dynamic connector)
                foreach (Page page in diagram.Pages)
                {
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];
                        if (shape.Layout != null)
                        {
                            targetShapeId = shape.ID;
                            // Set the line jump style to Arc
                            shape.Layout.ConLineJumpStyle.Value = ConLineJumpStyleValue.Arc;
                            break;
                        }
                    }
                    if (targetShapeId != -1)
                        break;
                }

                if (targetShapeId == -1)
                {
                    Console.Error.WriteLine("No connector shape with a Layout was found in the diagram.");
                    return;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Reload the saved diagram and verify the line jump style persisted
            using (Diagram loadedDiagram = new Diagram(outputPath))
            {
                bool shapeFound = false;
                foreach (Page page in loadedDiagram.Pages)
                {
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];
                        if (shape.ID == targetShapeId)
                        {
                            shapeFound = true;
                            var jumpStyle = shape.Layout?.ConLineJumpStyle?.Value;
                            if (jumpStyle != ConLineJumpStyleValue.Arc)
                            {
                                throw new Exception($"Line jump style was not persisted. Expected Arc, got {jumpStyle}.");
                            }
                            break;
                        }
                    }
                    if (shapeFound)
                        break;
                }

                if (!shapeFound)
                {
                    throw new Exception("The modified shape could not be found after reloading the diagram.");
                }

                Console.WriteLine("Line jump style persisted successfully after serialization.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}