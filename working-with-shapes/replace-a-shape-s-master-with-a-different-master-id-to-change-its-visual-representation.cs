using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output Visio file after master replacement.
        string outputPath = "output.vsdx";
        // Name of the shape whose master will be replaced.
        string targetShapeName = "Rectangle1";
        // Name of the new master to apply to the shape.
        string newMasterName = "Ellipse";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Attempt to retrieve the new master by name.
                Master? newMaster = null;
                // Ensure the master collection contains the requested master.
                // The GetMasterByName method returns null if not found.
                newMaster = diagram.Masters.GetMasterByName(newMasterName);
                if (newMaster == null)
                {
                    Console.Error.WriteLine($"Master \"{newMasterName}\" not found in the diagram.");
                    return;
                }

                // Locate the target shape by its NameU property.
                Shape? targetShape = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        if (shape.NameU == targetShapeName)
                        {
                            targetShape = shape;
                            break;
                        }
                    }
                    if (targetShape != null)
                        break;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine($"Shape with name \"{targetShapeName}\" not found.");
                    return;
                }

                // Replace the shape's master with the new master.
                targetShape.Master = newMaster;

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}