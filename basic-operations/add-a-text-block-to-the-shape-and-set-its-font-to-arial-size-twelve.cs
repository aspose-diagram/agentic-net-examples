using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram and perform operations
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page of the diagram
                Page page = diagram.Pages[0];

                // Define rectangle position and size
                double pinX = 1.0;
                double pinY = 1.0;
                double shapeWidth = 2.0;
                double shapeHeight = 1.0;

                // Add a rectangle shape to the page and retrieve it
                long shapeId = page.DrawRectangle(pinX, pinY, shapeWidth, shapeHeight);
                Shape shape = page.Shapes.GetShape(shapeId);

                // Add text to the shape
                shape.Text.Value.Add(new Txt("Sample Text"));

                // Create a character run to set font properties
                Aspose.Diagram.Char ch = new Aspose.Diagram.Char();
                shape.Chars.Add(ch);
                ch.IX = 0; // character index
                ch.FontName.Value = "Arial"; // set font name
                ch.Size.Value = 12.0 / 72.0; // 12 pt in inches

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