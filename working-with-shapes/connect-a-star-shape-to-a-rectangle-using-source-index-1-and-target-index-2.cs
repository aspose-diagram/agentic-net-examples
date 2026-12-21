using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram.
            using (Diagram diagram = new Diagram())
            {
                // Add a rectangle shape to the first page.
                long rectangleId = diagram.AddShape(2.0, 2.0, "Rectangle", 0);
                // Add a star shape to the first page.
                long starId = diagram.AddShape(4.0, 2.0, "Star 7", 0);
                // Add a dynamic connector shape to the first page.
                long connectorId = diagram.AddShape(0.0, 0.0, "Dynamic connector", 0);

                // Retrieve the first page.
                Page page = diagram.Pages[0];

                // Connect the star (source) to the rectangle (target) using connection indexes.
                // Source connection index: 1, Target connection index: 2.
                page.ConnectShapesViaConnectorIndex(starId, 1, rectangleId, 2, connectorId);

                // Save the diagram to the specified output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}