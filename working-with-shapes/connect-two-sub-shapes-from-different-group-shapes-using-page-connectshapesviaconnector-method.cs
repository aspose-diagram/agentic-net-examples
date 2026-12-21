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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Access the first page
                Page page = diagram.Pages[0];

                // Find the first two group shapes on the page
                Shape[] groupShapes = new Shape[2];
                int found = 0;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Type == TypeValue.Group)
                    {
                        groupShapes[found++] = shape;
                        if (found == 2) break;
                    }
                }

                // Ensure we have at least two groups
                if (found < 2)
                {
                    Console.Error.WriteLine("The diagram does not contain at least two group shapes.");
                    return;
                }

                // Retrieve the first sub‑shape from each group
                Shape subShape1 = null;
                foreach (Shape child in groupShapes[0].Shapes)
                {
                    subShape1 = child;
                    break; // take the first child
                }

                Shape subShape2 = null;
                foreach (Shape child in groupShapes[1].Shapes)
                {
                    subShape2 = child;
                    break; // take the first child
                }

                // Validate that sub‑shapes were found
                if (subShape1 == null || subShape2 == null)
                {
                    Console.Error.WriteLine("One of the groups does not contain any sub‑shapes.");
                    return;
                }

                // Add a dynamic connector shape to the page (isCalculate = false)
                long connectorId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);

                // Connect the two sub‑shapes via the connector
                // Example: connect Right side of the first shape to Bottom side of the second shape
                page.ConnectShapesViaConnector(
                    subShape1.ID,
                    ConnectionPointPlace.Right,
                    subShape2.ID,
                    ConnectionPointPlace.Bottom,
                    connectorId);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}