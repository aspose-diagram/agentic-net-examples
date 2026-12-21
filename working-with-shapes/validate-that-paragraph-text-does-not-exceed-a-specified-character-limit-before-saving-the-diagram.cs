using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Character limit for paragraph text
        int charLimit = 100;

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

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve the shape's text as a string
                    string shapeText = shape.Text.Value?.ToString() ?? string.Empty;

                    // Validate text length against the limit
                    if (shapeText.Length > charLimit)
                    {
                        Console.Error.WriteLine($"Shape ID {shape.ID} exceeds character limit ({shapeText.Length} > {charLimit}).");
                        // Abort saving by throwing an exception
                        throw new Exception($"Paragraph text exceeds limit in shape ID {shape.ID}.");
                    }
                }
            }

            // Save the diagram after successful validation
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}