using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page (page zero)
                Page page = diagram.Pages[0];

                // Add a dynamic connector shape at (0,0) using the "Dynamic connector" master
                long connectorId = page.AddShape(0, 0, "Dynamic connector", false);

                // Retrieve the newly added shape to set its name
                Shape connectorShape = page.Shapes.GetShape(connectorId);
                connectorShape.NameU = "LinkConnector";
                connectorShape.Name = "LinkConnector";

                // Save the updated diagram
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