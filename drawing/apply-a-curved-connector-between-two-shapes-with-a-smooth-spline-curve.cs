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
            // Load the diagram from the input file inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first two non‑connector shapes (OneD == false)
                long firstShapeId = 0;
                long secondShapeId = 0;
                foreach (Shape shape in page.Shapes)
                {
                    if (!shape.OneD)
                    {
                        if (firstShapeId == 0)
                            firstShapeId = shape.ID;
                        else if (secondShapeId == 0)
                        {
                            secondShapeId = shape.ID;
                            break;
                        }
                    }
                }

                // Validate that two shapes were found
                if (firstShapeId == 0 || secondShapeId == 0)
                {
                    Console.Error.WriteLine("Could not find two suitable shapes to connect.");
                    return;
                }

                // Add a dynamic connector shape to the page (isCalculate = false)
                long connectorId = page.AddShape(0, 0, "Dynamic connector", false);
                Shape connector = page.Shapes.GetShape(connectorId);

                // Connect the two shapes using the connector
                page.ConnectShapesViaConnector(
                    firstShapeId,
                    ConnectionPointPlace.Right,
                    secondShapeId,
                    ConnectionPointPlace.Left,
                    connectorId);

                // Set the connector to use a curved routing style (smooth spline)
                connector.SetConnectorsType(ConnectorsTypeValue.CurvedLines);

                // Optionally adjust line weight for better visibility
                connector.Line.LineWeight.Value = 0.02;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}