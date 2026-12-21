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

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Collect group shapes first to avoid modifying the collection during iteration
                    var groupShapes = new System.Collections.Generic.List<Shape>();
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify group shapes by their Type value
                        if (shape.Type == TypeValue.Group)
                        {
                            groupShapes.Add(shape);
                        }
                    }

                    // Expand (ungroup) each group shape
                    foreach (Shape groupShape in groupShapes)
                    {
                        // Ungroup the shape; sub‑shapes become regular shapes on the page
                        groupShape.Ungroup();
                    }

                    // After expanding groups, rotate each shape individually
                    foreach (Shape shape in page.Shapes)
                    {
                        // Apply a 45‑degree rotation to the shape
                        shape.SetAngle(45.0);
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}