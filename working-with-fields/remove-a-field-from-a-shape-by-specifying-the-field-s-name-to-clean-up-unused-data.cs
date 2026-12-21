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

        // Name of the field to remove (matching the field's text value)
        string targetFieldName = "MyField";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Collect fields that match the target name
                    var fieldsToRemove = new System.Collections.Generic.List<Field>();
                    foreach (Field field in shape.Fields)
                    {
                        // Match based on the field's displayed text value
                        if (field.Value != null && field.Value.Val == targetFieldName)
                        {
                            fieldsToRemove.Add(field);
                        }
                    }

                    // Remove matching fields from the shape
                    foreach (Field field in fieldsToRemove)
                    {
                        shape.Fields.Remove(field);
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}