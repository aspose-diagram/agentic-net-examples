using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;

        // Load the Visio diagram inside a try/catch to capture loading errors.
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Insert a new text field into the first page.
        try
        {
            // Add a rectangle shape to the first page and obtain its ID.
            long shapeId = diagram.AddShape(1, 1, "Rectangle", 0);
            Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);

            // Create a new field object.
            Field field = new Field();

            // Set the field value (displayed text).
            field.Value.Val = "Inserted Field";

            // Set the field type to Undefined using the correct enum.
            field.Type.Value = TypeFieldValue.Undefined;

            // Insert the field into the shape's field collection.
            shape.Fields.Add(field);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error inserting field: {ex.Message}");
        }

        // Save the modified diagram inside a try/catch to capture saving errors.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
        }
    }
}