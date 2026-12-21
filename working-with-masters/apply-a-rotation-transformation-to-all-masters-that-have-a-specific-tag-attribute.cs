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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Tag to match in master names
        string tagToMatch = "MyTag";

        // Desired rotation angle in degrees
        double rotationDegrees = 45.0;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all masters in the diagram
                foreach (Master master in diagram.Masters)
                {
                    // Check if the master name contains the specified tag
                    if (master.Name != null && master.Name.Contains(tagToMatch, StringComparison.OrdinalIgnoreCase))
                    {
                        // Apply rotation to each shape within the master
                        foreach (Shape shape in master.Shapes)
                        {
                            // Skip deleted shapes inside the master
                            if (shape.Del == BOOL.True)
                                continue;

                            // Set the 2‑D rotation angle (in degrees)
                            shape.XForm.Angle.Value = rotationDegrees;
                        }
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
