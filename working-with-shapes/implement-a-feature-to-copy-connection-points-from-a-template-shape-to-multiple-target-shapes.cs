using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Saving;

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
                // Name of the template shape whose connection points will be copied
                const string templateShapeName = "TemplateShape";

                // Get the first page (adjust if needed)
                Page page = diagram.Pages[0];

                // Locate the template shape by its universal name
                Shape templateShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.NameU == templateShapeName)
                    {
                        templateShape = shape;
                        break;
                    }
                }

                if (templateShape == null)
                {
                    Console.Error.WriteLine($"Template shape '{templateShapeName}' not found.");
                    return;
                }

                // Iterate over all shapes on the same page and copy connection points
                foreach (Shape targetShape in page.Shapes)
                {
                    // Skip the template shape itself
                    if (targetShape.ID == templateShape.ID)
                        continue;

                    // Clear any existing connection points on the target shape
                    targetShape.Connections.Clear();

                    // Copy each connection point from the template shape
                    foreach (Connection tmplConn in templateShape.Connections)
                    {
                        // Create a new connection point
                        Connection newConn = new Connection();

                        // Copy the X and Y formulas (Ufe.F) if they exist
                        if (tmplConn.X != null && tmplConn.X.Ufe != null)
                            newConn.X.Ufe.F = tmplConn.X.Ufe.F;

                        if (tmplConn.Y != null && tmplConn.Y.Ufe != null)
                            newConn.Y.Ufe.F = tmplConn.Y.Ufe.F;

                        // Note: XDef and YDef properties do not exist on Connection; omitted.

                        // Add the new connection point to the target shape
                        targetShape.Connections.Add(newConn);
                    }
                }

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
