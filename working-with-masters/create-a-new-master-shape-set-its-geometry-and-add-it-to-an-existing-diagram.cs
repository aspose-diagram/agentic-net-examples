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

        // Load the existing diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve an existing master (e.g., "Rectangle") to use as a template
                Master baseMaster = diagram.Masters.GetMasterByName("Rectangle");
                if (baseMaster == null)
                {
                    Console.Error.WriteLine("Base master 'Rectangle' not found in the diagram.");
                    return;
                }

                // Clone the base master and give it a new name
                Master customMaster = (Master)baseMaster.Clone();
                customMaster.Name = "CustomRectangle";

                // Add the new master to the diagram's master collection
                diagram.Masters.Add(customMaster);

                // Add a shape based on the new master to the first page
                long shapeId = diagram.AddShape(5.0, 5.0, "CustomRectangle", 0);
                Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);

                // Set geometry of the newly added shape (width and height)
                shape.XForm.Width.Value = 2.0;
                shape.XForm.Height.Value = 1.0;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}