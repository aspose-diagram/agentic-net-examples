using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Stencil file containing the master shape
        string stencilPath = "sample.vss";
        // Output Visio diagram file
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(stencilPath))
        {
            Console.Error.WriteLine($"Stencil file does not exist: {stencilPath}");
            return;
        }

        try
        {
            // Load the existing diagram
            Diagram diagram = new Diagram(inputPath);

            // Import the master named "Rectangle" from the stencil
            // The AddMaster method adds the master to the diagram's Masters collection
            diagram.AddMaster(stencilPath, "Rectangle");

            // Define position for the new shape
            double pinX = 2.0;
            double pinY = 2.0;

            // Add a shape based on the imported master to the active page
            // The method returns the shape ID (long)
            long shapeId = diagram.ActivePage.AddShape(pinX, pinY, "Rectangle", false);

            // Retrieve the shape object for further manipulation if needed
            Shape shape = diagram.ActivePage.Shapes.GetShape(shapeId);
            // Example: set the shape's text
            shape.Text.Value.Clear();
            shape.Text.Value.Add(new Txt("Added from stencil"));

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}