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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Access the first page
            Page page = diagram.Pages[0];

            // Ensure there are at least two shapes to work with
            if (page.Shapes.Count < 2)
            {
                Console.Error.WriteLine("The page does not contain enough shapes to perform the operation.");
                return;
            }

            // Retrieve the first two shapes
            Shape shape1 = page.Shapes[0];
            Shape shape2 = page.Shapes[1];
            long shape1Id = shape1.ID;
            long shape2Id = shape2.ID;

            // Insert a new field into the first shape
            Field newField = new Field();
            newField.Value.Val = "Inserted Field";
            shape1.Fields.Add(newField);

            // Add a dynamic connector shape to the page
            long connectorId = page.AddShape(0, 0, "Dynamic connector", false);
            Shape connector = page.Shapes.GetShape(connectorId);

            // Connect shape1 to shape2 using the dynamic connector
            page.ConnectShapesViaConnector(
                shape1Id,
                ConnectionPointPlace.Right,
                shape2Id,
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