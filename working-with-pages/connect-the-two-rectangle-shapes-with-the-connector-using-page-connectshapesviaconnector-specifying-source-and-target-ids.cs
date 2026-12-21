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

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page
                Page page = diagram.Pages[0];

                // Find the first two rectangle shapes on the page
                long? rect1Id = null;
                long? rect2Id = null;

                foreach (Shape shape in page.Shapes)
                {
                    // Identify rectangle shapes by master name
                    if (shape.Master != null && shape.Master.Name == "Rectangle")
                    {
                        if (rect1Id == null)
                            rect1Id = shape.ID;
                        else if (rect2Id == null)
                        {
                            rect2Id = shape.ID;
                            break; // Found both rectangles
                        }
                    }
                }

                // Ensure both rectangles were found
                if (rect1Id == null || rect2Id == null)
                {
                    Console.Error.WriteLine("Could not find two rectangle shapes on the first page.");
                    return;
                }

                // Add a dynamic connector shape to the page
                // Using zero size and position; Visio will adjust it automatically
                long connectorId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);

                // Connect the two rectangles via the connector
                // Using Right side of the first rectangle and Left side of the second rectangle
                page.ConnectShapesViaConnector(
                    rect1Id.Value,
                    ConnectionPointPlace.Right,
                    rect2Id.Value,
                    ConnectionPointPlace.Left,
                    connectorId);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}