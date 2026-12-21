using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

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

            // Ensure there is at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Add a rectangle shape to the page
            // Parameters: pinX, pinY, width, height, master name, isCalculate
            long shapeId = page.AddShape(2.0, 2.0, 1.0, 1.0, "Rectangle", false);
            Shape shape = page.Shapes.GetShape(shapeId);

            // Record the initial number of connection points
            int initialCount = shape.Connections.Count;

            // Create a new connection point
            Connection cp = new Connection();
            cp.X.Ufe.F = "Width*0.5";
            cp.Y.Ufe.F = "Height*0";

            // Add the connection point to the shape
            shape.Connections.Add(cp);

            // Verify that the connections count increased by one
            int newCount = shape.Connections.Count;
            if (newCount != initialCount + 1)
            {
                throw new Exception($"Connection point count mismatch. Expected {initialCount + 1}, but got {newCount}.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            // Indicate success
            Console.WriteLine("Test passed: connection point added successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}