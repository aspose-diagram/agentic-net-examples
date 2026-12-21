using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Define the output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Use the first page (a new diagram contains one default page).
            Page page = diagram.Pages[0];

            // Add the first rectangle shape.
            // Parameters: pinX, pinY, width, height, master name, isCalculate.
            long shape1Id = page.AddShape(2.0, 2.0, 2.0, 1.0, "Rectangle", false);

            // Add the second rectangle shape.
            long shape2Id = page.AddShape(5.0, 5.0, 2.0, 1.0, "Rectangle", false);

            // Add a dynamic connector shape that will link the two rectangles.
            long connectorId = page.AddShape(0.0, 0.0, 0.0, 0.0, "Dynamic connector", false);

            // Connect the shapes using connection indexes.
            // Here we use arbitrary connection point indexes (e.g., 6 for source, 3 for target).
            page.ConnectShapesViaConnectorIndex(shape1Id, 6, shape2Id, 3, connectorId);

            // Save the resulting diagram to the specified output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}