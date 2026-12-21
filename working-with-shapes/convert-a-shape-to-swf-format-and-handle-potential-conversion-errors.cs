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
        // Output SWF file path
        string outputPath = "output.swf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the active page (first page)
            Page page = diagram.ActivePage;

            // Ensure the page contains at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The diagram does not contain any shapes to convert.");
                return;
            }

            // Select the first shape as the target for conversion
            Shape targetShape = page.Shapes[0];

            // Hide all other shapes by setting their dimensions to zero
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shape = page.Shapes[i];
                if (shape != targetShape)
                {
                    // Set width and height to zero to effectively hide the shape
                    shape.XForm.Width.Value = 0;
                    shape.XForm.Height.Value = 0;
                }
            }

            // Save the diagram (containing only the target shape) to SWF format
            diagram.Save(outputPath, SaveFileFormat.Swf);
            Console.WriteLine($"Shape successfully exported to SWF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}