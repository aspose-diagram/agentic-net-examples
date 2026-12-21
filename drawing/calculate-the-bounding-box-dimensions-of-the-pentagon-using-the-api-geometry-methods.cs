using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing a pentagon shape
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                double minX = double.MaxValue;
                double minY = double.MaxValue;
                double maxX = double.MinValue;
                double maxY = double.MinValue;
                bool pentagonFound = false;

                // Iterate through all pages and shapes to locate the pentagon
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape is not deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape uses the "Pentagon" master
                        if (shape.Master != null && shape.Master.Name == "Pentagon")
                        {
                            pentagonFound = true;

                            // Iterate over all geometry sections of the shape
                            foreach (Geom geom in shape.Geoms)
                            {
                                // Iterate over all coordinate segments in the geometry
                                foreach (object segment in geom.CoordinateCol)
                                {
                                    double x = 0;
                                    double y = 0;

                                    // Handle MoveTo segment
                                    if (segment is MoveTo move)
                                    {
                                        x = move.X.Value;
                                        y = move.Y.Value;
                                    }
                                    // Handle LineTo segment
                                    else if (segment is LineTo line)
                                    {
                                        x = line.X.Value;
                                        y = line.Y.Value;
                                    }
                                    // Handle ArcTo segment (if present)
                                    else if (segment is ArcTo arc)
                                    {
                                        x = arc.X.Value;
                                        y = arc.Y.Value;
                                    }
                                    else
                                    {
                                        // Unknown segment type; skip
                                        continue;
                                    }

                                    // Update bounding box extremes
                                    if (x < minX) minX = x;
                                    if (x > maxX) maxX = x;
                                    if (y < minY) minY = y;
                                    if (y > maxY) maxY = y;
                                }
                            }
                        }
                    }
                }

                if (!pentagonFound)
                {
                    Console.WriteLine("No pentagon shape was found in the diagram.");
                    return;
                }

                // Calculate bounding box dimensions
                double width = maxX - minX;
                double height = maxY - minY;

                // Output the results
                Console.WriteLine("Pentagon Bounding Box:");
                Console.WriteLine($"  MinX: {minX}");
                Console.WriteLine($"  MaxX: {maxX}");
                Console.WriteLine($"  MinY: {minY}");
                Console.WriteLine($"  MaxY: {maxY}");
                Console.WriteLine($"  Width: {width}");
                Console.WriteLine($"  Height: {height}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}