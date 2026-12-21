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

        // Names of the deprecated and updated masters
        string oldMasterName = "OldMaster";
        string newMasterName = "NewMaster";

        // Optional stencil file containing the new master (if not already present)
        string stencilPath = "newMasterStencil.vssx";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify stencil file exists only if we need to add the new master later
        // (the check will be performed inside the try block when required)

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Locate the old master
                Master oldMaster = null;
                foreach (Master m in diagram.Masters)
                {
                    if (m.Name == oldMasterName)
                    {
                        oldMaster = m;
                        break;
                    }
                }

                if (oldMaster == null)
                {
                    Console.Error.WriteLine($"Deprecated master not found: {oldMasterName}");
                    return;
                }

                // Locate the new master; if missing, try to add it from the stencil
                Master newMaster = null;
                foreach (Master m in diagram.Masters)
                {
                    if (m.Name == newMasterName)
                    {
                        newMaster = m;
                        break;
                    }
                }

                if (newMaster == null)
                {
                    if (!File.Exists(stencilPath))
                    {
                        Console.Error.WriteLine($"Stencil file for new master not found: {stencilPath}");
                        return;
                    }

                    // Add the new master from the stencil file
                    diagram.AddMaster(stencilPath, newMasterName);

                    // Retrieve the newly added master
                    foreach (Master m in diagram.Masters)
                    {
                        if (m.Name == newMasterName)
                        {
                            newMaster = m;
                            break;
                        }
                    }

                    if (newMaster == null)
                    {
                        Console.Error.WriteLine($"Failed to add new master: {newMasterName}");
                        return;
                    }
                }

                // Replace each shape that uses the deprecated master
                foreach (Page page in diagram.Pages)
                {
                    // Collect shapes to replace to avoid modifying the collection while iterating
                    List<Shape> shapesToReplace = new List<Shape>();
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Del == BOOL.False && shape.Master != null && shape.Master.Name == oldMasterName)
                        {
                            shapesToReplace.Add(shape);
                        }
                    }

                    foreach (Shape oldShape in shapesToReplace)
                    {
                        // Preserve geometry and text
                        double pinX = oldShape.XForm.PinX.Value;
                        double pinY = oldShape.XForm.PinY.Value;
                        double width = oldShape.XForm.Width.Value;
                        double height = oldShape.XForm.Height.Value;

                        // Copy text runs
                        List<Aspose.Diagram.Txt> textRuns = new List<Aspose.Diagram.Txt>();
                        foreach (var txt in oldShape.Text.Value)
                        {
                            if (txt is Aspose.Diagram.Txt t)
                            {
                                // Clone the text run
                                Aspose.Diagram.Txt clone = new Aspose.Diagram.Txt(t.Text);
                                textRuns.Add(clone);
                            }
                        }

                        // Mark the old shape for deletion
                        oldShape.Del = BOOL.True;

                        // Add a new shape with the updated master at the same location
                        long newShapeId = page.AddShape(pinX, pinY, width, height, newMasterName, false);
                        Shape newShape = page.Shapes.GetShape(newShapeId);

                        // Apply the copied text to the new shape
                        newShape.Text.Value.Clear();
                        foreach (var txt in textRuns)
                        {
                            newShape.Text.Value.Add(txt);
                        }
                    }
                }

                // Remove masters that are no longer used
                HashSet<string> usedMasterNames = new HashSet<string>();
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Del == BOOL.False && shape.Master != null)
                        {
                            usedMasterNames.Add(shape.Master.Name);
                        }
                    }
                }

                List<Master> mastersToRemove = new List<Master>();
                foreach (Master master in diagram.Masters)
                {
                    if (!usedMasterNames.Contains(master.Name))
                    {
                        mastersToRemove.Add(master);
                    }
                }

                foreach (Master master in mastersToRemove)
                {
                    diagram.Masters.Remove(master);
                }

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}