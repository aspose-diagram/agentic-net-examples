using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Collect all non-deleted shapes from all pages
            List<Shape> allShapes = new List<Shape>();
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    allShapes.Add(shape);
                }
            }

            // Use LINQ to filter shapes that inherit both fill and line formatting from masters
            var inheritedBoth = allShapes
                .Where(s =>
                    s.InheritFill != null &&
                    s.InheritLine != null &&
                    // Compare fill foreground color inheritance
                    s.Fill.FillForegnd.Value == s.InheritFill.FillForegnd.Value &&
                    // Compare line color inheritance
                    s.Line.LineColor.Value == s.InheritLine.LineColor.Value)
                .ToList();

            // Output the result count
            Console.WriteLine($"Total shapes inheriting both fill and line from masters: {inheritedBoth.Count}");

            // (Optional) Example: mark filtered shapes by setting a visible property (e.g., change line weight)
            foreach (Shape shape in inheritedBoth)
            {
                // Increase line weight to highlight the shape
                shape.Line.LineWeight.Value = 0.05; // 0.05 inches
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}