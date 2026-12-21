using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the two diagrams
            Diagram diagramA = new Diagram(inputPath);
            Diagram diagramB = new Diagram(secondPath);

            // Extract shape information from both diagrams
            var shapesA = ExtractShapes(diagramA);
            var shapesB = ExtractShapes(diagramB);

            // Determine added, removed, and modified shapes
            var added = new List<string>();
            var removed = new List<string>();
            var modified = new List<string>();

            // Shapes present in B but not in A -> added
            foreach (var key in shapesB.Keys)
            {
                if (!shapesA.ContainsKey(key))
                {
                    added.Add(key);
                }
                else if (shapesA[key] != shapesB[key])
                {
                    // Same key but different details -> modified
                    modified.Add(key);
                }
            }

            // Shapes present in A but not in B -> removed
            foreach (var key in shapesA.Keys)
            {
                if (!shapesB.ContainsKey(key))
                {
                    removed.Add(key);
                }
            }

            // Output results
            Console.WriteLine("=== Shape Comparison Report ===");
            Console.WriteLine();

            Console.WriteLine("Added Shapes:");
            if (added.Count == 0) Console.WriteLine("  (none)");
            else foreach (var k in added) Console.WriteLine($"  {k}");

            Console.WriteLine();

            Console.WriteLine("Removed Shapes:");
            if (removed.Count == 0) Console.WriteLine("  (none)");
            else foreach (var k in removed) Console.WriteLine($"  {k}");

            Console.WriteLine();

            Console.WriteLine("Modified Shapes:");
            if (modified.Count == 0) Console.WriteLine("  (none)");
            else foreach (var k in modified) Console.WriteLine($"  {k}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }

    // Extracts a dictionary of shape identifiers to a string representation of their key properties
    private static Dictionary<string, string> ExtractShapes(Diagram diagram)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (Page page in diagram.Pages)
        {
            foreach (Shape shape in page.Shapes)
            {
                // Build a unique key for the shape (prefer NameU, fallback to ID)
                string key = !string.IsNullOrEmpty(shape.NameU) ? shape.NameU : shape.ID.ToString();

                // Build a simple representation of shape properties
                string masterName = shape.Master != null ? shape.Master.Name : "None";
                string pinX = shape.XForm.PinX?.Value.ToString() ?? "0";
                string pinY = shape.XForm.PinY?.Value.ToString() ?? "0";
                string width = shape.XForm.Width?.Value.ToString() ?? "0";
                string height = shape.XForm.Height?.Value.ToString() ?? "0";
                string text = shape.Text?.Value?.Text ?? string.Empty;

                string representation = $"{masterName}|{pinX}|{pinY}|{width}|{height}|{text}";
                dict[key] = representation;
            }
        }

        return dict;
    }
}