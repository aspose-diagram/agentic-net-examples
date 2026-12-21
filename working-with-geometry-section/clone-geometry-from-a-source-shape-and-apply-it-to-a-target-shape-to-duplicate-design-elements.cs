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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Names of the source and target shapes (adjust as needed)
        string sourceShapeName = "SourceShape";
        string targetShapeName = "TargetShape";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                Shape sourceShape = null;
                Shape targetShape = null;

                // Locate source and target shapes by their NameU property
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        if (shape.NameU == sourceShapeName)
                            sourceShape = shape;

                        if (shape.NameU == targetShapeName)
                            targetShape = shape;
                    }
                }

                // Validate that both shapes were found
                if (sourceShape == null)
                {
                    Console.Error.WriteLine($"Source shape \"{sourceShapeName}\" not found.");
                    return;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine($"Target shape \"{targetShapeName}\" not found.");
                    return;
                }

                // Clear existing geometry of the target shape
                targetShape.Geoms.Clear();

                // Clone geometry from source shape to target shape by copying references
                foreach (Geom srcGeom in sourceShape.Geoms)
                {
                    targetShape.Geoms.Add(srcGeom);
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Geometry cloned and diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
