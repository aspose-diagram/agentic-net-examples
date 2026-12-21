using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string diagramPath = "input.vsdx";
        // Stencil file containing the master shape
        string stencilPath = "stencil.vssx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(diagramPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {diagramPath}");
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
            using (Diagram diagram = new Diagram(diagramPath))
            {
                // Retrieve the first page (or any desired page)
                Page page = diagram.Pages[0];

                // Name of the master to import from the stencil
                string masterName = "Rectangle"; // adjust to the actual master name in the stencil

                // Add the master from the stencil file to the diagram
                diagram.AddMaster(stencilPath, masterName);

                // Coordinates where the new shape will be placed
                double pinX = 5.0;
                double pinY = 5.0;

                // Add a shape based on the imported master to the page
                long shapeId = page.AddShape(pinX, pinY, masterName, false);
                // Retrieve the shape object if further modifications are needed
                Shape shape = page.Shapes.GetShape(shapeId);

                // (Optional) Example: set shape text
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt("Added from master"));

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