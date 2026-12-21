using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // Unique shape ID to which the custom field will be added
        long targetShapeId = 12345L;

        // Verify that the input file exists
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
                // Locate the shape with the specified ID across all pages
                Shape targetShape = null;
                foreach (Page page in diagram.Pages)
                {
                    try
                    {
                        Shape shape = page.Shapes.GetShape(targetShapeId);
                        if (shape != null && shape.Del == BOOL.False)
                        {
                            targetShape = shape;
                            break;
                        }
                    }
                    catch
                    {
                        // Shape not found on this page; continue searching
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {targetShapeId} was not found.");
                    return;
                }

                // Create a new custom field (text insertion field)
                Field customField = new Field();

                // Set the field's displayed value
                customField.Value.Val = "My Custom Value";

                // Insert the field into the shape's Fields collection
                targetShape.Fields.Add(customField);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}