using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Collect IDs of shapes that are not groups (i.e., have no child shapes)
                    List<long> shapesToRemove = new List<long>();
                    foreach (Shape shape in page.Shapes)
                    {
                        // Keep only group shapes (they may have children)
                        if (shape.Type != TypeValue.Group)
                        {
                            shapesToRemove.Add(shape.ID);
                        }
                    }

                    // Remove the collected shapes from the page
                    foreach (long shapeId in shapesToRemove)
                    {
                        // Retrieve the shape object by its ID
                        Shape shape = page.Shapes.GetShape(shapeId);
                        // Remove the shape from the collection
                        page.Shapes.Remove(shape);
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}