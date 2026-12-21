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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ID of the shape for which gluing should be disabled
                long targetShapeId = 7; // example shape ID

                // Iterate through pages to locate the shape
                foreach (Page page in diagram.Pages)
                {
                    Shape shape = page.Shapes.GetShape(targetShapeId);
                    if (shape != null)
                    {
                        // Disable dynamic gluing on the shape to prevent further connector attachments
                        shape.Misc.GlueType.Value = GlueTypeValue.NoAllowDynamicGlue;
                        // Shape found and updated; exit the loop
                        break;
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}