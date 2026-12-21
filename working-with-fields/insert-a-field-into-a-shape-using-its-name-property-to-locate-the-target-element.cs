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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Name of the shape to which the field will be added
            string targetShapeName = "TargetShape";

            // Flag to indicate whether the shape was found
            bool shapeFound = false;

            // Iterate through all pages and shapes to locate the target shape by its NameU property
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Compare the universal name of the shape
                    if (shape.NameU == targetShapeName)
                    {
                        // Create a new field
                        Field field = new Field();

                        // Set the field's displayed value
                        field.Value.Val = "Inserted Field Text";

                        // Ensure the field is not marked as deleted
                        field.Del = BOOL.False;

                        // Add the field to the shape's field collection
                        shape.Fields.Add(field);

                        shapeFound = true;
                        break; // Exit inner loop once the shape is processed
                    }
                }

                if (shapeFound)
                    break; // Exit outer loop if the shape has been found
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine($"Shape with NameU \"{targetShapeName}\" was not found.");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}