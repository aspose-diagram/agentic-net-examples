using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // ----- Modify geometry -----
                        // Ensure the shape has at least one geometry section.
                        if (shape.Geoms != null && shape.Geoms.Count > 0)
                        {
                            // Retrieve the first geometry.
                            Geom geom = shape.Geoms[0] as Geom;
                            if (geom != null && geom.CoordinateCol != null)
                            {
                                // Create a new LineTo segment.
                                LineTo line = new LineTo();
                                // Set the X and Y coordinates for the new segment.
                                line.X.Value = 0.5; // Example offset X.
                                line.Y.Value = 0.5; // Example offset Y.

                                // Add the new segment to the geometry's coordinate collection.
                                geom.CoordinateCol.Add(line);

                                // ----- Document the change with a comment -----
                                // Store a rationale in the shape's Misc.Comment cell.
                                if (shape.Misc != null && shape.Misc.Comment != null)
                                {
                                    shape.Misc.Comment.Value = "Added LineTo segment to adjust geometry.";
                                }
                            }
                        }
                    }
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}