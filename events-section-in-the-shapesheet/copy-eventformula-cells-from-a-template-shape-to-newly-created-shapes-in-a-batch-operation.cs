using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the template shape with event formulas
        string inputPath = "template.vsdx";
        // Output Visio file that will contain the newly created shapes
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram that holds the template shape
            Diagram sourceDiagram = new Diagram(inputPath);

            // Assume the template shape is the first shape on the first page
            Page sourcePage = sourceDiagram.Pages[0];
            Shape templateShape = null;
            foreach (Shape s in sourcePage.Shapes)
            {
                templateShape = s;
                break;
            }

            if (templateShape == null)
            {
                Console.Error.WriteLine("No template shape found in the source diagram.");
                return;
            }

            // Create a new empty diagram
            Diagram newDiagram = new Diagram();

            // Ensure the new diagram has at least one page
            Page targetPage = newDiagram.Pages[0];

            // Retrieve the master name from the template shape to use for new shapes
            string masterName = templateShape.Master.Name;

            // Number of new shapes to create in the batch operation
            int shapeCount = 5;

            // Create new shapes and copy event formulas from the template shape
            for (int i = 0; i < shapeCount; i++)
            {
                // Position each new shape with an offset
                double pinX = 1.0 + i * 2.0;
                double pinY = 1.0;

                // Add a new shape based on the same master as the template shape
                long newShapeId = targetPage.AddShape(pinX, pinY, masterName);
                Shape newShape = targetPage.Shapes.GetShape(newShapeId);

                // Copy EventDrop formula
                newShape.Event.EventDrop.Ufe.F = templateShape.Event.EventDrop.Ufe.F;
                // Copy EventDblClick formula
                newShape.Event.EventDblClick.Ufe.F = templateShape.Event.EventDblClick.Ufe.F;
                // Copy EventXFMod formula
                newShape.Event.EventXFMod.Ufe.F = templateShape.Event.EventXFMod.Ufe.F;
                // Copy EventMultiDrop formula
                newShape.Event.EventMultiDrop.Ufe.F = templateShape.Event.EventMultiDrop.Ufe.F;
            }

            // Save the new diagram with the copied event formulas
            newDiagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Batch shape creation with event formulas completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}