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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Remove all existing fields from the shape
                    if (shape.Fields != null && shape.Fields.Count > 0)
                    {
                        // Collect fields to remove to avoid modifying the collection during iteration
                        var fieldsToRemove = new System.Collections.Generic.List<Field>();
                        foreach (Field fld in shape.Fields)
                        {
                            fieldsToRemove.Add(fld);
                        }

                        // Remove each collected field
                        foreach (Field fld in fieldsToRemove)
                        {
                            shape.Fields.Remove(fld);
                        }
                    }

                    // Add fresh set of updated fields
                    // Example: add a custom field displaying the shape's width
                    Field widthField = new Field();
                    widthField.Value.Val = "Width";
                    widthField.Value.Ufev.Unit = MeasureConst.Undefined;
                    widthField.Value.Ufev.F = "Width";
                    shape.Fields.Add(widthField);

                    // Example: add a custom field displaying the shape's height
                    Field heightField = new Field();
                    heightField.Value.Val = "Height";
                    heightField.Value.Ufev.Unit = MeasureConst.Undefined;
                    heightField.Value.Ufev.F = "Height";
                    shape.Fields.Add(heightField);
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}