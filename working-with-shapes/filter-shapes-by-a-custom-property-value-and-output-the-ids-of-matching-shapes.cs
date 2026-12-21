using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the custom property name and the value to filter by
        string targetPropertyName = "TargetProperty";
        string targetPropertyValue = "TargetValue";

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check each custom property of the shape
                    foreach (Prop prop in shape.Props)
                    {
                        // Match property name and value
                        if (prop.Name == targetPropertyName && prop.Value != null && prop.Value.Val == targetPropertyValue)
                        {
                            // Output the matching shape ID
                            Console.WriteLine($"Shape ID: {shape.ID}");
                            // No need to check other properties for this shape
                            break;
                        }
                    }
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