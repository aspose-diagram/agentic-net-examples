using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard: ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ID of the parent shape whose child IDs we want to extract
        long parentShapeId = 1L; // adjust as needed

        try
        {
            // Load the diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Retrieve the first page (or any page where the parent shape resides)
                Page page = diagram.Pages[0];

                // Attempt to get the parent shape by ID
                Shape parentShape = page.Shapes.GetShape(parentShapeId);
                if (parentShape == null)
                {
                    Console.Error.WriteLine($"Parent shape with ID {parentShapeId} not found on page 0.");
                    return;
                }

                // Collect IDs of direct child shapes
                List<long> childShapeIds = new List<long>();

                // Iterate all shapes on the page and check their ParentShape reference
                foreach (Shape shape in page.Shapes)
                {
                    // Skip the parent shape itself
                    if (shape.ID == parentShapeId)
                        continue;

                    // If the shape has a parent and its ID matches the target parent, record it
                    Shape? shapeParent = shape.ParentShape;
                    if (shapeParent != null && shapeParent.ID == parentShapeId)
                    {
                        childShapeIds.Add(shape.ID);
                    }
                }

                // Output the results
                Console.WriteLine($"Parent Shape ID: {parentShapeId}");
                Console.WriteLine("Child Shape IDs:");
                foreach (long id in childShapeIds)
                {
                    Console.WriteLine(id);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}