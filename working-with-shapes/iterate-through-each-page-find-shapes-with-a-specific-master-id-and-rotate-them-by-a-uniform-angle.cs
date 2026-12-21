using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";
        // Output Visio file path.
        string outputPath = "output.vsdx";
        // Target master ID to filter shapes.
        int targetMasterId = 123;
        // Rotation angle in degrees.
        double rotationAngle = 45.0;

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page.
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the page.
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has an associated master.
                    if (shape.Master != null && shape.Master.ID == targetMasterId)
                    {
                        // Rotate the shape by setting its Angle cell.
                        shape.XForm.Angle.Value = rotationAngle;
                    }
                }
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}