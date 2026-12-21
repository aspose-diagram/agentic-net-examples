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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // NOTE: The EventShapeAdded cell is not supported in Aspose.Diagram.
            // As a closest alternative, we set the EventDrop formula for each shape,
            // which is evaluated when a shape is dropped (added) onto the page.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Assign a default style when the shape is added.
                    // Adjust the formula as needed to match the desired style.
                    shape.Event.EventDrop.Ufe.F = "SETSTYLE(\"Default\")";
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}