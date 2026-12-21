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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to demonstrate field operations
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Log the current shape ID
                    Console.WriteLine($"Processing Shape ID: {shape.ID}");

                    // Log any existing fields on the shape
                    if (shape.Fields != null && shape.Fields.Count > 0)
                    {
                        foreach (Field field in shape.Fields)
                        {
                            Console.WriteLine($"  Existing Field IX={field.IX}, Value=\"{field.Value.Val}\"");
                        }
                    }

                    // Create a new custom field and set its value
                    Field newField = new Field();
                    newField.Value.Val = "NewFieldValue";
                    newField.Value.Ufev.F = "";
                    newField.Value.Ufev.Unit = MeasureConst.Undefined;

                    // Add the new field to the shape
                    shape.Fields.Add(newField);
                    Console.WriteLine($"  Added new field IX={newField.IX}, Value=\"{newField.Value.Val}\"");

                    // Update the first field if one exists
                    if (shape.Fields.Count > 0)
                    {
                        Field firstField = shape.Fields[0];
                        string oldVal = firstField.Value.Val;
                        firstField.Value.Val = "UpdatedValue";
                        Console.WriteLine($"  Updated field IX={firstField.IX} from \"{oldVal}\" to \"{firstField.Value.Val}\"");
                    }

                    // Remove the field that was just added
                    shape.Fields.Remove(newField);
                    Console.WriteLine($"  Removed field IX={newField.IX} that was added earlier");
                }
            }

            // Save the modified diagram to the output file (VSDX format)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any unexpected errors
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
