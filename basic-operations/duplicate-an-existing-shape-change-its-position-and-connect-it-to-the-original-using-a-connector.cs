using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page of the diagram
                Page page = diagram.Pages[0];

                // Find the first non‑connector shape to duplicate
                Shape originalShape = null;
                foreach (Shape s in page.Shapes)
                {
                    // OneD == true indicates a connector; we need a regular shape
                    if (!s.OneD)
                    {
                        originalShape = s;
                        break;
                    }
                }

                if (originalShape == null)
                {
                    Console.Error.WriteLine("No suitable shape found to duplicate.");
                    return;
                }

                // Store original shape position
                double origPinX = originalShape.XForm.PinX.Value;
                double origPinY = originalShape.XForm.PinY.Value;

                // Determine the master name to use for the duplicate
                string masterName = originalShape.Master != null ? originalShape.Master.Name : "Rectangle";

                // Add a duplicate shape with an offset position (2 inches right and down)
                long duplicateId = page.AddShape(origPinX + 2.0, origPinY + 2.0, masterName, false);
                Shape duplicateShape = page.Shapes.GetShape(duplicateId);

                // Set some text on the duplicated shape
                duplicateShape.Text.Value.Clear();
                duplicateShape.Text.Value.Add(new Txt("Duplicate"));

                // Add a dynamic connector shape (initial position will be adjusted automatically)
                long connectorId = page.AddShape(0, 0, "Dynamic connector", false);
                Shape connectorShape = page.Shapes.GetShape(connectorId);

                // Connect the original shape to the duplicate using the connector
                page.ConnectShapesViaConnector(
                    originalShape.ID,
                    ConnectionPointPlace.Bottom,
                    duplicateShape.ID,
                    ConnectionPointPlace.Top,
                    connectorId);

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