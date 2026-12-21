using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file (saved unchanged after analysis)
        string outputPath = "output.vsdx";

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

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Determine if fill is inherited by comparing current fill foreground with inherited fill foreground
                    bool fillInherited = shape.Fill.FillForegnd.Value == shape.InheritFill.FillForegnd.Value;

                    // Determine if line is inherited by comparing current line color with inherited line color
                    bool lineInherited = shape.Line.LineColor.Value == shape.InheritLine.LineColor.Value;

                    // Log shapes where inheritance status differs between fill and line
                    if (fillInherited != lineInherited)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} on page {page.ID} has inconsistent inheritance:");
                        Console.WriteLine($"  Fill inherited: {fillInherited}");
                        Console.WriteLine($"  Line inherited: {lineInherited}");
                    }
                }
            }

            // Save the diagram unchanged (optional)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}