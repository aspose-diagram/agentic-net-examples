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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Shape ID to modify
            long targetShapeId = 7L;

            // Iterate through pages to find the shape with the specified ID
            Shape targetShape = null;
            foreach (Page page in diagram.Pages)
            {
                // Retrieve the shape by ID; GetShape returns null if not found
                Shape shape = page.Shapes.GetShape(targetShapeId);
                if (shape != null)
                {
                    targetShape = shape;
                    break;
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} not found.");
                return;
            }

            // Ensure the shape has character runs
            int charCount = targetShape.Chars.Count;
            if (charCount == 0)
            {
                Console.Error.WriteLine("The target shape contains no characters.");
                return;
            }

            // Apply bold formatting to the first three characters (or fewer if less exist)
            int charsToFormat = Math.Min(3, charCount);
            for (int i = 0; i < charsToFormat; i++)
            {
                // Set the style to Bold
                targetShape.Chars[i].Style.Value = StyleValue.Bold;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}