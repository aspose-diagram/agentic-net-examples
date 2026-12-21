using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Log gluing relationships before modifications
                int beforeCount = CountGluingRelationships(diagram);
                Console.WriteLine($"Gluing relationships before modification: {beforeCount}");

                // Perform a simple gluing operation between the first two shapes on the first page
                if (diagram.Pages.Count > 0)
                {
                    Page firstPage = diagram.Pages[0];
                    List<Shape> pageShapes = new List<Shape>();
                    foreach (Shape shape in firstPage.Shapes)
                    {
                        pageShapes.Add(shape);
                    }

                    if (pageShapes.Count >= 2)
                    {
                        long shapeId1 = pageShapes[0].ID;
                        long shapeId2 = pageShapes[1].ID;

                        // Glue shape1 to shape2 at the center point
                        firstPage.GlueShapes(shapeId1, ConnectionPointPlace.Center, shapeId2);
                    }
                }

                // Log gluing relationships after modifications
                int afterCount = CountGluingRelationships(diagram);
                Console.WriteLine($"Gluing relationships after modification: {afterCount}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Counts total gluing relationships in the diagram by checking each pair of shapes
    private static int CountGluingRelationships(Diagram diagram)
    {
        int count = 0;
        foreach (Page page in diagram.Pages)
        {
            // Collect all shapes on the page
            List<Shape> shapes = new List<Shape>();
            foreach (Shape shape in page.Shapes)
            {
                shapes.Add(shape);
            }

            // Compare each pair of shapes for gluing
            for (int i = 0; i < shapes.Count; i++)
            {
                for (int j = i + 1; j < shapes.Count; j++)
                {
                    try
                    {
                        if (shapes[i].IsGlued(shapes[j]))
                        {
                            count++;
                        }
                        if (shapes[j].IsGlued(shapes[i]))
                        {
                            count++;
                        }
                    }
                    catch
                    {
                        // Ignore any exceptions from IsGlued checks
                    }
                }
            }
        }
        return count;
    }
}