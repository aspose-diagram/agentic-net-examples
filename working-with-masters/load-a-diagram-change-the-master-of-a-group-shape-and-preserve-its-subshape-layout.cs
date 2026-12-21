using System;
using System.IO;
using System.Collections.Generic;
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first group shape on the page
                Shape? groupShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    // A group shape has Type == TypeValue.Group
                    if (shape.Type == TypeValue.Group)
                    {
                        groupShape = shape;
                        break;
                    }
                }

                if (groupShape == null)
                {
                    Console.Error.WriteLine("No group shape found on the first page.");
                    return;
                }

                // Record the original group's position
                double originalPinX = groupShape.XForm.PinX.Value;
                double originalPinY = groupShape.XForm.PinY.Value;

                // Collect child shapes of the group
                List<Shape> childShapes = new List<Shape>();
                foreach (Shape child in groupShape.Shapes)
                {
                    childShapes.Add(child);
                }

                // Define the new master name to apply to the group
                string newMasterName = "Rectangle";

                // Retrieve the master from the diagram's masters collection
                Master? newMaster = diagram.Masters.GetMasterByName(newMasterName);
                if (newMaster == null)
                {
                    Console.Error.WriteLine($"Master \"{newMasterName}\" not found in the diagram.");
                    return;
                }

                // Mark the original group shape for deletion (children remain)
                groupShape.Del = BOOL.True;

                // Create a new group with the same child shapes
                Shape newGroup = page.Shapes.Group(childShapes.ToArray());

                // Assign the new master to the newly created group
                newGroup.Master = newMaster;

                // Restore the original group's position to preserve layout
                newGroup.XForm.PinX.Value = originalPinX;
                newGroup.XForm.PinY.Value = originalPinY;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}