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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Collect IDs of group shapes on the current page
                    var groupIds = new System.Collections.Generic.List<long>();
                    foreach (Shape shape in page.Shapes)
                    {
                        // Detect group shapes using Type property
                        if (shape.Type == TypeValue.Group)
                        {
                            groupIds.Add(shape.ID);
                        }
                    }

                    // Process each group: flatten its children and remove the group
                    foreach (long groupId in groupIds)
                    {
                        Shape groupShape = page.Shapes.GetShape(groupId);
                        if (groupShape == null)
                            continue;

                        // Move each child shape out of the group to absolute page coordinates
                        foreach (Shape child in groupShape.Shapes)
                        {
                            // Compute absolute PinX/Y based on group and child offsets
                            double absolutePinX = groupShape.XForm.PinX.Value + child.XForm.PinX.Value - groupShape.XForm.LocPinX.Value;
                            double absolutePinY = groupShape.XForm.PinY.Value + child.XForm.PinY.Value - groupShape.XForm.LocPinY.Value;

                            // Update child's position to absolute coordinates
                            child.XForm.PinX.Value = absolutePinX;
                            child.XForm.PinY.Value = absolutePinY;

                            // Add the child shape directly to the page (outside the group)
                            page.Shapes.Add(child);
                        }

                        // Mark the original group shape as deleted
                        groupShape.Del = BOOL.True;
                    }

                    // Simplify remaining shapes for faster rendering
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Set a standard line weight (in inches) to reduce rendering complexity
                        shape.Line.LineWeight.Value = 0.05;
                    }
                }

                // Save the optimized diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
