using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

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

            // Iterate through all pages
            for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
            {
                Page page = diagram.Pages[pageIndex];

                // Iterate through all shapes on the page
                for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                {
                    Shape shape = page.Shapes[shapeIndex];

                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Determine if the shape's line properties are inherited
                    bool isLineInherited = shape.Line.LineColor.Value == shape.InheritLine.LineColor.Value;

                    if (isLineInherited)
                    {
                        // Retrieve inherited line dash style and thickness
                        LinePatternValue pattern = shape.InheritLine.LinePattern.Value;
                        double weight = shape.InheritLine.LineWeight.Value;

                        // Output the details
                        Console.WriteLine($"Shape ID {shape.ID}: Inherited Line - Pattern: {pattern}, Weight: {weight} inches");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}