using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Compare the shape's line color with its inherited line color
                    bool isLineInherited = shape.Line.LineColor.Value == shape.InheritLine.LineColor.Value;

                    // Output the inheritance status for the shape
                    Console.WriteLine($"Shape ID {shape.ID}, NameU \"{shape.NameU}\": Line Inherited = {isLineInherited}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}