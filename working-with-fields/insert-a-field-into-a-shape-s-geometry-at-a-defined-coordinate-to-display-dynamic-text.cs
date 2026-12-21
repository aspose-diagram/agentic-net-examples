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

        // Coordinates and size for the new text shape
        double pinX = 2.0;
        double pinY = 2.0;
        double width = 2.0;
        double height = 1.0;
        string initialText = "Page: ";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page of the diagram
                Page page = diagram.Pages[0];

                // Insert a text shape at the defined coordinate
                Shape shape = page.AddText(pinX, pinY, width, height, initialText);

                // Create a new field to display the dynamic page number
                Field field = new Field();

                // Set the field's formula to the built‑in PageNumber function
                field.Value.Ufev.F = "PageNumber";
                field.Value.Ufev.Unit = MeasureConst.Undefined;
                field.Value.Val = ""; // Display value will be derived from the formula
                field.Del = BOOL.False; // Ensure the field is not marked for deletion

                // Add the field to the shape's field collection
                shape.Fields.Add(field);

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}