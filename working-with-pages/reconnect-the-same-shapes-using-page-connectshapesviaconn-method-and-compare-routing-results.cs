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
                // Access the first page
                Page page = diagram.Pages[0];

                // Ensure there are at least two shapes to connect
                if (page.Shapes.Count < 2)
                {
                    Console.Error.WriteLine("The diagram does not contain enough shapes to perform connection.");
                    return;
                }

                // Retrieve the first two shapes
                Shape shape1 = page.Shapes[0];
                Shape shape2 = page.Shapes[1];
                long shape1Id = shape1.ID;
                long shape2Id = shape2.ID;

                // Add a dynamic connector shape to the page
                long connectorId = page.AddShape(0, 0, "Dynamic connector");
                Shape connector = page.Shapes.GetShape(connectorId);

                // First connection using straight routing (default)
                page.ConnectShapesViaConnector(shape1Id, ConnectionPointPlace.Right, shape2Id, ConnectionPointPlace.Left, connectorId);

                // Output initial routing style value
                Console.WriteLine($"Initial routing style value: {connector.Layout.ConLineJumpStyle.Value}");

                // Change the connector to use curved routing
                connector.SetConnectorsType(ConnectorsTypeValue.CurvedLines);

                // Output routing style after change
                Console.WriteLine($"Routing style after setting curved lines: {connector.Layout.ConLineJumpStyle.Value}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}