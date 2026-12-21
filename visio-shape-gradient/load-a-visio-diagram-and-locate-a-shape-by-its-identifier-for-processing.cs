using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path after processing
        string outputPath = "output.vsdx";
        // Identifier of the shape to locate (example value)
        long targetShapeId = 1L;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool shapeFound = false;

                // Iterate through all pages to locate the shape by its ID
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve the shape using the ID; GetShape returns null if not found
                    Shape shape = page.Shapes.GetShape(targetShapeId);
                    if (shape != null)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                        {
                            continue;
                        }

                        // Update the shape's text: clear existing content and add new text
                        shape.Text.Value.Clear();
                        shape.Text.Value.Add(new Txt("Processed"));

                        // Output information about the processed shape
                        Console.WriteLine($"Shape ID {targetShapeId} found on page \"{page.NameU}\".");
                        Console.WriteLine($"Shape NameU: {shape.NameU}");
                        Console.WriteLine($"New Text: {shape.Text.Value.Text}");

                        shapeFound = true;
                        // Shape IDs are unique, so we can stop searching
                        break;
                    }
                }

                if (!shapeFound)
                {
                    Console.WriteLine($"Shape with ID {targetShapeId} was not found in the diagram.");
                }

                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}