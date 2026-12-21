using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Dictionaries to track missing and duplicate user-defined cell names
            var shapesMissingUserCells = new List<(long ShapeId, string ShapeName)>();
            var userCellNameMap = new Dictionary<string, List<(long ShapeId, string ShapeName)>>();

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // If the shape has no user-defined cells, record it as missing
                    if (shape.Users == null || shape.Users.Count == 0)
                    {
                        shapesMissingUserCells.Add((shape.ID, shape.NameU));
                        continue;
                    }

                    // Process each user-defined cell
                    foreach (User user in shape.Users)
                    {
                        // Use the universal name of the user-defined cell
                        string cellName = user.NameU?.Trim() ?? string.Empty;

                        // Skip empty names (treated as missing)
                        if (string.IsNullOrEmpty(cellName))
                        {
                            shapesMissingUserCells.Add((shape.ID, shape.NameU));
                            continue;
                        }

                        // Add to the map for duplicate detection
                        if (!userCellNameMap.TryGetValue(cellName, out var list))
                        {
                            list = new List<(long ShapeId, string ShapeName)>();
                            userCellNameMap[cellName] = list;
                        }
                        list.Add((shape.ID, shape.NameU));
                    }
                }
            }

            // Output shapes with missing user-defined cells
            Console.WriteLine("Shapes with missing user-defined cells:");
            if (shapesMissingUserCells.Count == 0)
            {
                Console.WriteLine("  None");
            }
            else
            {
                foreach (var entry in shapesMissingUserCells)
                {
                    Console.WriteLine($"  Shape ID: {entry.ShapeId}, Name: {entry.ShapeName}");
                }
            }

            // Output duplicate user-defined cell names
            Console.WriteLine("\nDuplicate user-defined cell names across shapes:");
            bool anyDuplicates = false;
            foreach (var kvp in userCellNameMap)
            {
                if (kvp.Value.Count > 1)
                {
                    anyDuplicates = true;
                    Console.WriteLine($"  Cell Name: {kvp.Key}");
                    foreach (var shapeInfo in kvp.Value)
                    {
                        Console.WriteLine($"    Shape ID: {shapeInfo.ShapeId}, Name: {shapeInfo.ShapeName}");
                    }
                }
            }
            if (!anyDuplicates)
            {
                Console.WriteLine("  None");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}