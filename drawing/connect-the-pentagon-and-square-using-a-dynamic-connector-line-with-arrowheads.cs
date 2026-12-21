using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page of the diagram
                Page page = diagram.Pages[0];

                // Locate the Pentagon and Square shapes by their master names
                long pentagonId = -1;
                long squareId = -1;

                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has a master before accessing its name
                    string masterName = shape.Master?.Name ?? string.Empty;

                    if (masterName.Equals("Pentagon", StringComparison.OrdinalIgnoreCase))
                        pentagonId = shape.ID;
                    else if (masterName.Equals("Square", StringComparison.OrdinalIgnoreCase))
                        squareId = shape.ID;
                }

                // Ensure both shapes were found
                if (pentagonId == -1 || squareId == -1)
                {
                    Console.Error.WriteLine("Could not locate both Pentagon and Square shapes in the diagram.");
                    return;
                }

                // Add a dynamic connector shape to the page
                // Parameters: pinX, pinY, width, height, master name, isCalculate (bool)
                long connectorId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);
                Shape connector = page.Shapes.GetShape(connectorId);

                // Set arrowheads at both ends of the connector
                connector.Line.BeginArrow.Value = 4; // Arrow style code
                connector.Line.EndArrow.Value = 4;   // Arrow style code

                // Set the connector routing style to straight lines
                connector.SetConnectorsType(ConnectorsTypeValue.StraightLines);

                // Connect the pentagon to the square using the connector
                page.ConnectShapesViaConnector(
                    pentagonId, ConnectionPointPlace.Bottom,
                    squareId, ConnectionPointPlace.Top,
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