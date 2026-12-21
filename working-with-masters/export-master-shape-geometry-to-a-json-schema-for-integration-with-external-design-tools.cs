using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Reflection;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing masters
        string inputPath = "input.vsdx";
        // Output JSON file with master geometry data
        string outputPath = "output.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // List to hold information about all masters
                var mastersInfo = new List<MasterInfo>();

                // Iterate through each master in the diagram
                foreach (Master master in diagram.Masters)
                {
                    var masterInfo = new MasterInfo
                    {
                        Name = master.Name,
                        Shapes = new List<ShapeInfo>()
                    };

                    // Each master can contain one or more shapes that define its visual appearance
                    foreach (Shape masterShape in master.Shapes)
                    {
                        var shapeInfo = new ShapeInfo
                        {
                            ShapeName = masterShape.Name,
                            Geoms = new List<GeomInfo>()
                        };

                        // Iterate through each geometry (Geom) of the shape
                        foreach (Geom geom in masterShape.Geoms)
                        {
                            var geomInfo = new GeomInfo
                            {
                                Coordinates = new List<CoordinateInfo>()
                            };

                            // Iterate through each coordinate object (MoveTo, LineTo, etc.) in the geometry
                            foreach (object coord in geom.CoordinateCol)
                            {
                                // Determine the type name of the coordinate object
                                string coordType = coord.GetType().Name;

                                double x = double.NaN;
                                double y = double.NaN;

                                // Use reflection to read X and Y properties if they exist
                                PropertyInfo xProp = coord.GetType().GetProperty("X");
                                PropertyInfo yProp = coord.GetType().GetProperty("Y");

                                if (xProp != null && yProp != null)
                                {
                                    // The properties are of type DoubleValue; extract the underlying double
                                    var xVal = xProp.GetValue(coord) as DoubleValue;
                                    var yVal = yProp.GetValue(coord) as DoubleValue;
                                    if (xVal != null && yVal != null)
                                    {
                                        x = xVal.Value;
                                        y = yVal.Value;
                                    }
                                }

                                var coordinateInfo = new CoordinateInfo
                                {
                                    Type = coordType,
                                    X = x,
                                    Y = y
                                };

                                geomInfo.Coordinates.Add(coordinateInfo);
                            }

                            shapeInfo.Geoms.Add(geomInfo);
                        }

                        masterInfo.Shapes.Add(shapeInfo);
                    }

                    mastersInfo.Add(masterInfo);
                }

                // Serialize the collected data to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(mastersInfo, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);

                Console.WriteLine($"Master geometry exported to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // DTO classes for JSON serialization

    public class MasterInfo
    {
        public string Name { get; set; } = string.Empty;
        public List<ShapeInfo> Shapes { get; set; } = new();
    }

    public class ShapeInfo
    {
        public string ShapeName { get; set; } = string.Empty;
        public List<GeomInfo> Geoms { get; set; } = new();
    }

    public class GeomInfo
    {
        public List<CoordinateInfo> Coordinates { get; set; } = new();
    }

    public class CoordinateInfo
    {
        public string Type { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
    }
}