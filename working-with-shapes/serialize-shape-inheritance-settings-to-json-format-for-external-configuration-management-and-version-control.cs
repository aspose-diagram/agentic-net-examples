using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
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
                // List to hold inheritance information for each shape
                var shapeInheritInfos = new List<ShapeInheritInfo>();

                int pageIndex = 0; // Manual page counter because Page.Index does not exist

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Determine fill inheritance by comparing the shape's fill foreground with its inherited fill foreground
                        bool isFillInherited = false;
                        try
                        {
                            string fillValue = shape.Fill?.FillForegnd?.Value;
                            string inheritFillValue = shape.InheritFill?.FillForegnd?.Value;
                            isFillInherited = !string.IsNullOrEmpty(fillValue) &&
                                              !string.IsNullOrEmpty(inheritFillValue) &&
                                              string.Equals(fillValue, inheritFillValue, StringComparison.OrdinalIgnoreCase);
                        }
                        catch
                        {
                            // If any part of the chain is null or throws, treat as not inherited
                            isFillInherited = false;
                        }

                        // Determine line inheritance by comparing the shape's line color with its inherited line color
                        bool isLineInherited = false;
                        try
                        {
                            string lineColor = shape.Line?.LineColor?.Value;
                            string inheritLineColor = shape.InheritLine?.LineColor?.Value;
                            isLineInherited = !string.IsNullOrEmpty(lineColor) &&
                                              !string.IsNullOrEmpty(inheritLineColor) &&
                                              string.Equals(lineColor, inheritLineColor, StringComparison.OrdinalIgnoreCase);
                        }
                        catch
                        {
                            // If any part of the chain is null or throws, treat as not inherited
                            isLineInherited = false;
                        }

                        // Create an info object for the current shape
                        var info = new ShapeInheritInfo
                        {
                            ShapeId = shape.ID,
                            ShapeName = shape.Name ?? string.Empty, // Fixed: Shape.Name is a string, not a cell with .Value
                            PageIndex = pageIndex,
                            FillInherited = isFillInherited,
                            LineInherited = isLineInherited
                        };

                        shapeInheritInfos.Add(info);
                    }

                    pageIndex++;
                }

                // Serialize the list to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(shapeInheritInfos, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Shape inheritance settings have been serialized to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper class to represent shape inheritance information
    private class ShapeInheritInfo
    {
        public long ShapeId { get; set; }
        public string ShapeName { get; set; } = string.Empty; // Initialized to avoid nullable warning
        public int PageIndex { get; set; }
        public bool FillInherited { get; set; }
        public bool LineInherited { get; set; }
    }
}
