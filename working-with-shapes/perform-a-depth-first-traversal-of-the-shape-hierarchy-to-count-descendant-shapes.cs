using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Use page.Name directly (no .Value property)
                    Console.WriteLine($"Page: {page.Name ?? "(unnamed)"}");

                    // Iterate through top‑level shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked for deletion
                        if (shape.Del == BOOL.True)
                            continue;

                        // Count all descendant shapes using depth‑first traversal
                        int descendantCount = CountDescendants(shape);

                        // Use shape.Name directly (no .Value property)
                        string shapeName = shape.Name ?? $"ID_{shape.ID}";
                        Console.WriteLine($"  Shape: {shapeName}, Descendants: {descendantCount}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Recursively counts all descendant shapes of the given shape (depth‑first)
    static int CountDescendants(Shape shape)
    {
        int count = 0;

        // Group shapes contain a Shapes collection; non‑group shapes have null
        if (shape.Shapes != null)
        {
            foreach (Shape child in shape.Shapes)
            {
                // Skip deleted child shapes
                if (child.Del == BOOL.True)
                    continue;

                // Count the child itself
                count++;

                // Recursively count the child's descendants
                count += CountDescendants(child);
            }
        }

        return count;
    }
}
