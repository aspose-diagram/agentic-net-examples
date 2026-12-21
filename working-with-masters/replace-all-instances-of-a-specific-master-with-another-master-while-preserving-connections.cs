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

        // Names of the masters to replace
        string sourceMasterName = "OldMaster";
        string targetMasterName = "NewMaster";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure both source and target masters exist
            if (!diagram.Masters.IsExist(sourceMasterName))
            {
                Console.Error.WriteLine($"Source master not found: {sourceMasterName}");
                return;
            }
            if (!diagram.Masters.IsExist(targetMasterName))
            {
                Console.Error.WriteLine($"Target master not found: {targetMasterName}");
                return;
            }

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Collect shapes that use the source master
                var shapesToReplace = new System.Collections.Generic.List<Shape>();
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Identify shapes using the source master
                    if (shape.Master != null && shape.Master.Name == sourceMasterName)
                    {
                        shapesToReplace.Add(shape);
                    }
                }

                // Replace each identified shape
                foreach (Shape oldShape in shapesToReplace)
                {
                    long oldId = oldShape.ID;

                    // Preserve geometry
                    double pinX = oldShape.XForm.PinX.Value;
                    double pinY = oldShape.XForm.PinY.Value;
                    double width = oldShape.XForm.Width.Value;
                    double height = oldShape.XForm.Height.Value;

                    // Add new shape based on the target master
                    long newId = page.AddShape(pinX, pinY, width, height, targetMasterName);
                    Shape newShape = page.Shapes.GetShape(newId);

                    // Copy text runs from the old shape to the new shape
                    if (oldShape.Text != null && oldShape.Text.Value != null && oldShape.Text.Value.Count > 0)
                    {
                        newShape.Text.Value.Clear();
                        foreach (var item in oldShape.Text.Value)
                        {
                            if (item is Txt txt)
                            {
                                // Create a new Txt instance with the same text content
                                newShape.Text.Value.Add(new Txt(txt.Text));
                            }
                        }
                    }

                    // Update all connections that referenced the old shape
                    foreach (Connect conn in page.Connects)
                    {
                        if (conn.FromSheet == oldId)
                            conn.FromSheet = newId;
                        if (conn.ToSheet == oldId)
                            conn.ToSheet = newId;
                    }

                    // Mark the old shape as deleted
                    oldShape.Del = BOOL.True;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}