using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path for geometry data
        string outputPath = "shape_geometry.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (required)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Get the first shape on the page
                Shape shape = page.Shapes[0];

                // Container for all geometry sections of the shape
                var geometrySections = new List<List<CoordinateDto>>();

                // Iterate over each geometry (Geom) of the shape
                foreach (Geom geom in shape.Geoms)
                {
                    var coordinates = new List<CoordinateDto>();

                    // Iterate over each coordinate object in the geometry's CoordinateCol
                    foreach (object coord in geom.CoordinateCol)
                    {
                        // Handle MoveTo commands
                        if (coord is MoveTo move)
                        {
                            double x = move.X.Value;
                            double y = move.Y.Value;
                            coordinates.Add(new CoordinateDto { X = x, Y = y });
                        }
                        // Handle LineTo commands
                        else if (coord is LineTo line)
                        {
                            double x = line.X.Value;
                            double y = line.Y.Value;
                            coordinates.Add(new CoordinateDto { X = x, Y = y });
                        }
                        // Handle ArcTo commands (if present)
                        else if (coord is ArcTo arc)
                        {
                            double x = arc.X.Value;
                            double y = arc.Y.Value;
                            coordinates.Add(new CoordinateDto { X = x, Y = y });
                        }
                        // Handle other possible coordinate types similarly (e.g., EllipticalArcTo)
                        else if (coord is EllipticalArcTo ellArc)
                        {
                            double x = ellArc.X.Value;
                            double y = ellArc.Y.Value;
                            coordinates.Add(new CoordinateDto { X = x, Y = y });
                        }
                        // Add handling for additional coordinate types as needed
                    }

                    geometrySections.Add(coordinates);
                }

                // Serialize geometry data to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(geometrySections, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);

                Console.WriteLine($"Geometry data serialized to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // DTO representing a single coordinate point
    private class CoordinateDto
    {
        public double X { get; set; }
        public double Y { get; set; }
    }
}