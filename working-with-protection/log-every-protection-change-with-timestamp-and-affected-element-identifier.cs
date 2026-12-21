using System;
using System.IO;
using Aspose.Diagram;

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

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ----- Document-level protection changes -----
                // Protect shapes
                diagram.DocumentSettings.ProtectShapes = BOOL.True;
                Console.WriteLine($"{DateTime.Now:O} - Document protection changed: ProtectShapes = TRUE");

                // Protect masters
                diagram.DocumentSettings.ProtectMasters = BOOL.True;
                Console.WriteLine($"{DateTime.Now:O} - Document protection changed: ProtectMasters = TRUE");

                // Protect backgrounds
                diagram.DocumentSettings.ProtectBkgnds = BOOL.True;
                Console.WriteLine($"{DateTime.Now:O} - Document protection changed: ProtectBkgnds = TRUE");

                // Protect styles
                diagram.DocumentSettings.ProtectStyles = BOOL.True;
                Console.WriteLine($"{DateTime.Now:O} - Document protection changed: ProtectStyles = TRUE");

                // ----- Shape-level protection changes -----
                // Ensure there is at least one page and one shape
                if (diagram.Pages.Count > 0 && diagram.Pages[0].Shapes.Count > 0)
                {
                    // Get the first shape on the first page
                    long shapeId = diagram.Pages[0].Shapes[0].ID;
                    Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);

                    // Lock aspect ratio
                    shape.Protection.LockAspect.Value = BOOL.True;
                    Console.WriteLine($"{DateTime.Now:O} - Shape protection changed: Shape ID {shapeId}, LockAspect = TRUE");

                    // Lock deletion
                    shape.Protection.LockDelete.Value = BOOL.True;
                    Console.WriteLine($"{DateTime.Now:O} - Shape protection changed: Shape ID {shapeId}, LockDelete = TRUE");

                    // Lock movement in X direction
                    shape.Protection.LockMoveX.Value = BOOL.True;
                    Console.WriteLine($"{DateTime.Now:O} - Shape protection changed: Shape ID {shapeId}, LockMoveX = TRUE");

                    // Lock movement in Y direction
                    shape.Protection.LockMoveY.Value = BOOL.True;
                    Console.WriteLine($"{DateTime.Now:O} - Shape protection changed: Shape ID {shapeId}, LockMoveY = TRUE");

                    // Lock rotation
                    shape.Protection.LockRotate.Value = BOOL.True;
                    Console.WriteLine($"{DateTime.Now:O} - Shape protection changed: Shape ID {shapeId}, LockRotate = TRUE");
                }
                else
                {
                    Console.WriteLine($"{DateTime.Now:O} - No pages or shapes found to apply shape-level protection.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"{DateTime.Now:O} - Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}