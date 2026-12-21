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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page of the diagram
                Page page = diagram.Pages[0];

                // Add a rectangle shape to the page
                long shapeId = page.AddShape(1.0, 1.0, "Rectangle", false);

                // Retrieve the newly added shape
                Shape shape = page.Shapes.GetShape(shapeId);

                // Create a new connection point with the specified coordinates
                Connection conn = new Connection();
                conn.X.Ufe.F = "1.2";
                conn.Y.Ufe.F = "3.4";

                // Add the connection point to the shape's Connections collection
                shape.Connections.Add(conn);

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