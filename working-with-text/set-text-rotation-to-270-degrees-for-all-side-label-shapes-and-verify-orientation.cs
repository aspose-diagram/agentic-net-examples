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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify side‑label shapes (by name containing "SideLabel", case‑insensitive)
                        if (!string.IsNullOrEmpty(shape.Name) &&
                            shape.Name.IndexOf("SideLabel", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Set text rotation to 270 degrees (convert to radians)
                            double angleDeg = 270.0;
                            double angleRad = (Math.PI / 180.0) * angleDeg;
                            shape.TextXForm.TxtAngle.Value = angleRad;

                            // Verify and output the applied rotation in degrees
                            double actualRad = shape.TextXForm.TxtAngle.Value;
                            double actualDeg = actualRad * 180.0 / Math.PI;
                            Console.WriteLine($"Shape ID {shape.ID} text rotation set to {actualDeg} degrees.");
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}