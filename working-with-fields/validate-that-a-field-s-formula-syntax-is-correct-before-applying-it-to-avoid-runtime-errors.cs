using System;
using System.IO;
using System.Text.RegularExpressions;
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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the new formula to apply
            string newFormula = "Width*Height";

            // Validate the formula syntax before applying
            if (!ValidateFormula(newFormula))
            {
                Console.Error.WriteLine("Formula validation failed. The formula syntax is invalid.");
                return;
            }

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Process each field in the shape
                    foreach (Field field in shape.Fields)
                    {
                        try
                        {
                            // Apply the validated formula to the field
                            field.Value.Ufev.F = newFormula;
                            field.Value.Ufev.Unit = MeasureConst.Undefined;
                        }
                        catch (Exception ex)
                        {
                            // Log any errors that occur while setting the formula
                            Console.Error.WriteLine($"Error applying formula to shape ID {shape.ID}: {ex.Message}");
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Simple formula syntax validator using regular expressions
    private static bool ValidateFormula(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
            return false;

        // Allow letters, digits, underscores, arithmetic operators, parentheses, and spaces
        string pattern = @"^[A-Za-z0-9_\+\-\*/\^\(\)\s]+$";
        return Regex.IsMatch(formula, pattern);
    }
}