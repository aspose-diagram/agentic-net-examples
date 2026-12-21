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

            // Flag to indicate whether the target shape was found
            bool shapeFound = false;

            // Iterate through all pages to locate shape with ID 3
            foreach (Page page in diagram.Pages)
            {
                // Attempt to retrieve the shape by its ID
                Shape shape = page.Shapes.GetShape(3);
                if (shape != null && shape.Del == BOOL.False)
                {
                    // Rotate the text within the shape by 45 degrees (convert to radians)
                    double angleRadians = Math.PI / 4.0; // 45 degrees
                    shape.TextXForm.TxtAngle.Value = angleRadians;

                    shapeFound = true;
                    break; // Shape found and modified; exit loop
                }
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine("Shape with ID 3 was not found in the diagram.");
                return;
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