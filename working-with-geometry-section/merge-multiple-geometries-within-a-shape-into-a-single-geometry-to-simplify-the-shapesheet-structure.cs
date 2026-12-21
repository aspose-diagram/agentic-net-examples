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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Process shapes that contain more than one geometry
                        if (shape.Geoms != null && shape.Geoms.Count > 1)
                        {
                            // Use the first geometry as the target for merging
                            Geom targetGeom = (Geom)shape.Geoms[0];

                            // Merge geometries starting from the last to avoid index shift when removing
                            for (int g = shape.Geoms.Count - 1; g > 0; g--)
                            {
                                // Get the source geometry to be merged
                                Geom sourceGeom = (Geom)shape.Geoms[g];

                                // Copy all coordinate entries from source geometry to target geometry
                                if (sourceGeom.CoordinateCol != null && targetGeom.CoordinateCol != null)
                                {
                                    foreach (var coord in sourceGeom.CoordinateCol)
                                    {
                                        // Add the coordinate entry to the target geometry
                                        targetGeom.CoordinateCol.Add(coord);
                                    }
                                }

                                // Remove the source geometry after its coordinates have been merged
                                shape.Geoms.RemoveAt(g);
                            }
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}