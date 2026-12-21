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
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Ensure there are at least two shapes to work with
                if (page.Shapes.Count < 2)
                {
                    Console.Error.WriteLine("The page does not contain enough shapes to demonstrate gluing.");
                    return;
                }

                // Retrieve two shapes from the page
                Shape shapeA = page.Shapes[0];
                Shape shapeB = page.Shapes[1];

                // Check if shapeA is gluing-enabled (AllowDynamicGlue)
                if (shapeA.Misc.GlueType.Value != GlueTypeValue.AllowDynamicGlue)
                {
                    Console.WriteLine("Shape A is not gluing-enabled; connector will not be added.");
                }
                else
                {
                    // Check if shapeA is already glued to shapeB
                    bool isGlued = shapeA.IsGlued(shapeB); // Returns a bool in current API

                    // If not glued, create a dynamic connector and attach it
                    if (!isGlued)
                    {
                        // Add a dynamic connector shape to the page (isCalculate = false)
                        long connectorId = page.AddShape(0, 0, "Dynamic connector", false);
                        Shape connector = page.Shapes.GetShape(connectorId);

                        // Connect shapeA to shapeB via the new connector
                        // Use bottom of shapeA and top of shapeB as connection points
                        page.ConnectShapesViaConnector(
                            shapeA.ID,
                            ConnectionPointPlace.Bottom,
                            shapeB.ID,
                            ConnectionPointPlace.Top,
                            connectorId);
                    }
                    else
                    {
                        Console.WriteLine("Shape A is already glued to Shape B; no connector added.");
                    }
                }

                // Save the modified diagram to the output file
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
