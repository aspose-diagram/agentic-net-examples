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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Find the first non-deleted shape to duplicate
                Shape? sourceShape = null;
                Page? sourcePage = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Del == BOOL.False)
                        {
                            sourceShape = shape;
                            sourcePage = page;
                            break;
                        }
                    }
                    if (sourceShape != null) break;
                }

                if (sourceShape == null || sourcePage == null)
                {
                    Console.Error.WriteLine("No suitable shape found to duplicate.");
                    return;
                }

                // Retrieve master name (if any) for the new shape
                string masterName = sourceShape.Master != null ? sourceShape.Master.Name : string.Empty;

                // Add a new shape on the same page using the same master and dimensions
                // The AddShape method returns the structural shape ID (long)
                long newShapeId = sourcePage.AddShape(
                    sourceShape.XForm.PinX.Value,
                    sourceShape.XForm.PinY.Value,
                    sourceShape.XForm.Width.Value,
                    sourceShape.XForm.Height.Value,
                    masterName);

                // Retrieve the newly added shape instance
                Shape newShape = sourcePage.Shapes.GetShape(newShapeId);

                // Adjust the duplicated shape's position by ten units on the X axis
                newShape.XForm.PinX.Value = sourceShape.XForm.PinX.Value + 10.0;
                newShape.XForm.PinY.Value = sourceShape.XForm.PinY.Value; // keep Y unchanged

                // Assign a new unique ID (using current ticks to ensure uniqueness)
                newShape.ID = DateTime.Now.Ticks;

                // Refresh shape data to ensure geometry and connections are updated
                newShape.RefreshData();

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