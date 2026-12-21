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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through pages
                for (int p = 0; p < diagram.Pages.Count; p++)
                {
                    // Get the current page
                    Page page = diagram.Pages[p];

                    // Iterate through shapes on the page
                    for (int s = 0; s < page.Shapes.Count; s++)
                    {
                        Shape shape = page.Shapes[s];

                        // Check if the shape has any fields (text-insertion fields)
                        if (shape.Fields.Count > 0)
                        {
                            // Use the first field for demonstration
                            Field field = shape.Fields[0];

                            // Set the formula to calculate area (Width * Height)
                            // The formula string uses Visio cell names
                            field.Value.Ufev.F = "Width*Height";

                            // Ensure the unit is undefined (default)
                            field.Value.Ufev.Unit = MeasureConst.Undefined;

                            // Optionally, you could also set a format string if needed
                            // field.Format.Val = "0.00";

                            // Break after updating the first matching shape
                            break;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}