using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page of the diagram
                Page page = diagram.Pages[0];

                // Collect shapes whose master name is "Pentagon" or "Square"
                List<Shape> shapesToGroup = new List<Shape>();
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                    {
                        continue;
                    }

                    if (shape.Master != null)
                    {
                        string masterName = shape.Master.Name;
                        if (masterName == "Pentagon" || masterName == "Square")
                        {
                            shapesToGroup.Add(shape);
                        }
                    }
                }

                // Ensure both shapes were found before attempting to group
                if (shapesToGroup.Count < 2)
                {
                    Console.Error.WriteLine("Could not find both Pentagon and Square shapes to group.");
                    return;
                }

                // Group the selected shapes into a composite shape
                Shape groupShape = page.Shapes.Group(shapesToGroup.ToArray());

                // Assign a name to the new group shape
                if (groupShape != null)
                {
                    groupShape.NameU = "PentagonSquareGroup";
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}