using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
                // Work with the first page
                Page page = diagram.Pages[0];

                // Locate the first pentagon shape by its master name
                Shape pentagonShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Master != null && shape.Master.Name == "Pentagon")
                    {
                        pentagonShape = shape;
                        break;
                    }
                }

                // If no pentagon is found, exit
                if (pentagonShape == null)
                {
                    Console.Error.WriteLine("Pentagon shape not found in the diagram.");
                    return;
                }

                // Grid configuration
                int rows = 5;               // number of rows
                int cols = 5;               // number of columns
                double offsetX = 2.0;       // horizontal distance between copies (in inches)
                double offsetY = 2.0;       // vertical distance between copies (in inches)

                // Original position of the pentagon
                double baseX = pentagonShape.XForm.PinX.Value;
                double baseY = pentagonShape.XForm.PinY.Value;

                // Master name to use for duplication
                string masterName = pentagonShape.Master.Name;

                // Duplicate the pentagon across the grid (skip the original at (0,0))
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < cols; col++)
                    {
                        // Skip the original shape position
                        if (row == 0 && col == 0)
                            continue;

                        double newX = baseX + col * offsetX;
                        double newY = baseY + row * offsetY;

                        // Add a new shape based on the pentagon master
                        long newShapeId = page.AddShape(newX, newY, masterName, false);
                        Shape newShape = page.Shapes.GetShape(newShapeId);

                        // Copy line color from the original pentagon
                        newShape.Line.LineColor.Value = pentagonShape.Line.LineColor.Value;
                    }
                }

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