using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve inherited fill and line data
                        Fill inheritFill = shape.InheritFill;
                        Line inheritLine = shape.InheritLine;

                        // Log shape information and inherited formatting values
                        Console.WriteLine($"Page: {page.NameU}, Shape ID: {shape.ID}, Name: {shape.NameU}");
                        Console.WriteLine($"  Inherited Fill Foreground: {inheritFill.FillForegnd?.Value ?? "N/A"}");
                        Console.WriteLine($"  Inherited Fill Pattern: {inheritFill.FillPattern?.Value.ToString() ?? "N/A"}");
                        Console.WriteLine($"  Inherited Line Color: {inheritLine.LineColor?.Value ?? "N/A"}");
                        Console.WriteLine($"  Inherited Line Pattern: {inheritLine.LinePattern?.Value.ToString() ?? "N/A"}");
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