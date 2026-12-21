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

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page.
                Page page = diagram.Pages[0];

                // Ensure the page contains at least one shape.
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The page contains no shapes.");
                    return;
                }

                // Get the first shape on the page.
                Shape shape = page.Shapes[0];

                // Create a new field instance.
                Field newField = new Field();

                // Set the field type to Undefined (using the enum value).
                newField.Type.Value = TypeFieldValue.Undefined; // Fixed: assign enum directly

                // Set the field value string.
                newField.Value.Val = "SampleFieldValue";

                // Set unit information for the value (undefined unit and empty formula).
                newField.Value.Ufev.Unit = MeasureConst.Undefined;
                newField.Value.Ufev.F = "";

                // Ensure the field is not marked as deleted.
                newField.Del = BOOL.False;

                // Check if a field with the same type and value already exists on the shape.
                bool exists = false;
                foreach (Field existingField in shape.Fields)
                {
                    // Compare the type (as enum) and the value string.
                    if (existingField.Type.Value == newField.Type.Value &&
                        existingField.Value.Val == newField.Value.Val)
                    {
                        exists = true;
                        break;
                    }
                }

                // Add the field only if it does not already exist.
                if (!exists)
                {
                    shape.Fields.Add(newField);
                    Console.WriteLine("Field added to the shape.");
                }
                else
                {
                    Console.WriteLine("Field already exists on the shape; no duplicate added.");
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
