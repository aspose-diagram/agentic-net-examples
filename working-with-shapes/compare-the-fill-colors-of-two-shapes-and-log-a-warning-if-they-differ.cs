using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        // Shape IDs to compare (example uses ID 1 in each diagram)
        long shapeId1 = 1;
        long shapeId2 = 1;

        try
        {
            // Load first diagram
            Diagram diagram1 = new Diagram(inputPath);
            // Load second diagram
            Diagram diagram2 = new Diagram(secondPath);

            // Retrieve first shape from the first page of each diagram
            Page page1 = diagram1.Pages[0];
            Page page2 = diagram2.Pages[0];

            Shape shape1 = page1.Shapes.GetShape(shapeId1);
            Shape shape2 = page2.Shapes.GetShape(shapeId2);

            // Ensure shapes are not deleted
            if (shape1.Del == BOOL.True || shape2.Del == BOOL.True)
            {
                Console.Error.WriteLine("One of the shapes is marked as deleted.");
                return;
            }

            // Get fill foreground colors (hex string values)
            string fillColor1 = shape1.Fill.FillForegnd.Value;
            string fillColor2 = shape2.Fill.FillForegnd.Value;

            // Compare fill colors and log a warning if they differ
            if (!string.Equals(fillColor1, fillColor2, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Warning: Fill colors differ. Shape1: {fillColor1}, Shape2: {fillColor2}");
            }
            else
            {
                Console.WriteLine($"Fill colors are identical: {fillColor1}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}