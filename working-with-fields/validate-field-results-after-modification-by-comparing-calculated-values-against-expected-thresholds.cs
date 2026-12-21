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

            // Define a threshold for validation
            double threshold = 100.0;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has fields before accessing
                    if (shape.Fields == null || shape.Fields.Count == 0)
                        continue;

                    // Iterate through each field in the shape
                    foreach (Field field in shape.Fields)
                    {
                        // Read the current field value as string
                        string fieldValueStr = field.Value.Val;

                        // Attempt to parse the field value as a double
                        if (double.TryParse(fieldValueStr, out double fieldValue))
                        {
                            // Perform a sample calculation (e.g., double the value)
                            double calculated = fieldValue * 2.0;

                            // Compare the calculated value against the expected threshold
                            if (calculated > threshold)
                            {
                                Console.WriteLine($"Shape ID {shape.ID}: Field index {field.IX} passed (Calculated={calculated} > Threshold={threshold}).");
                            }
                            else
                            {
                                // Validation failed – throw an exception to indicate the error
                                throw new Exception($"Shape ID {shape.ID}: Field index {field.IX} failed (Calculated={calculated} <= Threshold={threshold}).");
                            }

                            // Optionally update the field with the new calculated value
                            field.Value.Val = calculated.ToString();
                            // Reset unit and formula fields to undefined/empty
                            field.Value.Ufev.Unit = MeasureConst.Undefined;
                            field.Value.Ufev.F = "";
                        }
                        else
                        {
                            // Non-numeric field values are ignored for this validation
                            Console.WriteLine($"Shape ID {shape.ID}: Field index {field.IX} contains non-numeric value \"{fieldValueStr}\" and was skipped.");
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}