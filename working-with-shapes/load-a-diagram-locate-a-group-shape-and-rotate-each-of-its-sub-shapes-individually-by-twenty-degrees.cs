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

        try
        {
            // Load the Visio diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Identify a group shape that is not deleted
                    if (shape.Type == TypeValue.Group && shape.Del == BOOL.False)
                    {
                        // Iterate through each sub‑shape within the group
                        foreach (Shape child in shape.Shapes)
                        {
                            // Skip deleted sub‑shapes
                            if (child.Del == BOOL.False)
                            {
                                // Add 20 degrees to the existing rotation angle
                                double currentAngle = child.XForm.Angle.Value;
                                child.XForm.Angle.Value = currentAngle + 20.0;
                            }
                        }
                    }
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}